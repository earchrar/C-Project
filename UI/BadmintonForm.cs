using FitnessTrackerAssignment.Models;
using FitnessTrackerAssignment.Services;
using Mysqlx.Crud;
using System;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    public partial class BadmintonForm : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private readonly DashboardService _dashboardService = new DashboardService();

        public BadmintonForm(int userId, string username)
        {
            InitializeComponent();
            _userId = userId;
            _username = username;

            dtpDate.Value = DateTime.Now;
        }

        // Designer အတွက်
        public BadmintonForm() : this(0, "User") { }

        private void BadmintonForm_Load(object sender, EventArgs e)
        {
            ActiveControl = txtCount;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (_userId <= 0)
            {
                MessageBox.Show("User not identified. Please log in again.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 1. Validate
            if (!int.TryParse(txtCount.Text.Trim(), out int count) || count <= 0)
            {
                ShowWarning("Please enter a valid games count.", txtCount);
                return;
            }

            if (cmbLevel.SelectedIndex <= 0)
            {
                ShowWarning("Please select a intensity level.", cmbLevel);
                return;
            }

            if (!int.TryParse(txtTime.Text.Trim(), out int minutes) || minutes <= 0)
            {
                ShowWarning("Please enter a valid time in minutes.", txtTime);
                return;
            }

            // 2. Activity object ဆောက်
            string level = cmbLevel.SelectedItem.ToString();
            Activity badminton = new Badminton(count, level, cmbLevel.SelectedIndex, minutes);

            // 3. Save
            try
            {
                _dashboardService.ClearError();

                if (!_dashboardService.AddActivity(_userId, badminton))
                {
                    MessageBox.Show("Could not save activity:\n" + _dashboardService.LastError,
                        "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(badminton.GetSummary() + "\nDate: " + dtpDate.Value.ToString("yyyy-MM-dd"),
                    "Badminton Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MessageBox.Show("Saved successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save activity:\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowWarning(string msg, Control focus)
        {
            MessageBox.Show(msg, "Invalid input",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ActiveControl = focus;
        }
    }
}