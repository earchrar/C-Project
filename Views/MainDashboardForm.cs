using FitnessTrackerAssignment.Models;
using FitnessTrackerAssignment.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    public partial class MainDashboardForm : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private User _user;
        private readonly DashboardService _dashboardService = new DashboardService();

        // Designer အတွက် (ရှိပြီးသား code မှာ မလိုရင် ဖျက်လို့ရ)
        public MainDashboardForm(int userId, string username)
        {
            InitializeComponent();

            if (userId <= 0)
                throw new ArgumentException("Invalid userId. Check AuthService.");

            _userId = userId;
            _username = username;

            // Profile form မှာလိုပဲ username ရဲ့ ပထမစာလုံးကို avatar ထဲမှာ ပြမယ် (ဥပမာ Rzarni001 => R)
            string name = string.IsNullOrWhiteSpace(username) ? "User" : username.Trim();
            lblUsername.Text = name;
            avatar.Letter = name.Substring(0, 1).ToUpperInvariant();
        }

        // Login က User object ကို ပို့ချင်ရင် ဒီ overload ကို သုံးနိုင်
        public MainDashboardForm(User user) : this(user.UserId, user.Username)
        {
            _user = user;
        }

        private void MainDashboardForm_Load(object sender, EventArgs e)
        {
            RefreshGoal();
        }

        // ───────────── Calorie goal & progress ─────────────
        private void RefreshGoal()
        {
            try
            {
                _dashboardService.ClearError();
                goalPanel.Target = _dashboardService.GetCalorieGoal(_userId);
                goalPanel.Burned = _dashboardService.GetCaloriesBurnedToday(_userId);

                // DatabaseManager က error ကို မျိုထားတာမို့ ဒီမှာ စစ်ပြီး ပြရမယ်
                if (!string.IsNullOrEmpty(_dashboardService.LastError))
                {
                    MessageBox.Show("Could not load goal data:\n" + _dashboardService.LastError, "Database error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load goal data:\n" + ex.Message, "Database error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSetGoal_Click(object sender, EventArgs e)
        {
            int? goal = AskGoal(this, goalPanel.Target);
            if (goal == null) return;

            try
            {
                _dashboardService.ClearError();
                if (!_dashboardService.SaveCalorieGoal(_userId, goal.Value))
                {
                    MessageBox.Show("Could not save goal:\n" + _dashboardService.LastError, "Database error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                RefreshGoal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save goal:\n" + ex.Message, "Database error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ShowGoalSettings()
        {
            OpenChild(new GoalSettingsForm(_userId, _username));
        }

        private void Card_Click(object sender, EventArgs e)
        {
            Control clicked = (Control)sender;

            // child control ကို နှိပ်မိရင် parent card ရဲ့ Tag ကို သုံးမယ်
            string activity = clicked.Tag as string;
            if (activity == null && clicked.Parent != null)
                activity = clicked.Parent.Tag as string;

            Form f = CreateActivityForm(activity);

            if (f == null)
            {
                MessageBox.Show("Please select a valid activity.", "Activity not found",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            OpenChild(f);
        }

        private Form CreateActivityForm(string activity)
        {
             if (activity == "Walking")   return new WalkingForm(_userId, _username);
             if (activity == "Swimming")  return new SwimmingForm(_userId, _username);
             if (activity == "Cycling")   return new CyclingForm(_userId, _username);
             if (activity == "Jumping")   return new JumpingForm(_userId, _username);
             if (activity == "Yoga")      return new YogaForm(_userId, _username);
             if (activity == "Badminton") return new BadmintonForm(_userId, _username);
             return null;
        }

        private void OpenChild(Form child)
        {
            Hide();
            child.FormClosed += (s, e) =>
            {
                if (IsDisposed) return;   
                RefreshGoal();
                Show();
                CheckGoalAchieved();
            };
            child.Show();
        }

        // ───────────── Navigation ─────────────
        private void navActivities_Click(object sender, EventArgs e) { ShowGoalSettings(); }
        private void btnReports_Click(object sender, EventArgs e) { OpenReports(); }

        private void OpenReports()
        {
            // ReportsForm ရှိရင် OpenChild(new ReportsForm(_userId, _username));
            //MessageBox.Show("Reports form is not created yet.", "Coming soon",
            //    MessageBoxButtons.OK, MessageBoxIcon.Information);
            OpenChild(new ReportsForm(_userId, _username));
        }

        private void navProfile_Click(object sender, EventArgs e)
        {
            if (_user != null) OpenChild(new UserProfileForm(_user));
            else OpenChild(new UserProfileForm(_userId));
        }

        private void MainDashboardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            //if (LoggedOut)
            //{
            //    new UserLoginForm().Show();   // Login ပြန်ပြ
            //}
            //else
            //{
            //    Application.Exit();       // X နှိပ်ပိတ်ရင် app ပိတ်
            //}
        }
        private bool _goalAnnounced;   // Goal ပြည့်တာကို တစ်ကြိမ်ပဲ ပြဖို့

        private void CheckGoalAchieved()
        {
            bool reached = goalPanel.Target > 0 && goalPanel.Burned >= goalPanel.Target;

            if (reached && !_goalAnnounced)
            {
                MessageBox.Show(
                    "Goal achieved! You burned " + goalPanel.Burned + " of " + goalPanel.Target + " kcal today.",
                    "Congratulations", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            _goalAnnounced = reached;   // Goal မပြည့်သေးရင် false ပြန်ဖြစ်မယ်
        }


        public bool LoggedOut { get; set; }

        private void navLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to log out?", "Logout",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            LoggedOut = true;
            Close();   // Login က FormClosed မှာ ကိုယ့်ကိုယ်ကို ပြန်ပြမယ်
        }

        // ───────────── Themed "Set Goal" dialog ─────────────
        private static int? AskGoal(IWin32Window owner, int current)
        {
            using (var dlg = new Form())
            {
                dlg.Text = "Set Calorie Goal";
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.ClientSize = new Size(340, 170);
                dlg.BackColor = Color.FromArgb(20, 24, 48);

                var lbl = new Label
                {
                    Text = "Daily target (kcal):",
                    ForeColor = Neon.Muted,
                    Font = new Font("Courier New", 10F),
                    AutoSize = true,
                    Location = new Point(24, 24)
                };

                var num = new NumericUpDown
                {
                    Minimum = 50,
                    Maximum = 10000,
                    Increment = 50,
                    Value = Math.Min(10000, Math.Max(300, current)),
                    Font = new Font("Courier New", 14F, FontStyle.Bold),
                    BackColor = Color.FromArgb(30, 36, 66),
                    ForeColor = Neon.Cyan,
                    BorderStyle = BorderStyle.FixedSingle,
                    Location = new Point(24, 54),
                    Width = 292
                };

                var save = new NeonButton { Text = "Save", Accent = Neon.Cyan, Location = new Point(24, 112), Size = new Size(140, 40), BackColor = dlg.BackColor };
                var cancel = new NeonButton { Text = "Cancel", Accent = Neon.Pink, Location = new Point(176, 112), Size = new Size(140, 40), BackColor = dlg.BackColor };
                save.Click += (s, e) => dlg.DialogResult = DialogResult.OK;
                cancel.Click += (s, e) => dlg.DialogResult = DialogResult.Cancel;

                dlg.Controls.AddRange(new Control[] { lbl, num, save, cancel });

                return dlg.ShowDialog(owner) == DialogResult.OK ? (int)num.Value : (int?)null;
            }
        }
    }
}