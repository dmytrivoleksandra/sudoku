using SudokuProject.Data;
using SudokuProject.Models;

namespace SudokuProject.Services
{
    public class AuthService
    {
        private readonly DataRepository _repo;

        public User? CurrentUser { get; private set; }

        public AuthService(DataRepository repo)
        {
            _repo = repo;
        }

        // ==================== REGISTRATION ====================
        public bool Register(string username, string password)
        {
            if (_repo.Users.Any(u => u.Username == username))
                return false;

            _repo.Users.Add(new User(username, password));
            _repo.SaveUsers();
            return true;
        }

        // ==================== LOGIN ====================
        public bool Login(string username, string password)
        {
            var user = _repo.Users
                .FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user == null)
                return false;

            CurrentUser = user;
            return true;
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}
