using FitnessTrackerAssignment.Models;
using FitnessTrackerAssignment.Services;
using Mysqlx.Crud;
using System;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    public partial class YogaForm : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private readonly DashboardService _dashboardService = new DashboardService();

        public YogaForm(int userId, string username)
        {
            InitializeComponent();
            _userId = userId;
            _username = username;

            dtpDate.Value = DateTime.Now;
        }

        // Designer အတွက်
        public YogaForm() : this(0, "User") { }

        private void YogaForm_Load(object sender, EventArgs e)
        {
            ActiveControl = txtPoses;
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
            if (!int.TryParse(txtPoses.Text.Trim(), out int poses) || poses <= 0)
            {
                ShowWarning("Please enter a valid pose count.", txtPoses);
                return;
            }

            if (cmbDifficulty.SelectedIndex < 0)
            {
                ShowWarning("Please select a difficulty level.", cmbDifficulty);
                return;
            }

            if (!int.TryParse(txtTime.Text.Trim(), out int minutes) || minutes <= 0)
            {
                ShowWarning("Please enter a valid time in minutes.", txtTime);
                return;
            }

            // 2. Activity object ဆောက် (calorie တွက်တာကို model က လုပ်တယ်)
            string level = cmbDifficulty.SelectedItem.ToString();
            Activity yoga = new Yoga(poses, level, minutes);

            // 3. Save
            try
            {
                _dashboardService.ClearError();

                if (!_dashboardService.AddActivity(_userId, yoga))
                {
                    MessageBox.Show("Could not save activity:\n" + _dashboardService.LastError,
                        "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(yoga.GetSummary() + "\nDate: " + dtpDate.Value.ToString("yyyy-MM-dd"),
                    "Yoga Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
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