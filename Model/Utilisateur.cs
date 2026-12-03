namespace Model
{
    public class Utilisateur
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        // CHANGE THIS: It must be the class, not a string.
        public Role? Role { get; set; }
    }
}