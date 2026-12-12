namespace StudendMVC.Models
{
    public class Student
    {
        public int StudentID { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public int GenderID { get; set; }
        public Gender? Gender { get; set; }
    }
}
