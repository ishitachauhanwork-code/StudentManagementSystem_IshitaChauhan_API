namespace StudentClassApi.Dto
{
    public class StudentDto
    {
     
            public int Id { get; set; }
            public string FirstName { get; set; } = null!;
            public string LastName { get; set; } = null!;
            public string PhoneNumber { get; set; } = null!;
            public string EmailId { get; set; } = null!;
            public List<int> ClassIds { get; set; } = new();   

    }
}
