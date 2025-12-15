using SudokuProject.Data;
using SudokuProject.Models;
using SudokuProject.Logic;

namespace SudokuProject.Services
{
    public class GameService
    {
        private readonly DataRepository _repo;
        private readonly AuthService _auth;

        public GameService(DataRepository repo, AuthService auth)
        {
            _repo = repo;
            _auth = auth;
        }

        // ==================== START GAME ====================
        public void StartGame()
        {
            if (_auth.CurrentUser == null)
            {
                Console.WriteLine("Error: no active user.");
                return;
            }

            Console.Clear();
            Console.WriteLine("=== SUDOKU ===");

            int[,] puzzle = SudokuGenerator.GeneratePuzzle();
            int[,] solution = SudokuSolver.Solve((int[,])puzzle.Clone());

            while (true)
            {
                SudokuPrinter.PrintBoard(puzzle);

                Console.WriteLine("Enter move (row col value), or 0 to exit:");
                Console.Write("Input: ");

                string? input = Console.ReadLine();
                if (input == "0") break;

                string[] parts = input!.Split(' ');
                if (parts.Length != 3)
                {
                    Console.WriteLine("Format must be: r c value (example: 2 3 9)");
                    Pause();
                    continue;
                }

                int r = int.Parse(parts[0]) - 1;
                int c = int.Parse(parts[1]) - 1;
                int v = int.Parse(parts[2]);

                if (puzzle[r, c] != 0)
                {
                    Console.WriteLine("This cell is locked and cannot be changed.");
                    Pause();
                    continue;
                }

                if (solution[r, c] == v)
                {
                    puzzle[r, c] = v;
                    Console.WriteLine("Correct!");
                }
                else
                {
                    Console.WriteLine("Incorrect!");
                    _auth.CurrentUser.Rating -= 1;
                    _repo.SaveUsers();
                }

                if (SudokuValidator.IsSolved(puzzle))
                {
                    Console.WriteLine("Congratulations! You solved the puzzle!");
                    _auth.CurrentUser.Rating += 10;

                    _repo.History.Add(new GameHistory(_auth.CurrentUser.Username, DateTime.Now, true));
                    _repo.SaveAll();

                    Pause();
                    return;
                }

                Pause();
            }

            _repo.History.Add(new GameHistory(_auth.CurrentUser.Username, DateTime.Now, false));
            _repo.SaveAll();
        }

        // ==================== SHOW RATING ====================
        public void ShowRating()
        {
            Console.Clear();

            if (_auth.CurrentUser == null)
            {
                Console.WriteLine("No active user.");
                Pause();
                return;
            }

            Console.WriteLine("=== Rating ===");
            Console.WriteLine($"Your rating: {_auth.CurrentUser.Rating}");
            Pause();
        }

        // ==================== SHOW HISTORY ====================
        public void ShowHistory()
        {
            Console.Clear();

            if (_auth.CurrentUser == null)
            {
                Console.WriteLine("No active user.");
                Pause();
                return;
            }

            Console.WriteLine("=== Game History ===");

            var items = _repo.History
                .Where(h => h.Username == _auth.CurrentUser.Username)
                .OrderByDescending(h => h.Date);

            foreach (var h in items)
            {
                Console.WriteLine($"{h.Date}: {(h.Won ? "Win" : "Loss")}");
            }

            Pause();
        }

        private void Pause()
        {
            Console.WriteLine("Press Enter...");
            Console.ReadLine();
        }
    }
}
