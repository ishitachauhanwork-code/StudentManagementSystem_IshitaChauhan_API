using CsvHelper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentClassApi.DatabaseContext;
using StudentClassApi.Dto;
using StudentClassApi.Models;
using System.Globalization;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClassesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public ClassesController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
    {
        var query = _db.Classes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c => c.Name.Contains(search));

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(c => c.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new ClassDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                StudentIds = c.StudentClasses.Select(sc => sc.StudentId).ToList()
            })
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

    // POST api/classes
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateClassDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (await _db.Classes.AnyAsync(c => c.Name == dto.Name))
            return Conflict(new { message = "Class name already exists" });

        var c = new ClassEntity { Name = dto.Name, Description = dto.Description };
        _db.Classes.Add(c);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = c.Id }, new ClassDto { Id = c.Id, Name = c.Name, Description = c.Description });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var c = await _db.Classes.Include(cl => cl.StudentClasses).FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return NotFound();
        return Ok(new ClassDto { Id = c.Id, Name = c.Name, Description = c.Description, StudentIds = c.StudentClasses.Select(sc => sc.StudentId).ToList() });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _db.Classes.FindAsync(id);
        if (c == null) return NotFound();
        _db.Classes.Remove(c);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("import")]
    public async Task<IActionResult> Import(IFormFile file)
    {
        if (file == null) return BadRequest(new { message = "File is required" });
        if (file.Length == 0) return BadRequest(new { message = "Empty file" });
        if (file.Length > 5 * 1024 * 1024) return BadRequest(new { message = "File size exceeds 5 MB" });

        using var stream = file.OpenReadStream();
        using var reader = new StreamReader(stream);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        var records = new List<CreateClassDto>();
        try
        {
            csv.Context.RegisterClassMap<ClassCsvMap>();
            records = csv.GetRecords<CreateClassDto>().ToList();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "CSV parse error: " + ex.Message });
        }

        var errors = new List<string>();
        foreach (var row in records)
        {
            if (string.IsNullOrWhiteSpace(row.Name))
            {
                errors.Add("Class name required");
                continue;
            }

            if (await _db.Classes.AnyAsync(x => x.Name == row.Name))
            {
                errors.Add($"Duplicate class '{row.Name}'");
                continue;
            }

            var c = new ClassEntity { Name = row.Name, Description = row.Description };
            _db.Classes.Add(c);
        }

        await _db.SaveChangesAsync();

        return Ok(new { imported = records.Count - errors.Count, errors });
    }

    public sealed class ClassCsvMap : CsvHelper.Configuration.ClassMap<CreateClassDto>
    {
        public ClassCsvMap()
        {
            Map(m => m.Name).Name("Name");
            Map(m => m.Description).Name("Description");
        }
    }
}
