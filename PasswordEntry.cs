namespace PasswordManger
{
    public class PasswordEntry
    {
        public int ID { get; set; }
        public string Password { get; set; } = "";
        public string Username { get; set; } = "";
        public string Website { get; set; } = "";
        public string Email { get; set; } = "";
        public string Note { get; set; } = "";
    }
}