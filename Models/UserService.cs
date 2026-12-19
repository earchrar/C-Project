using System;
using System.Data;
using FitnessTrackerAssignment.Models;
using MySql.Data.MySqlClient;

namespace FitnessTrackerAssignment.Services
{
    public class UserService
    {
        private readonly DatabaseManager dbManager = new DatabaseManager();

        // ADJUST: table / column နာမည်များကို သင့် database နဲ့ ကိုက်အောင် ပြင်ပါ
        public User GetUserById(int userId)
        {
            DataTable dt = dbManager.SelectQuery(
                "SELECT user_id, username, email, phone, address, gender " +
                "FROM users WHERE user_id = @uid",
                new[] { new MySqlParameter("@uid", userId) });

            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new User(
                Convert.ToInt32(r["user_id"]),
                Convert.ToString(r["username"]),
                Convert.ToString(r["email"]),
                "",                               // password ကို မဖတ်ပါ
                Convert.ToString(r["phone"]),
                Convert.ToString(r["address"]),
                Convert.ToString(r["gender"]));
        }
    }
}