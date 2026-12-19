using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using FitnessTrackerAssignment.Services;

namespace FitnessTrackerAssignment
{
    public partial class ReportsForm : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private readonly DatabaseManager _db = new DatabaseManager();

        public ReportsForm(int userId, string username)
        {
            InitializeComponent();
            _userId = userId;
            _username = username;
            dgvRecords.AutoGenerateColumns = false;   // Designer ထဲက column ၅ ခုကိုပဲ သုံးမယ်
            cboActivity.SelectedIndex = 0;            // All Activities
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();   // Dashboard ရဲ့ OpenChild က FormClosed မှာ Dashboard ကို ပြန်ပြမယ်
        }

        private void LoadReport()
        {
            string filter = cboActivity.SelectedItem.ToString();

            _db.ClearError();
            DataTable table = QueryRecords(filter);

            // DB error ရှိရင် MessageBox ပြမယ်
            if (_db.LastError != null)
            {
                MessageBox.Show("Report ဆွဲမရပါ: " + _db.LastError,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            dgvRecords.DataSource = table;

            // Chart: activity တစ်ခုချင်းစီရဲ့ calburned စုစုပေါင်း
            string[] names = { "Walking", "Swimming", "Cycling", "Jumping", "Yoga", "Badminton" };
            var totals = new List<KeyValuePair<string, double>>();
            foreach (string n in names)
            {
                double sum = table.Rows.Cast<DataRow>()
                    .Where(r => string.Equals(Convert.ToString(r["activity_type"]), n, StringComparison.OrdinalIgnoreCase))
                    .Sum(r => r["calburned"] == DBNull.Value ? 0 : Convert.ToDouble(r["calburned"]));
                totals.Add(new KeyValuePair<string, double>(n, sum));
            }
            chart.SetData(totals);

            double total = totals.Sum(t => t.Value);
            lblTotal.Text = string.Format("Records: {0}   |   Total: {1:N2} kcal", table.Rows.Count, total);
        }

        // Columns: activity_id, user_id, activity_type, activity_date, duration_minutes, calburned
        // "All Activities" ဆိုရင် activity_type condition မထည့်ဘူး၊ user_id နဲ့ပဲ စစ်မယ်။
        private DataTable QueryRecords(string filter)
        {
            string sql =
                "SELECT activity_id, user_id, activity_type, " +
                "DATE_FORMAT(activity_date, '%Y-%m-%d %H:%i') AS activity_date, " +
                "duration_minutes, calburned " +
                "FROM activities WHERE user_id = @uid ";

            var parameters = new List<MySqlParameter>
            {
                new MySqlParameter("@uid", _userId)
            };

            if (filter != "All Activities")
            {
                sql += "AND activity_type = @type ";
                parameters.Add(new MySqlParameter("@type", filter));
            }

            sql += "ORDER BY activity_date ASC, activity_id ASC";

            DataTable dt = _db.SelectQuery(sql, parameters.ToArray());

            // Query fail ဖြစ်ရင်လည်း grid/chart မကျိုးအောင် column တွေပါတဲ့ empty table ပြန်ပေးမယ်
            if (dt == null || dt.Columns.Count == 0)
            {
                dt = new DataTable();
                dt.Columns.Add("activity_id", typeof(int));
                dt.Columns.Add("user_id", typeof(int));
                dt.Columns.Add("activity_type", typeof(string));
                dt.Columns.Add("activity_date", typeof(string));
                dt.Columns.Add("duration_minutes", typeof(int));
                dt.Columns.Add("calburned", typeof(double));
            }
            return dt;
        }
    }
}