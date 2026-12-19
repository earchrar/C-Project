using FitnessTrackerAssignment.Models;
using FitnessTrackerAssignment.Services;
using System;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    public partial class CyclingForm : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private readonly DashboardService _dashboardService = new DashboardService();

        // User weight မရှိသေးလို့ default 70 kg သုံးထားတယ်
        private const double DefaultWeightKg = 70.0;

        public CyclingForm(int userId, string username)
        {
            InitializeComponent();
            _userId = userId;
            _username = username;

            dtpDate.Value = DateTime.Now;
        }

        // Designer အတွက်
        public CyclingForm() : this(0, "User") { }

        private void CyclingForm_Load(object sender, EventArgs e)
        {
            ActiveControl = txtDistance;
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
            if (!double.TryParse(txtDistance.Text.Trim(), out double distance) || distance <= 0)
            {
                ShowWarning("Please enter a valid distance in km.", txtDistance);
                return;
            }

            if (!double.TryParse(txtSpeed.Text.Trim(), out double speed) || speed <= 0)
            {
                ShowWarning("Please enter a valid average speed in km/h.", txtSpeed);
                return;
            }

            if (!int.TryParse(txtTime.Text.Trim(), out int minutes) || minutes <= 0)
            {
                ShowWarning("Please enter a valid time in minutes.", txtTime);
                return;
            }

            // 2. Activity object ဆောက် (calorie တွက်တာကို model က လုပ်တယ်)
            Activity cycling = new Cycling(distance, speed, minutes);

            // 3. Save
            try
            {
                _dashboardService.ClearError();

                if (!_dashboardService.AddActivity(_userId, cycling))
                {
                    MessageBox.Show("Could not save activity:\n" + _dashboardService.LastError,
                        "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(cycling.GetSummary() + "\nDate: " + dtpDate.Value.ToString("yyyy-MM-dd"),
                    "Cycling Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private static double GetMet(double kmh)
        {
            if (kmh < 16) return 4.0;
            if (kmh < 19) return 6.0;
            if (kmh < 22) return 8.0;
            if (kmh < 26) return 10.0;
            if (kmh < 30) return 12.0;
            return 15.8;
        }

        private void ShowWarning(string msg, Control focus)
        {
            MessageBox.Show(msg, "Invalid input",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ActiveControl = focus;
        }
    }
}