using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FitnessTrackerAssignment.Models;
using FitnessTrackerAssignment.Services;


namespace FitnessTrackerAssignment
{
    public partial class UserLoginForm : Form
    {
        private AuthService authService;
        private bool passwordVisible = false;

        // Security & Failed Attempt Tracking Logic (၃ ကြိမ်မှားလျှင် ၁၅ မိနစ်ပိတ်ရန်)
        private int failedAttemptCount = 0;
        private DateTime lockoutEndTime = DateTime.MinValue;
        private Timer lockoutTimer;

        public UserLoginForm()
        {
            InitializeComponent();

            authService = new AuthService();

            // Lockout Timer Setup
            lockoutTimer = new Timer();
            lockoutTimer.Interval = 1000; // 1 second
            lockoutTimer.Tick += LockoutTimer_Tick;
        }

        private void UserLoginForm_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.PasswordChar = '●';

            btnTogglePassword.Text = "👁";
            lblMessage.Text = "";
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // ၁။ Lockout ဖြစ်နေသေးလား စစ်ခြင်း
            if (DateTime.Now < lockoutEndTime)
            {
                TimeSpan remaining = lockoutEndTime - DateTime.Now;
                MessageBox.Show(
                    $"Account locked. Try again in {remaining.Minutes:D2}:{remaining.Seconds:D2}.",
                    "Account Locked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            errorProvider1.Clear();
            lblMessage.Text = "";

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // ၂။ Username / Password အလွတ်ဖြစ်နေရင် MessageBox ပြမယ်
            if (string.IsNullOrWhiteSpace(username) && string.IsNullOrWhiteSpace(password))
            {
                errorProvider1.SetError(txtUsername, "Username is required.");
                errorProvider1.SetError(txtPassword, "Password is required.");
                MessageBox.Show("Please enter your Username and Password.",
                    "Required Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(username))
            {
                errorProvider1.SetError(txtUsername, "Username is required.");
                MessageBox.Show("Please enter your Username.",
                    "Username Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                errorProvider1.SetError(txtPassword, "Password is required.");
                MessageBox.Show("Please enter your Password.",
                    "Password Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            // ၃။ Database မှာ Login စစ်ခြင်း
            string message;
            User loggedInUser;
            bool isSuccess = authService.AuthenticateUser(username, password, out message, out loggedInUser);

            if (isSuccess && loggedInUser != null)
            {
                failedAttemptCount = 0;

                // Login အောင်မြင်ကြောင်း MessageBox
                MessageBox.Show("Login Successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var dashboard = new MainDashboardForm(loggedInUser);
                dashboard.FormClosed += (s, args) =>
                {
                    if (dashboard.LoggedOut)
                    {
                        txtUsername.Clear();
                        txtPassword.Clear();
                        lblMessage.Text = "";
                        this.Show();
                    }
                    else
                    {
                        Application.Exit();
                    }
                };
                this.Hide();
                dashboard.Show();
            }
            else
            {
                failedAttemptCount++;
                int remainingAttempts = 3 - failedAttemptCount;

                if (failedAttemptCount >= 3)
                {
                    lockoutEndTime = DateTime.Now.AddMinutes(15);
                    lockoutTimer.Start();
                    LockoutTimer_Tick(null, EventArgs.Empty);
                    ToggleControls(false);

                    MessageBox.Show(
                        "Account locked due to 3 failed attempts. Please try again after 15 minutes.",
                        "Account Locked", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show(
                        $"{message}\nYou have {remainingAttempts} attempt(s) left.",
                        "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ၁၅ မိနစ်အတွင်း ကျန်ရှိနေသော အချိန်ကို စက္ကန့်တိုင်း ရေတွက်ပေးမည့် Timer Tick
        private void LockoutTimer_Tick(object sender, EventArgs e)
        {
            if (DateTime.Now >= lockoutEndTime)
            {
                lockoutTimer.Stop();
                failedAttemptCount = 0;
                ToggleControls(true);
                lblMessage.ForeColor = Color.Green;
                lblMessage.Text = "Lockout period ended. You can try signing in again.";
            }
            else
            {
                TimeSpan remaining = lockoutEndTime - DateTime.Now;
                lblMessage.ForeColor = Color.Firebrick;
                lblMessage.Text = $"Account locked. Try again in {remaining.Minutes:D2}:{remaining.Seconds:D2}.";
            }
        }

        private void ToggleControls(bool enable)
        {
            txtUsername.Enabled = enable;
            txtPassword.Enabled = enable;
            btnLogin.Enabled = enable;
            btnTogglePassword.Enabled = enable;
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            passwordVisible = !passwordVisible;
            if (passwordVisible)
            {
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.PasswordChar = '\0'; // စာသားအမှန်ကို ပေါ်စေရန်
                btnTogglePassword.Text = "🙈";
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
                txtPassword.PasswordChar = '●'; // အစက်ကလေးများဖြင့် ပြန်ဖုံးရန်
                btnTogglePassword.Text = "👁";
            }
            txtPassword.Focus();
            txtPassword.SelectionStart = txtPassword.Text.Length;
        }

        // Login ကို မပိတ်ဘဲ ဖျောက်ထားပြီး Register ပိတ်တဲ့အခါ ဒီ Login ကိုပဲ ပြန်ပြမယ်
        private void btnRegister_Click(object sender, EventArgs e)
        {
            UserRegisterForm registerForm = new UserRegisterForm();

            registerForm.FormClosed += (s, args) =>
            {
                txtUsername.Clear();
                txtPassword.Clear();
                errorProvider1.Clear();
                lblMessage.Text = "";
                this.Show();
            };

            this.Hide();
            registerForm.Show();
        }

        private void lnkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Password recovery feature is under development.", "Forgot Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            lockoutTimer.Stop();
            lockoutTimer.Dispose();
            base.OnFormClosed(e);
        }
    }
}