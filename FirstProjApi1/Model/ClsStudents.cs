namespace FirstProjApi1.Model
{
    public class ClsStudents
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public int Grade { get; set; }


        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }


        public string RefreshTokenHash {  get; set; }
        public DateTime? RefreshTokenExpiestAt {  get; set; }
        public DateTime? RefreshTokenRevokedAt {  get; set; }


        public ClsStudents()
        {


        }


        public ClsStudents(int id, string name, int age, int grade, string email, string passwordHash, string role)
        {
            Id = id;
            Name = name;
            Age = age;
            Grade = grade;
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
        }

    }
}
