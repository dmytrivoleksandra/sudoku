namespace SudokuProject.Models
{
    public class GameHistory
    {
        public string Username { get; set; }
        public DateTime Date { get; set; }
        public bool Won { get; set; }

        public GameHistory(string username, DateTime date, bool won)
        {
            Username = username;
            Date = date;
            Won = won;
        }
    }
}
