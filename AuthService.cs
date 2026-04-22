using System.Collections.Generic;
using System.Linq;

namespace SuppliMed
{
    // 1. The base models for your users
    class User
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    class Admin : User { }
    class Staff : User { }

    // 2. The Authentication Service
    static class AuthService
    {
        // Simple in-memory database of accounts
        static List<User> users = new List<User>
        {
            new Admin { Username = "admin", Password = "admin123" },
            new Staff { Username = "staff", Password = "staff123" }
        };

        // The method your Login button calls
        public static User? Login(string username, string password)
        {
            // Returns the user if found, or 'null' if credentials are wrong
            return users.FirstOrDefault(u =>
                u.Username == username && u.Password == password);
        }
    }
}