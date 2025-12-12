namespace StudentClassApi.Controller
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using StudentClassApi.DatabaseContext;
    using StudentClassApi.Dto;
    using StudentClassApi.Models;

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public StudentsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null, [FromQuery] string? sortBy = "FirstName", [FromQuery] string? sortDir = "asc")
        {
            var query = _db.Students.Include(s => s.StudentClasses).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(s => s.FirstName.Contains(search) || s.LastName.Contains(search) || s.EmailId.Contains(search) || s.PhoneNumber.Contains(search));

            // Sorting
            query = (sortBy, sortDir?.ToLowerInvariant()) switch
            {
                ("LastName", "desc") => query.OrderByDescending(s => s.LastName),
                ("LastName", _) => query.OrderBy(s => s.LastName),
                ("EmailId", "desc") => query.OrderByDescending(s => s.EmailId),
                ("EmailId", _) => query.OrderBy(s => s.EmailId),
                _ when sortDir == "desc" => query.OrderByDescending(s => s.FirstName),
                _ => query.OrderBy(s => s.FirstName),
            };

            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    PhoneNumber = s.PhoneNumber,
                    EmailId = s.EmailId,
                    ClassIds = s.StudentClasses.Select(sc => sc.ClassEntityId).ToList()
                }).ToListAsync();

            return Ok(new { total, page, pageSize, items });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var s = await _db.Students.Include(st => st.StudentClasses).FirstOrDefaultAsync(x => x.Id == id);
            if (s == null) return NotFound();
            return Ok(new StudentDto
            {
                Id = s.Id,
                FirstName = s.FirstName,
                LastName = s.LastName,
                PhoneNumber = s.PhoneNumber,
                EmailId = s.EmailId,
                ClassIds = s.StudentClasses.Select(sc => sc.ClassEntityId).ToList()
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateStudentDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (await _db.Students.AnyAsync(s => s.PhoneNumber == dto.PhoneNumber))
                return Conflict(new { message = "PhoneNumber already exists" });

            if (await _db.Students.AnyAsync(s => s.EmailId == dto.EmailId))
                return Conflict(new { message = "Email already exists" });

         
            var classIds = dto.ClassIds.Distinct().ToList();
            var existingClasses = await _db.Classes.Where(c => classIds.Contains(c.Id)).Select(c => c.Id).ToListAsync();
            var missing = classIds.Except(existingClasses).ToList();
            if (missing.Any()) return BadRequest(new { message = "class ids not found", missing });

            var student = new Student
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber,
                EmailId = dto.EmailId
            };

            foreach (var cid in classIds)
            {
                student.StudentClasses.Add(new StudentClass { ClassEntityId = cid });
            }

            _db.Students.Add(student);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = student.Id }, new StudentDto
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                PhoneNumber = student.PhoneNumber,
                EmailId = student.EmailId,
                ClassIds = student.StudentClasses.Select(sc => sc.ClassEntityId).ToList()
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateStudentDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var s = await _db.Students.Include(st => st.StudentClasses).FirstOrDefaultAsync(x => x.Id == id);
            if (s == null) return NotFound();

            if (s.PhoneNumber != dto.PhoneNumber && await _db.Students.AnyAsync(x => x.PhoneNumber == dto.PhoneNumber))
                return Conflict(new { message = "PhoneNumber already exists" });

            if (s.EmailId != dto.EmailId && await _db.Students.AnyAsync(x => x.EmailId == dto.EmailId))
                return Conflict(new { message = "Email already exists" });

            var classIds = dto.ClassIds.Distinct().ToList();
            var existingClasses = await _db.Classes.Where(c => classIds.Contains(c.Id)).Select(c => c.Id).ToListAsync();
            var missing = classIds.Except(existingClasses).ToList();
            if (missing.Any()) return BadRequest(new { message = "Some class ids not found", missing });

 
            s.FirstName = dto.FirstName;
            s.LastName = dto.LastName;
            s.PhoneNumber = dto.PhoneNumber;
            s.EmailId = dto.EmailId;

            var toRemove = s.StudentClasses.Where(sc => !classIds.Contains(sc.ClassEntityId)).ToList();
            foreach (var r in toRemove) _db.StudentClasses.Remove(r);

            var existingIds = s.StudentClasses.Select(sc => sc.ClassEntityId).ToHashSet();
            foreach (var cid in classIds)
            {
                if (!existingIds.Contains(cid))
                    s.StudentClasses.Add(new StudentClass { ClassEntityId = cid });
            }

            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var s = await _db.Students.FindAsync(id);
            if (s == null) return NotFound();
            _db.Students.Remove(s);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }

}
