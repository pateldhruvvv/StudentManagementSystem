namespace StudentManagementAPI.Models
{
    public class Student
    {
        public int Id { get; set; }             // Primary key
        public string Name { get; set; } = "";  // Student name
        public string Class { get; set; } = ""; // Class or section
        public int Age { get; set; }            // Age
        public string Email { get; set; } = ""; // Contact email
    }
}