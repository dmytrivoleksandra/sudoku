using SudokuProject.Services;

namespace SudokuProject.UI
{
    public class ConsoleUI
    {
        private readonly AuthService _auth;
        private readonly GameService _game;

        public ConsoleUI(AuthService auth, GameService game)
        {
            _auth = auth;
            _game = game;
        }

        public void Run()
        {
            while (true)
            {
                if (_auth.CurrentUser == null)
                    ShowMainMenu();
                else
                    ShowUserMenu();
            }
        }

        private void ShowMainMenu()
        {
            var actions = new Dictionary<string, Action>
            {
                { "1", Register },
                { "2", Login },
                { "3", Exit }
            };

            RenderMenu("SUDOKU GAME", actions);
        }

        private void ShowUserMenu()
        {
            var actions = new Dictionary<string, Action>
            {
                { "1", _game.StartGame },
                { "2", _game.ShowRating },
                { "3", _game.ShowHistory },
                { "4", _auth.Logout }
            };

            RenderMenu($"Welcome, {_auth.CurrentUser!.Username}", actions);
        }

        private void RenderMenu(string title, Dictionary<string, Action> actions)
        {
            Console.Clear();
            Console.WriteLine($"=== {title} ===");

            foreach (var item in actions.Keys)
                Console.WriteLine($"{item}. {actions[item].Method.Name}");

            Console.Write("Your choice: ");
            var choice = Console.ReadLine();

            if (choice != null && actions.ContainsKey(choice))
                actions[choice].Invoke();
            else
                ShowError();
        }

        private void Register()
        {
            Console.Clear();
            Console.Write("Username: ");
            var username = Console.ReadLine();

            Console.Write("Password: ");
            var password = Console.ReadLine();

            if (!_auth.Register(username!, password!))
                Console.WriteLine("User already exists!");
            else
                Console.WriteLine("Registration successful!");

            Pause();
        }

        private void Login()
        {
            Console.Clear();
            Console.Write("Username: ");
            var username = Console.ReadLine();

            Console.Write("Password: ");
            var password = Console.ReadLine();

            if (!_auth.Login(username!, password!))
                Console.WriteLine("Invalid credentials!");
            else
                Console.WriteLine("Login successful!");

            Pause();
        }

        private void Exit()
        {
            Environment.Exit(0);
        }

        private void ShowError()
        {
            Console.WriteLine("Invalid choice!");
            Pause();
        }

        private void Pause()
        {
            Console.WriteLine("Press Enter...");
            Console.ReadLine();
        }
    }
}
