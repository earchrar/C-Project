using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace FitnessTrackerAssignment.Services
{
    public class DatabaseManager
    {
        // XAMPP MySQL Connection String (Default: Server=localhost, User=root, Password=အလွတ်)
        private string connectionString = "Server=localhost;Database=fitness_tracker_db;Uid=root;Pwd=;";

        // နောက်ဆုံး ဖြစ်ခဲ့တဲ့ database error စာသား (မရှိရင် null)
        // Form တွေက ဒါကိုဖတ်ပြီး MessageBox ပြလို့ရတယ် — Console ကို မကြည့်ရတော့ဘူး
        public string LastError { get; private set; }

        public void ClearError()
        {
            LastError = null;
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        // INSERT, UPDATE, DELETE Query များအတွက်
        public bool ExecuteQuery(string query, MySqlParameter[] parameters = null)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (parameters != null) cmd.Parameters.AddRange(parameters);
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                Console.WriteLine("Database Error: " + ex.Message);
                return false;
            }
        }

        // SELECT Query များအတွက် DataTable ပြန်ထုတ်ပေးရန်
        public DataTable SelectQuery(string query, MySqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (parameters != null) cmd.Parameters.AddRange(parameters);
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                Console.WriteLine("Database Error: " + ex.Message);
            }
            return dt;
        }
    }
}