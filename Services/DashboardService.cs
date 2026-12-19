using FitnessTrackerAssignment.Models;
using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace FitnessTrackerAssignment.Services
{
    public class DashboardService
    {
        private readonly DatabaseManager dbManager = new DatabaseManager();

        // Database error ရှိရင် စာသား၊ မရှိရင် null (Form က MessageBox ပြဖို့)
        public string LastError { get { return dbManager.LastError; } }
        public void ClearError() { dbManager.ClearError(); }

        // User သတ်မှတ်ထားတဲ့ calorie ပန်းတိုင် (မသတ်မှတ်ရသေးရင် 0)
        public int GetCalorieGoal(int userId)
        {
            DataTable dt = dbManager.SelectQuery(
                "SELECT target_kcal FROM calorie_goals WHERE user_id = @uid",
                new[] { new MySqlParameter("@uid", userId) });

            if (dt == null || dt.Rows.Count == 0 || dt.Rows[0][0] == DBNull.Value) return 0;
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        // ယနေ့ လုပ်ထားတဲ့ activity အားလုံးရဲ့ calburned ပေါင်းလဒ်
        // (activity_date ကို function နဲ့ မခြုံဘဲ range နဲ့ စစ်တာမို့ index သုံးနိုင်ပြီး DATE/DATETIME နှစ်မျိုးလုံး အလုပ်လုပ်တယ်)
        public int GetCaloriesBurnedToday(int userId)
        {
            DataTable dt = dbManager.SelectQuery(
                "SELECT COALESCE(SUM(calburned), 0) FROM activities " +
                "WHERE user_id = @uid " +
                "AND activity_date >= CURDATE() " +
                "AND activity_date <  CURDATE() + INTERVAL 1 DAY",
                new[] { new MySqlParameter("@uid", userId) });

            if (dt == null || dt.Rows.Count == 0 || dt.Rows[0][0] == DBNull.Value) return 0;
            return (int)Math.Round(Convert.ToDouble(dt.Rows[0][0]));
        }

        // Goal မရှိသေးရင် INSERT၊ ရှိပြီးသားဆိုရင် UPDATE
        // (calorie_goals.user_id က PRIMARY KEY / UNIQUE ဖြစ်ရမယ်)
        public bool SaveCalorieGoal(int userId, int goal)
        {
            return dbManager.ExecuteQuery(
                "INSERT INTO calorie_goals (user_id, target_kcal) VALUES (@uid, @goal) " +
                "ON DUPLICATE KEY UPDATE target_kcal = @goal",
                new[]
                {
                    new MySqlParameter("@uid", userId),
                    new MySqlParameter("@goal", goal)
                });
        }

        // Activity form တစ်ခုချင်းစီက Save နှိပ်တဲ့အခါ ခေါ်ပါ => Dashboard ရဲ့ Burned Today တက်လာမယ်
        //   ဥပမာ: new DashboardService().AddActivity(_userId, "Walking", 30, 120);
        public bool AddActivity(int userId, string activityType, int durationMinutes, double caloriesBurned)
        {
            if (string.IsNullOrWhiteSpace(activityType)) throw new ArgumentException("activityType is required.");
            if (caloriesBurned < 0) throw new ArgumentOutOfRangeException("caloriesBurned");

            return dbManager.ExecuteQuery(
                "INSERT INTO activities (user_id, activity_type, duration_minutes, calburned, activity_date) " +
                "VALUES (@uid, @type, @mins, @cal, NOW())",
                new[]
                {
                    new MySqlParameter("@uid", userId),
                    new MySqlParameter("@type", activityType),
                    new MySqlParameter("@mins", durationMinutes),
                    new MySqlParameter("@cal", caloriesBurned)
                });
        }

        // Activity object တစ်ခုလုံးကို လက်ခံတဲ့ overload (Polymorphism: Walking/Yoga/... ဘာဖြစ်ဖြစ် အလုပ်လုပ်တယ်)

        public bool AddActivity(int userId, Activity activity)
        {
            if (activity == null) throw new ArgumentNullException("activity");
            return AddActivity(userId, activity.Name, activity.DurationMinutes, activity.CalculateCalories());
        }

        // Weekly sessions + focus (မရှိသေးရင် default 4 / 0)
        public void GetExtraGoals(int userId, out int weeklySessions, out int focusIndex)
        {
            weeklySessions = 0;
            focusIndex = 0;

            DataTable dt = dbManager.SelectQuery(
                "SELECT weekly_sessions, focus_index FROM calorie_goals WHERE user_id = @uid",
                new[] { new MySqlParameter("@uid", userId) });

            if (dt == null || dt.Rows.Count == 0) return;
            if (dt.Rows[0][0] != DBNull.Value) weeklySessions = Convert.ToInt32(dt.Rows[0][0]);
            if (dt.Rows[0][1] != DBNull.Value) focusIndex = Convert.ToInt32(dt.Rows[0][1]);
        }

        // Goal ၃ ခုလုံးကို တစ်ခါတည်း သိမ်းမယ်
        public bool SaveGoals(int userId, int kcal, int weeklySessions, int focusIndex)
        {
            return dbManager.ExecuteQuery(
                "INSERT INTO calorie_goals (user_id, target_kcal, weekly_sessions, focus_index) " +
                "VALUES (@uid, @kcal, @weekly, @focus) " +
                "ON DUPLICATE KEY UPDATE target_kcal = @kcal, weekly_sessions = @weekly, focus_index = @focus",
                new[]
                {
            new MySqlParameter("@uid", userId),
            new MySqlParameter("@kcal", kcal),
            new MySqlParameter("@weekly", weeklySessions),
            new MySqlParameter("@focus", focusIndex)
                });
        }

    }
}