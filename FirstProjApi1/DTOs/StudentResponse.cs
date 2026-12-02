using FirstProjApi1.Model;

namespace FirstProjApi1.DTOs
{
    public class StudentResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public int Grade { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public static StudentResponse FromStudent(ClsStudents student)
        {
            return new StudentResponse
            {
                Id = student.Id,
                Name = student.Name,
                Age = student.Age,
                Grade = student.Grade,
                Email = student.Email,
                Role = student.Role
            };
        }
    }
}
