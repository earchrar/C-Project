using System.Security.Cryptography;
using System.Text;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Text.RegularExpressions;
using FitnessTrackerAssignment.Models;


namespace FitnessTrackerAssignment.Services
{
    public class AuthService
    {
        private DatabaseManager dbManager;

        public AuthService()
        {
            dbManager = new DatabaseManager();
        }

        // Username Validation: စာလုံးနှင့် နံပါတ်များသာ ပါဝင်ရမည်
        public bool IsValidUsername(string username)
        {
            return Regex.IsMatch(username, "^[a-zA-Z0-9]+$");
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2")); // lowercase hex, MySQL SHA2() နဲ့ တူတယ်
                return sb.ToString();
            }
        }

        // Password Validation: အတိအကျ ၁၂ လုံး၊ အနည်းဆုံး အက္ခရာကြီး ၁ လုံးနှင့် အသေး ၁ လုံး ပါရမည်
        public bool IsValidPassword(string password)
        {
            if (password.Length != 12) return false;

            bool hasUpper = false;
            bool hasLower = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                if (char.IsLower(c)) hasLower = true;
            }

            return hasUpper && hasLower;
        }

        public bool AuthenticateUser(string username, string password, out string message, out User user)
        {
            user = null;

            string query = "SELECT * FROM users WHERE username = @username AND password = @password";
            MySqlParameter[] parameters = {
                new MySqlParameter("@username", username),
                new MySqlParameter("@password", HashPassword(password))
            };

            DataTable dt = dbManager.SelectQuery(query, parameters);
            if (dt.Rows.Count == 0)
            {
                message = "Invalid username or password.";
                return false;
            }

            DataRow row = dt.Rows[0];

            int id;
            if (!int.TryParse(ReadText(row, "userid"), out id) || id <= 0)
            {
                message = "Login error: could not read userid from the users table.";
                user = null;
                return false;
            }

            user = new User(
                id,
                ReadText(row, "username"),
                ReadText(row, "email"),
                string.Empty,
                ReadText(row, "phone"),
                ReadText(row, "address"),
                ReadText(row, "gender"));

            message = "Login successful!";
            return true;
        }

        public bool AuthenticateUser(string username, string password, out string message)
        {
            User user;
            return AuthenticateUser(username, password, out message, out user);
        }

        private static string ReadText(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row[column] == DBNull.Value) return string.Empty;
            return row[column].ToString();
        }

        // အသုံးပြုသူအသစ် မှတ်ပုံတင်ခြင်းနှင့် Validation စစ်ဆေးခြင်း
        public bool RegisterUser(User user, out string message)
        {
            // ၁။ Username တွင် စာလုံးနှင့် နံပါတ်များသာ ပါဝင်ရမည် (Assignment Rule)
            if (!IsValidUsername(user.Username))
            {
                message = "Username can only contain letters and numbers (no special characters).";
                return false;
            }

            // ၂။ Password သည် အတိအကျ ၁၂ လုံးဖြစ်ပြီး အနည်းဆုံး အက္ခရာကြီး ၁ လုံးနှင့် အသေး ၁ လုံး ပါရမည် (Assignment Rule)
            if (!IsValidPassword(user.Password))
            {
                message = "Password must be exactly 12 characters long and contain at least one uppercase and one lowercase letter.";
                return false;
            }

            // ၃။ Username ထပ်နေခြင်း ရှိမရှိ စစ်ဆေးခြင်း
            string checkQuery = "SELECT * FROM users WHERE username = @username";
            MySqlParameter[] checkParams = {
                new MySqlParameter("@username", user.Username)
            };

            DataTable dt = dbManager.SelectQuery(checkQuery, checkParams);
            if (dt.Rows.Count > 0)
            {
                message = "Username already exists. Please choose a different username.";
                return false;
            }

            // ၄။ XAMPP Database (users table) ထဲသို့ အချက်အလက်များ INSERT လုပ်ခြင်း
            string insertQuery = "INSERT INTO users (username, email, password, phone, address, gender) VALUES (@username, @email, @password, @phone, @address, @gender)";
            MySqlParameter[] insertParams = {
                new MySqlParameter("@username", user.Username),
                new MySqlParameter("@email", user.Email),
                new MySqlParameter("@password", HashPassword(user.Password)),
                new MySqlParameter("@phone", user.Phone),
                new MySqlParameter("@address", user.Address),
                new MySqlParameter("@gender", user.Gender)
            };

            bool success = dbManager.ExecuteQuery(insertQuery, insertParams);
            if (success)
            {
                message = "Registration successful! You can now sign in.";
                return true;
            }
            else
            {
                message = "Registration failed due to a database error. Please try again.";
                return false;
            }
        }
    }
}