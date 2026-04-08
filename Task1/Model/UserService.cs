using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Task1.Model
{
    public class UserService
    {
        private static UserService _instance;
        public static UserService Instance => _instance ??= new UserService();

        private string _usersFile;
        private List<User> _users;

        public User CurrentUser { get; private set; }

        private UserService()
        {
            _usersFile = Path.Combine(FileSystem.AppDataDirectory, "users.json");
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                if (File.Exists(_usersFile))
                {
                    var json = File.ReadAllText(_usersFile);
                    _users = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
                }
                else
                {
                    _users = new List<User>();
                }
            }
            catch
            {
                _users = new List<User>();
            }
        }

        private void SaveUsers()
        {
            var json = JsonSerializer.Serialize(_users);
            File.WriteAllText(_usersFile, json);
        }

        public bool Register(string username, string password, string email)
        {
            if (_users.Any(u => u.Username == username))
                return false;

            var user = new User
            {
                Id = _users.Count > 0 ? _users.Max(u => u.Id) + 1 : 1,
                Username = username,
                Password = password,
                Email = email,
                CreatedAt = DateTime.Now
            };

            _users.Add(user);
            SaveUsers();
            return true;
        }

        public bool Login(string username, string password)
        {
            var user = _users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                CurrentUser = user;
                return true;
            }
            return false;
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public void UpdateAvatar(int userId, string avatarPath)
        {
            var user = _users.FirstOrDefault(u => u.Id == userId);
            if (user != null)
            {
                user.AvatarPath = avatarPath;
                SaveUsers();
                if (CurrentUser?.Id == userId)
                    CurrentUser = user;
            }
        }
    }
}
