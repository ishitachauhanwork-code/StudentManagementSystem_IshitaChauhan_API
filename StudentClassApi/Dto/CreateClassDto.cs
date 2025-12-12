using System.ComponentModel.DataAnnotations;

namespace StudentClassApi.Dto
{
    public class CreateClassDto
    {
       
        [Required, MaxLength(100)]
        public string Name { get; set; } = null!;

        [MaxLength(100)]
        public string? Description { get; set; }
    
}
}
