using System.Text.Json;
using SudokuProject.Models;

namespace SudokuProject.Data
{
    public class DataRepository
    {
        private readonly string usersFile = "users.json";
        private readonly string historyFile = "history.json";

        public List<User> Users { get; private set; } = new();
        public List<GameHistory> History { get; private set; } = new();

        public DataRepository()
        {
            LoadData();
        }

        // ==================== LOAD DATA ====================
        private void LoadData()
        {
            if (File.Exists(usersFile))
            {
                string json = File.ReadAllText(usersFile);
                var list = JsonSerializer.Deserialize<List<User>>(json);
                if (list != null) Users = list;
            }

            if (File.Exists(historyFile))
            {
                string json = File.ReadAllText(historyFile);
                var list = JsonSerializer.Deserialize<List<GameHistory>>(json);
                if (list != null) History = list;
            }
        }

        // ==================== SAVE DATA ====================
        public void SaveUsers()
        {
            File.WriteAllText(usersFile, JsonSerializer.Serialize(Users));
        }

        public void SaveHistory()
        {
            File.WriteAllText(historyFile, JsonSerializer.Serialize(History));
        }

        public void SaveAll()
        {
            SaveUsers();
            SaveHistory();
        }
    }
}
