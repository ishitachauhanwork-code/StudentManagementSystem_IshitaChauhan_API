using System.ComponentModel.DataAnnotations;

namespace StudentClassApi.Models
{
    public class ClassEntity
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = null!;

        [MaxLength(100)]
        public string? Description { get; set; }

        public ICollection<StudentClass> StudentClasses { get; set; } = new List<StudentClass>();
    }
}
