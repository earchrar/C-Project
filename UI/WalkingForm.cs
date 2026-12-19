using System;
using System.Windows.Forms;
using FitnessTrackerAssignment.Models;
using FitnessTrackerAssignment.Services;

namespace FitnessTrackerAssignment
{
    public partial class WalkingForm : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private readonly DashboardService _dashboardService = new DashboardService();

        public WalkingForm(int userId, string username)
        {
            InitializeComponent();
            _userId = userId;
            _username = username;
            dtpDate.Value = DateTime.Now;
        }

        // Designer အတွက်
        public WalkingForm() : this(0, "User") { }

        private void WalkingForm_Load(object sender, EventArgs e)
        {
            ActiveControl = txtSteps;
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
            if (!int.TryParse(txtSteps.Text.Trim(), out int steps) || steps <= 0)
            {
                ShowWarning("Please enter a valid steps count.", txtSteps);
                return;
            }
            if (!double.TryParse(txtDistance.Text.Trim(), out double distance) || distance <= 0)
            {
                ShowWarning("Please enter a valid distance in km.", txtDistance);
                return;
            }
            if (!int.TryParse(txtTime.Text.Trim(), out int minutes) || minutes <= 0)
            {
                ShowWarning("Please enter a valid time in minutes.", txtTime);
                return;
            }

            // 2. Activity object ဆောက် (calorie တွက်တာကို model က လုပ်တယ်)
            Activity walking = new Walking(steps, distance, minutes);

            // 3. Save
            try
            {
                _dashboardService.ClearError();

                if (!_dashboardService.AddActivity(_userId, walking))
                {
                    MessageBox.Show("Could not save activity:\n" + _dashboardService.LastError,
                        "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(walking.GetSummary() + "\nDate: " + dtpDate.Value.ToString("yyyy-MM-dd"),
                    "Walking Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            MessageBox.Show(msg, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ActiveControl = focus;
        }
    }
}