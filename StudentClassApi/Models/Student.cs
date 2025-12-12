using System.ComponentModel.DataAnnotations;

namespace StudentClassApi.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string FirstName { get; set; } = null!;

        [Required, MaxLength(50)]
        public string LastName { get; set; } = null!;

        [Required, MaxLength(10)]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "PhoneNumber must be 10 digits")]
        public string PhoneNumber { get; set; } = null!;

        [Required, EmailAddress, MaxLength(100)]
        public string EmailId { get; set; } = null!;

        public ICollection<StudentClass> StudentClasses { get; set; } = new List<StudentClass>();
    }
}



