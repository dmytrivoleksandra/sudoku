using SudokuProject.Data;
using SudokuProject.Services;
using SudokuProject.UI;

namespace SudokuProject
{
    internal class Program
    {
        static void Main()
        {
            var repo = new DataRepository();
            var auth = new AuthService(repo);
            var game = new GameService(repo, auth);
            var ui = new ConsoleUI(auth, game);
            ui.Run();
        }
    }
}
