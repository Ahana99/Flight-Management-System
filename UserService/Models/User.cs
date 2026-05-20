namespace UserService.Models
{
    public class User
    {
        // User model representing a user entity in the database
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
    }
}
