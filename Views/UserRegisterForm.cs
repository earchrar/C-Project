using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

using FitnessTrackerAssignment.Models;
using FitnessTrackerAssignment.Services;

namespace FitnessTrackerAssignment
{
    public partial class UserRegisterForm : Form
    {
        private AuthService authService;
        private bool passwordVisible = false;
        private bool confirmPasswordVisible = false;

        // Validation ရလဒ်များ (ValidateInputs / Fail က သုံးမယ်)
        private readonly List<string> _errors = new List<string>();
        private Control _firstInvalid;

        public UserRegisterForm()
        {
            InitializeComponent();

            authService = new AuthService();

            // Event Handlers
            btnRegister.Click += btnRegister_Click;
            btnBackToLogin.Click += btnBackToLogin_Click;
            btnTogglePassword.Click += btnTogglePassword_Click;
            btnToggleConfirmPassword.Click += btnToggleConfirmPassword_Click;
            Load += UserRegisterForm_Load;
        }

        private void UserRegisterForm_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;
            txtPassword.PasswordChar = '●';
            txtConfirmPassword.PasswordChar = '●';

            btnTogglePassword.Text = "👁";
            btnToggleConfirmPassword.Text = "👁";
            lblMessage.Text = "";
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        }

        // ───────────── Register ─────────────
        private void btnRegister_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            lblMessage.Text = "";

            // 1. Input အားလုံးကို စစ်ပြီး error ရှိရင် MessageBox နဲ့ ပြမယ်
            if (!ValidateInputs())
            {
                lblMessage.ForeColor = Color.Firebrick;
                lblMessage.Text = "Please fix the highlighted fields.";

                MessageBox.Show(
                    "Please fix the following:\n\n• " + string.Join("\n• ", _errors),
                    "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                if (_firstInvalid != null) _firstInvalid.Focus();
                return;   // account မသိမ်းဘူး
            }

            // 2. User object တည်ဆောက်ခြင်း
            string gender = cmbGender.SelectedItem.ToString();
            User newUser = new User(
                txtUsername.Text.Trim(),
                txtEmail.Text.Trim(),
                txtPassword.Text,
                txtPhone.Text.Trim(),
                txtAddress.Text.Trim(),
                gender);

            // 3. Database သို့ မှတ်ပုံတင်ခြင်း (နှစ်ခါနှိပ်မိတာ ကာကွယ်ရန် ခလုတ်ပိတ်)
            btnRegister.Enabled = false;
            string message;
            bool isSuccess = authService.RegisterUser(newUser, out message);

            if (isSuccess)
            {
                MessageBox.Show("Register Successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();   // Login ရဲ့ FormClosed handler က မူလ Login ကို ပြန်ပြမယ်
            }
            else
            {
                btnRegister.Enabled = true;
                MessageBox.Show(message,
                    "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ───────────── Validation ─────────────
        // Field တိုင်းကို စစ်ပြီး မှားတာတွေကို _errors ထဲ စုမယ်။ အားလုံးမှန်ရင် true။
        // Username / Password စည်းကမ်းကို AuthService နဲ့ တူညီအောင် ဒီကနေပဲ ခေါ်စစ်တယ်။
        private bool ValidateInputs()
        {
            _errors.Clear();
            _firstInvalid = null;

            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();

            // Username: စာလုံးနဲ့ နံပါတ်သာ
            if (string.IsNullOrWhiteSpace(username))
                Fail(txtUsername, "Username is required.");
            else if (!authService.IsValidUsername(username))
                Fail(txtUsername, "Username can contain letters and numbers only.");

            // Email
            if (string.IsNullOrWhiteSpace(email))
            {
                Fail(txtEmail, "Email is required.");
            }
            else
            {
                try { var _ = new System.Net.Mail.MailAddress(email); }
                catch (FormatException) { Fail(txtEmail, "Invalid email format."); }
            }

            // Phone
            if (string.IsNullOrWhiteSpace(phone))
                Fail(txtPhone, "Phone is required.");
            else if (!phone.All(c => char.IsDigit(c) || c == '+' || c == ' ' || c == '-'))
                Fail(txtPhone, "Phone can contain digits, +, spaces and - only.");

            // Address
            if (string.IsNullOrWhiteSpace(address))
                Fail(txtAddress, "Address is required.");

            // Password: အတိအကျ ၁၂ လုံး၊ အကြီး ၁ + အသေး ၁
            if (string.IsNullOrWhiteSpace(password))
                Fail(txtPassword, "Password is required.");
            else if (!authService.IsValidPassword(password))
                Fail(txtPassword,
                    "Password must be exactly 12 characters with at least one uppercase and one lowercase letter.");

            // Confirm Password
            if (string.IsNullOrWhiteSpace(confirmPassword))
                Fail(txtConfirmPassword, "Confirm Password is required.");
            else if (password != confirmPassword)
                Fail(txtConfirmPassword, "Password and Confirm Password do not match.");

            // Gender
            if (cmbGender.SelectedItem == null)
                Fail(cmbGender, "Please select a gender.");

            return _errors.Count == 0;
        }

        // Error တစ်ခုကို field အပေါ် အိုင်ကွန်ပြပြီး စာရင်းထဲ ထည့်မယ်
        private void Fail(Control field, string message)
        {
            errorProvider1.SetError(field, message);
            _errors.Add(message);
            if (_firstInvalid == null) _firstInvalid = field;   // ပထမဆုံး မှားတဲ့ field ကို focus ပေးမယ်
        }

        // ───────────── Show / Hide password ─────────────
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

        private void btnToggleConfirmPassword_Click(object sender, EventArgs e)
        {
            confirmPasswordVisible = !confirmPasswordVisible;
            if (confirmPasswordVisible)
            {
                txtConfirmPassword.UseSystemPasswordChar = false;
                txtConfirmPassword.PasswordChar = '\0'; // စာသားအမှန်ကို ပေါ်စေရန်
                btnToggleConfirmPassword.Text = "🙈";
            }
            else
            {
                txtConfirmPassword.UseSystemPasswordChar = true;
                txtConfirmPassword.PasswordChar = '●'; // အစက်ကလေးများဖြင့် ပြန်ဖုံးရန်
                btnToggleConfirmPassword.Text = "👁";
            }
            txtConfirmPassword.Focus();
            txtConfirmPassword.SelectionStart = txtConfirmPassword.Text.Length;
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            this.Close();   // Register ကိုပဲ ပိတ်ပါ
        }
    }
}