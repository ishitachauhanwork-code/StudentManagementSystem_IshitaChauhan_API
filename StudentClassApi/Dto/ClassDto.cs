namespace StudentClassApi.Dto
{
    public class ClassDto
    {
            public int Id { get; set; }
            public string Name { get; set; } = null!;
            public string? Description { get; set; }
            public List<int> StudentIds { get; set; } = new();
    }
}
