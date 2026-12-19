using FitnessTrackerAssignment.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    public partial class GoalSettingsForm : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private readonly DashboardService _dashboardService = new DashboardService();

        private static readonly Color Ok = Color.FromArgb(80, 255, 160);
        private static readonly Color Err = Color.FromArgb(255, 64, 160);
        private static readonly Color Pending = Color.FromArgb(255, 200, 80);

        public GoalSettingsForm(int userId, string username)
        {
            InitializeComponent();
            _userId = userId;
            _username = username;

            // Default Maximum က 100 မို့ 300 လို goal မထည့်နိုင်လို့ ကိုယ်တိုင် သတ်မှတ်တယ်
            numCalories.Minimum = 0;
            numCalories.Maximum = 10000;
            numCalories.Increment = 50;

            numWeekly.Minimum = 0;
            numWeekly.Maximum = 14;

            cboFocus.SelectedIndex = 0;
        }

        private void GoalSettingsForm_Load(object sender, EventArgs e)
        {
            LoadGoals();
        }

        // ───────────── Load ─────────────
        private void LoadGoals()
        {
            int kcal = 0, sessions = 0, focusIndex = 0;

            try
            {
                _dashboardService.ClearError();
                kcal = _dashboardService.GetCalorieGoal(_userId);
                if (!string.IsNullOrEmpty(_dashboardService.LastError))
                {
                    ShowStatus("Could not load goal: " + _dashboardService.LastError, false);
                    kcal = 0;
                }
            }
            catch (Exception ex)
            {
                ShowStatus("Could not load goal: " + ex.Message, false);
            }

            _dashboardService.ClearError();
            _dashboardService.GetExtraGoals(_userId, out sessions, out focusIndex);
            if (!string.IsNullOrEmpty(_dashboardService.LastError))
                ShowStatus("Could not load weekly/focus goals: " + _dashboardService.LastError, false);

            numCalories.Value = Math.Min(numCalories.Maximum, Math.Max(numCalories.Minimum, kcal));
            numWeekly.Value = Math.Min(numWeekly.Maximum, Math.Max(numWeekly.Minimum, sessions));
            cboFocus.SelectedIndex = (focusIndex >= 0 && focusIndex < cboFocus.Items.Count) ? focusIndex : 0;

            RefreshCurrentLabels();
            ShowGoalProgress();
        }

        // ───────────── Save ─────────────
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Goal သည် 0 ထက် ကြီးရမယ်
            if ((int)numCalories.Value <= 0)
            {
                ShowStatus("Please enter a daily calorie target greater than 0.", false);
                numCalories.Focus();
                return;
            }

            try
            {
                _dashboardService.ClearError();
                if (!_dashboardService.SaveGoals(_userId, (int)numCalories.Value,
                                                 (int)numWeekly.Value, cboFocus.SelectedIndex))
                {
                    ShowStatus("Could not save goals: " + _dashboardService.LastError, false);
                    return;
                }

                RefreshCurrentLabels();
                ShowGoalProgress();
                ShowStatus("Goals updated successfully!", true);
            }
            catch (Exception ex)
            {
                ShowStatus("Could not save goals: " + ex.Message, false);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();   // Dashboard ရဲ့ OpenChild က FormClosed မှာ progress ကို refresh လုပ်ပြီး ပြန်ပြမယ်
        }

        // ───────────── UI helpers ─────────────
        private void RefreshCurrentLabels()
        {
            lblCurCal.Text = "•  Daily Calorie Burn Target : " + (int)numCalories.Value + " kcal";
            lblCurWeekly.Text = "•  Weekly Workout Frequency  : " + (int)numWeekly.Value + " Sessions";
            lblCurFocus.Text = "•  Primary Focus            : " + cboFocus.SelectedItem;
        }

        // ယနေ့ burned calories ကို goal နဲ့ နှိုင်းယှဉ်ပြီး Goal achieved ဟုတ်/မဟုတ် ပြမယ်
        private void ShowGoalProgress()
        {
            _dashboardService.ClearError();
            int burned = _dashboardService.GetCaloriesBurnedToday(_userId);

            if (!string.IsNullOrEmpty(_dashboardService.LastError))
            {
                lblGoalProgress.ForeColor = Err;
                lblGoalProgress.Text = "Could not check progress: " + _dashboardService.LastError;
                return;
            }

            int target = (int)numCalories.Value;

            if (target <= 0)
            {
                lblGoalProgress.ForeColor = Pending;
                lblGoalProgress.Text = "No goal set yet. Enter a target and press Save.";
            }
            else if (burned >= target)
            {
                lblGoalProgress.ForeColor = Ok;
                lblGoalProgress.Text = "Goal achieved! " + burned + " / " + target + " kcal today";
            }
            else
            {
                lblGoalProgress.ForeColor = Pending;
                lblGoalProgress.Text = "Goal not achieved yet: " + burned + " / " + target +
                                       " kcal (" + (target - burned) + " kcal to go)";
            }
        }

        private void ShowStatus(string text, bool success)
        {
            lblStatus.ForeColor = success ? Ok : Err;
            lblStatus.Text = text;
        }
    }
}