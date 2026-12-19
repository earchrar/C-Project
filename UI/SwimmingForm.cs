using FitnessTrackerAssignment.Models;
using FitnessTrackerAssignment.Services;
using System;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    public partial class SwimmingForm : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private readonly DashboardService _dashboardService = new DashboardService();

        public SwimmingForm(int userId, string username)
        {
            InitializeComponent();
            _userId = userId;
            _username = username;

            dtpDate.Value = DateTime.Now;
        }

        // Designer အတွက်
        public SwimmingForm() : this(0, "User") { }

        private void SwimmingForm_Load(object sender, EventArgs e)
        {
            ActiveControl = txtLaps;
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
            if (!int.TryParse(txtLaps.Text.Trim(), out int laps) || laps <= 0)
            {
                ShowWarning("Please enter a valid number of laps.", txtLaps);
                return;
            }

            if (!int.TryParse(txtTime.Text.Trim(), out int minutes) || minutes <= 0)
            {
                ShowWarning("Please enter a valid time in minutes.", txtTime);
                return;
            }

            if (!int.TryParse(txtHeartRate.Text.Trim(), out int heartRate) || heartRate < 40 || heartRate > 220)
            {
                ShowWarning("Please enter a valid heart rate (40 - 220 bpm).", txtHeartRate);
                return;
            }

            // 2. Activity object ဆောက် (calorie တွက်တာကို model က လုပ်တယ်)
            Activity swimming = new Swimming(laps, heartRate, minutes);

            // 3. Save
            try
            {
                _dashboardService.ClearError();

                if (!_dashboardService.AddActivity(_userId, swimming))
                {
                    MessageBox.Show("Could not save activity:\n" + _dashboardService.LastError,
                        "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(swimming.GetSummary() + "\nDate: " + dtpDate.Value.ToString("yyyy-MM-dd"),
                    "Swimming Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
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