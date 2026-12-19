using FitnessTrackerAssignment.Models;
using FitnessTrackerAssignment.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    public partial class UserProfileForm : Form
    {
        private readonly User _user;

        // Needed by the WinForms designer
        public UserProfileForm() : this(new User("", "", "", "", "", ""))
        {
        }

        // Dashboard ကနေ userId နဲ့ ဖွင့်တဲ့အခါ
        public UserProfileForm(int userId) : this(LoadUser(userId))
        {
        }

        public UserProfileForm(User user)
        {
            InitializeComponent();
            _user = user ?? new User("", "", "", "", "", "");
        }

        private static User LoadUser(int userId)
        {
            try
            {
                return new UserService().GetUserById(userId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load profile:\n" + ex.Message, "Database error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void UserProfileForm_Load(object sender, EventArgs e)
        {
            ShowProfile();
        }

        /// <summary>Sidebar (Welcome, username) နဲ့ Profile Information box ကို data နဲ့ ဖြည့်သည်။</summary>
        private void ShowProfile()
        {
            string name = string.IsNullOrWhiteSpace(_user.Username) ? "User" : _user.Username.Trim();

            lblUsername.Text = name;
            avatar.Letter = name.Substring(0, 1).ToUpperInvariant();

            infoPanel.Username = _user.Username;
            infoPanel.Email = _user.Email;
            infoPanel.Phone = _user.Phone;
            infoPanel.Address = _user.Address;
            infoPanel.Gender = _user.Gender;
        }

        private void navDashboard_Click(object sender, EventArgs e)
        {
            // Dashboard က Hide လုပ်ထားတာမို့ ဒီ form ကို ပိတ်လိုက်ရင် Dashboard ပြန်ပေါ်မယ်
            this.Close();
        }

        private void navActivities_Click(object sender, EventArgs e)
        {
            var dashboard = Application.OpenForms.OfType<MainDashboardForm>()
                                       .FirstOrDefault(d => !d.IsDisposed);
            this.Close();                      // Dashboard ပြန်ပေါ်မယ်
            if (dashboard != null) dashboard.ShowGoalSettings();
        }

        private void navLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            // Dashboard ပိတ်ရင် ဒီ form ပါ လိုက်ပိတ်နိုင်လို့ အရင်ပိတ်ထားမယ်
            var dashboards = Application.OpenForms.OfType<MainDashboardForm>().ToList();

            this.Hide();
            if (!this.IsDisposed) this.Close();

            foreach (MainDashboardForm d in dashboards)
            {
                if (d.IsDisposed) continue;
                d.LoggedOut = true;
                d.Close();               // FormClosed ထဲမှာ Login ပြန်ပေါ်မယ်
            }
        }

    }
}