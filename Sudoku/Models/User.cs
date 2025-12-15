namespace SudokuProject.Models
{
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public int Rating { get; set; } = 0;

        public User(string username, string password)
        {
            Username = username;
            Password = password;
        }
    }
}
