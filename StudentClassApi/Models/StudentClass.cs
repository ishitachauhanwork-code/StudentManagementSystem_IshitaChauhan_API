namespace StudentClassApi.Models
{
    public class StudentClass
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int ClassEntityId { get; set; }
        public ClassEntity ClassEntity { get; set; } = null!;
    }
}
