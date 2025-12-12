using System.ComponentModel.DataAnnotations;

namespace StudentClassApi.Dto
{
    public class CreateStudentDto
    {
       
        [Required, MaxLength(50)]
        public string FirstName { get; set; } = null!;

        [Required, MaxLength(50)]
        public string LastName { get; set; } = null!;

        [Required, RegularExpression(@"^\d{10}$")]
        public string PhoneNumber { get; set; } = null!;

        [Required, EmailAddress, MaxLength(100)]
        public string EmailId { get; set; } = null!;

        public List<int> ClassIds { get; set; } = new();
    }
}
