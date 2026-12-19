using FitnessTrackerAssignment.Models;
using FitnessTrackerAssignment.Services;
using Mysqlx.Crud;
using System;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    public partial class JumpingForm : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private readonly DashboardService _dashboardService = new DashboardService();

        // User weight မရှိသေးလို့ default 70 kg သုံးထားတယ်
        private const double DefaultWeightKg = 70.0;

        public JumpingForm(int userId, string username)
        {
            InitializeComponent();
            _userId = userId;
            _username = username;

            dtpDate.Value = DateTime.Now;
        }

        // Designer အတွက်
        public JumpingForm() : this(0, "User") { }

        private void JumpingForm_Load(object sender, EventArgs e)
        {
            ActiveControl = txtJumps;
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
            if (!int.TryParse(txtJumps.Text.Trim(), out int jumps) || jumps <= 0)
            {
                ShowWarning("Please enter a valid number of jumps.", txtJumps);
                return;
            }

            if (!int.TryParse(txtSets.Text.Trim(), out int sets) || sets <= 0)
            {
                ShowWarning("Please enter a valid sets count.", txtSets);
                return;
            }

            if (!int.TryParse(txtTime.Text.Trim(), out int minutes) || minutes <= 0)
            {
                ShowWarning("Please enter a valid time in minutes.", txtTime);
                return;
            }

            // 2. Activity object ဆောက်
            Activity jumping = new Jumping(jumps, sets, minutes);

            // 3. Save
            try
            {
                _dashboardService.ClearError();

                if (!_dashboardService.AddActivity(_userId, jumping))
                {
                    MessageBox.Show("Could not save activity:\n" + _dashboardService.LastError,
                        "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(jumping.GetSummary() + "\nDate: " + dtpDate.Value.ToString("yyyy-MM-dd"),
                    "Jumping Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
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