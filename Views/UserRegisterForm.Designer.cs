using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    partial class UserRegisterForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.glassPanel1 = new FitnessTrackerAssignment.GlassPanel();
            this.btnBackToLogin = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.Username = new System.Windows.Forms.Label();
            this.fieldUsername = new FitnessTrackerAssignment.NeonFieldHost();
            this.label2 = new System.Windows.Forms.Label();
            this.fieldEmail = new FitnessTrackerAssignment.NeonFieldHost();
            this.label4 = new System.Windows.Forms.Label();
            this.fieldPhone = new FitnessTrackerAssignment.NeonFieldHost();
            this.label3 = new System.Windows.Forms.Label();
            this.fieldAddress = new FitnessTrackerAssignment.NeonFieldHost();
            this.label6 = new System.Windows.Forms.Label();
            this.fieldPassword = new FitnessTrackerAssignment.NeonFieldHost();
            this.btnTogglePassword = new FitnessTrackerAssignment.EyeLabel();
            this.label5 = new System.Windows.Forms.Label();
            this.fieldConfirmPassword = new FitnessTrackerAssignment.NeonFieldHost();
            this.btnToggleConfirmPassword = new FitnessTrackerAssignment.EyeLabel();
            this.lblGender = new System.Windows.Forms.Label();
            this.fieldGender = new FitnessTrackerAssignment.NeonFieldHost();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.btnRegister = new FitnessTrackerAssignment.GlowButton();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.glassPanel1.SuspendLayout();
            this.fieldUsername.SuspendLayout();
            this.fieldEmail.SuspendLayout();
            this.fieldPhone.SuspendLayout();
            this.fieldAddress.SuspendLayout();
            this.fieldPassword.SuspendLayout();
            this.fieldConfirmPassword.SuspendLayout();
            this.fieldGender.SuspendLayout();
            this.SuspendLayout();
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            this.errorProvider1.SetIconAlignment(this.txtUsername, System.Windows.Forms.ErrorIconAlignment.MiddleRight);
            this.errorProvider1.SetIconPadding(this.txtUsername, 4);
            this.errorProvider1.SetIconAlignment(this.txtEmail, System.Windows.Forms.ErrorIconAlignment.MiddleRight);
            this.errorProvider1.SetIconPadding(this.txtEmail, 4);
            this.errorProvider1.SetIconAlignment(this.txtPhone, System.Windows.Forms.ErrorIconAlignment.MiddleRight);
            this.errorProvider1.SetIconPadding(this.txtPhone, 4);
            this.errorProvider1.SetIconAlignment(this.txtAddress, System.Windows.Forms.ErrorIconAlignment.MiddleRight);
            this.errorProvider1.SetIconPadding(this.txtAddress, 4);
            this.errorProvider1.SetIconAlignment(this.txtPassword, System.Windows.Forms.ErrorIconAlignment.MiddleRight);
            this.errorProvider1.SetIconPadding(this.txtPassword, 4);
            this.errorProvider1.SetIconAlignment(this.txtConfirmPassword, System.Windows.Forms.ErrorIconAlignment.MiddleRight);
            this.errorProvider1.SetIconPadding(this.txtConfirmPassword, 4);
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(22, 27, 46);
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUsername.Font = new System.Drawing.Font("Courier New", 11F);
            this.txtUsername.ForeColor = System.Drawing.Color.White;
            this.txtUsername.Location = new System.Drawing.Point(14, 13);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(376, 21);
            this.txtUsername.TabIndex = 0;
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(22, 27, 46);
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Font = new System.Drawing.Font("Courier New", 11F);
            this.txtEmail.ForeColor = System.Drawing.Color.White;
            this.txtEmail.Location = new System.Drawing.Point(14, 13);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(376, 21);
            this.txtEmail.TabIndex = 0;
            // 
            // txtPhone
            // 
            this.txtPhone.BackColor = System.Drawing.Color.FromArgb(22, 27, 46);
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPhone.Font = new System.Drawing.Font("Courier New", 11F);
            this.txtPhone.ForeColor = System.Drawing.Color.White;
            this.txtPhone.Location = new System.Drawing.Point(14, 13);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(376, 21);
            this.txtPhone.TabIndex = 0;
            // 
            // txtAddress
            // 
            this.txtAddress.BackColor = System.Drawing.Color.FromArgb(22, 27, 46);
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAddress.Font = new System.Drawing.Font("Courier New", 11F);
            this.txtAddress.ForeColor = System.Drawing.Color.White;
            this.txtAddress.Location = new System.Drawing.Point(14, 13);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(376, 21);
            this.txtAddress.TabIndex = 0;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(22, 27, 46);
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Courier New", 11F);
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.Location = new System.Drawing.Point(14, 13);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Size = new System.Drawing.Size(344, 21);
            this.txtPassword.TabIndex = 0;
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BackColor = System.Drawing.Color.FromArgb(22, 27, 46);
            this.txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Courier New", 11F);
            this.txtConfirmPassword.ForeColor = System.Drawing.Color.White;
            this.txtConfirmPassword.Location = new System.Drawing.Point(14, 13);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PasswordChar = '●';
            this.txtConfirmPassword.Size = new System.Drawing.Size(344, 21);
            this.txtConfirmPassword.TabIndex = 0;
            // 
            // lblMessage
            // 
            this.lblMessage.BackColor = System.Drawing.Color.Transparent;
            this.lblMessage.Font = new System.Drawing.Font("Courier New", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.ForeColor = System.Drawing.Color.White;
            this.lblMessage.Location = new System.Drawing.Point(81, 620);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(970, 28);
            this.lblMessage.TabIndex = 3;
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // glassPanel1
            // 
            this.glassPanel1.BackColor = System.Drawing.Color.Transparent;
            this.glassPanel1.Controls.Add(this.btnBackToLogin);
            this.glassPanel1.Controls.Add(this.lblTitle);
            this.glassPanel1.Controls.Add(this.lblSubtitle);
            this.glassPanel1.Controls.Add(this.Username);
            this.glassPanel1.Controls.Add(this.fieldUsername);
            this.glassPanel1.Controls.Add(this.label2);
            this.glassPanel1.Controls.Add(this.fieldEmail);
            this.glassPanel1.Controls.Add(this.label4);
            this.glassPanel1.Controls.Add(this.fieldPhone);
            this.glassPanel1.Controls.Add(this.label3);
            this.glassPanel1.Controls.Add(this.fieldAddress);
            this.glassPanel1.Controls.Add(this.label6);
            this.glassPanel1.Controls.Add(this.fieldPassword);
            this.glassPanel1.Controls.Add(this.label5);
            this.glassPanel1.Controls.Add(this.fieldConfirmPassword);
            this.glassPanel1.Controls.Add(this.lblGender);
            this.glassPanel1.Controls.Add(this.fieldGender);
            this.glassPanel1.Controls.Add(this.btnRegister);
            this.glassPanel1.Location = new System.Drawing.Point(81, 50);
            this.glassPanel1.Name = "glassPanel1";
            this.glassPanel1.Size = new System.Drawing.Size(970, 556);
            this.glassPanel1.TabIndex = 0;
            // 
            // btnBackToLogin
            // 
            this.btnBackToLogin.BackColor = System.Drawing.Color.Transparent;
            this.btnBackToLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackToLogin.Font = new System.Drawing.Font("Courier New", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackToLogin.ForeColor = System.Drawing.Color.FromArgb(203, 213, 235);
            this.btnBackToLogin.Location = new System.Drawing.Point(0, 508);
            this.btnBackToLogin.Name = "btnBackToLogin";
            this.btnBackToLogin.Size = new System.Drawing.Size(970, 28);
            this.btnBackToLogin.TabIndex = 30;
            this.btnBackToLogin.Text = "Already have an account? Login";
            this.btnBackToLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnBackToLogin.Click += new System.EventHandler(this.btnBackToLogin_Click);
            this.btnBackToLogin.MouseEnter += new System.EventHandler(this.BackLink_MouseEnter);
            this.btnBackToLogin.MouseLeave += new System.EventHandler(this.BackLink_MouseLeave);
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Courier New", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(40, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(890, 42);
            this.lblTitle.TabIndex = 20;
            this.lblTitle.Text = "Create An Account";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Courier New", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(160, 174, 200);
            this.lblSubtitle.Location = new System.Drawing.Point(40, 64);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(890, 22);
            this.lblSubtitle.TabIndex = 33;
            this.lblSubtitle.Text = "Fill in your details to start your fitness journey";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Username
            // 
            this.Username.AutoSize = true;
            this.Username.BackColor = System.Drawing.Color.Transparent;
            this.Username.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.Username.ForeColor = System.Drawing.Color.FromArgb(203, 213, 235);
            this.Username.Location = new System.Drawing.Point(50, 104);
            this.Username.Name = "Username";
            this.Username.Size = new System.Drawing.Size(98, 22);
            this.Username.TabIndex = 19;
            this.Username.Text = "Username";
            // 
            // fieldUsername
            // 
            this.fieldUsername.BackColor = System.Drawing.Color.Transparent;
            this.fieldUsername.Controls.Add(this.txtUsername);
            this.fieldUsername.Location = new System.Drawing.Point(46, 126);
            this.fieldUsername.Name = "fieldUsername";
            this.fieldUsername.Size = new System.Drawing.Size(428, 48);
            this.fieldUsername.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(203, 213, 235);
            this.label2.Location = new System.Drawing.Point(500, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 22);
            this.label2.TabIndex = 22;
            this.label2.Text = "Email";
            // 
            // fieldEmail
            // 
            this.fieldEmail.BackColor = System.Drawing.Color.Transparent;
            this.fieldEmail.Controls.Add(this.txtEmail);
            this.fieldEmail.Location = new System.Drawing.Point(496, 126);
            this.fieldEmail.Name = "fieldEmail";
            this.fieldEmail.Size = new System.Drawing.Size(428, 48);
            this.fieldEmail.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(203, 213, 235);
            this.label4.Location = new System.Drawing.Point(50, 186);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(142, 22);
            this.label4.TabIndex = 24;
            this.label4.Text = "Phone Number";
            // 
            // fieldPhone
            // 
            this.fieldPhone.BackColor = System.Drawing.Color.Transparent;
            this.fieldPhone.Controls.Add(this.txtPhone);
            this.fieldPhone.Location = new System.Drawing.Point(46, 208);
            this.fieldPhone.Name = "fieldPhone";
            this.fieldPhone.Size = new System.Drawing.Size(428, 48);
            this.fieldPhone.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(203, 213, 235);
            this.label3.Location = new System.Drawing.Point(500, 186);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 22);
            this.label3.TabIndex = 26;
            this.label3.Text = "Address";
            // 
            // fieldAddress
            // 
            this.fieldAddress.BackColor = System.Drawing.Color.Transparent;
            this.fieldAddress.Controls.Add(this.txtAddress);
            this.fieldAddress.Location = new System.Drawing.Point(496, 208);
            this.fieldAddress.Name = "fieldAddress";
            this.fieldAddress.Size = new System.Drawing.Size(428, 48);
            this.fieldAddress.TabIndex = 4;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(203, 213, 235);
            this.label6.Location = new System.Drawing.Point(50, 268);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(98, 22);
            this.label6.TabIndex = 24;
            this.label6.Text = "Password";
            // 
            // fieldPassword
            // 
            this.fieldPassword.BackColor = System.Drawing.Color.Transparent;
            this.fieldPassword.Controls.Add(this.btnTogglePassword);
            this.fieldPassword.Controls.Add(this.txtPassword);
            this.fieldPassword.Location = new System.Drawing.Point(46, 290);
            this.fieldPassword.Name = "fieldPassword";
            this.fieldPassword.RightInset = 56;
            this.fieldPassword.Size = new System.Drawing.Size(428, 48);
            this.fieldPassword.TabIndex = 5;
            // 
            // btnTogglePassword
            // 
            this.btnTogglePassword.AutoSize = false;
            this.btnTogglePassword.BackColor = System.Drawing.Color.Transparent;
            this.btnTogglePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTogglePassword.Location = new System.Drawing.Point(386, 12);
            this.btnTogglePassword.Name = "btnTogglePassword";
            this.btnTogglePassword.Size = new System.Drawing.Size(28, 24);
            this.btnTogglePassword.TabIndex = 1;
            this.btnTogglePassword.Text = "👁";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(203, 213, 235);
            this.label5.Location = new System.Drawing.Point(500, 268);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(186, 22);
            this.label5.TabIndex = 26;
            this.label5.Text = "Confirm Password";
            // 
            // fieldConfirmPassword
            // 
            this.fieldConfirmPassword.BackColor = System.Drawing.Color.Transparent;
            this.fieldConfirmPassword.Controls.Add(this.btnToggleConfirmPassword);
            this.fieldConfirmPassword.Controls.Add(this.txtConfirmPassword);
            this.fieldConfirmPassword.Location = new System.Drawing.Point(496, 290);
            this.fieldConfirmPassword.Name = "fieldConfirmPassword";
            this.fieldConfirmPassword.RightInset = 56;
            this.fieldConfirmPassword.Size = new System.Drawing.Size(428, 48);
            this.fieldConfirmPassword.TabIndex = 6;
            // 
            // btnToggleConfirmPassword
            // 
            this.btnToggleConfirmPassword.AutoSize = false;
            this.btnToggleConfirmPassword.BackColor = System.Drawing.Color.Transparent;
            this.btnToggleConfirmPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleConfirmPassword.Location = new System.Drawing.Point(386, 12);
            this.btnToggleConfirmPassword.Name = "btnToggleConfirmPassword";
            this.btnToggleConfirmPassword.Size = new System.Drawing.Size(28, 24);
            this.btnToggleConfirmPassword.TabIndex = 1;
            this.btnToggleConfirmPassword.Text = "👁";
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.BackColor = System.Drawing.Color.Transparent;
            this.lblGender.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.lblGender.ForeColor = System.Drawing.Color.FromArgb(203, 213, 235);
            this.lblGender.Location = new System.Drawing.Point(50, 350);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(76, 22);
            this.lblGender.TabIndex = 29;
            this.lblGender.Text = "Gender";
            // 
            // fieldGender
            // 
            this.fieldGender.BackColor = System.Drawing.Color.Transparent;
            this.fieldGender.Controls.Add(this.cmbGender);
            this.fieldGender.Location = new System.Drawing.Point(46, 372);
            this.fieldGender.Name = "fieldGender";
            this.fieldGender.Size = new System.Drawing.Size(878, 48);
            this.fieldGender.TabIndex = 7;
            // 
            // cmbGender
            // 
            this.cmbGender.BackColor = System.Drawing.Color.FromArgb(22, 27, 46);
            this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbGender.Font = new System.Drawing.Font("Courier New", 11F);
            this.cmbGender.ForeColor = System.Drawing.Color.White;
            this.cmbGender.FormattingEnabled = true;
            this.cmbGender.Items.AddRange(new object[] {
            "Male",
            "Female",
            "Other"});
            this.cmbGender.Location = new System.Drawing.Point(14, 9);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(826, 29);
            this.cmbGender.TabIndex = 0;
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.Transparent;
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Courier New", 13.2F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(50, 446);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(870, 46);
            this.btnRegister.TabIndex = 8;
            this.btnRegister.Text = "REGISTER";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // UserRegisterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::FitnessTrackerAssignment.Properties.Resources.background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1132, 703);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.glassPanel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Courier New", 10F);
            this.Name = "UserRegisterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fitness Tracker - Register";
            this.Load += new System.EventHandler(this.UserRegisterForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.glassPanel1.ResumeLayout(false);
            this.glassPanel1.PerformLayout();
            this.fieldUsername.ResumeLayout(false);
            this.fieldUsername.PerformLayout();
            this.fieldEmail.ResumeLayout(false);
            this.fieldEmail.PerformLayout();
            this.fieldPhone.ResumeLayout(false);
            this.fieldPhone.PerformLayout();
            this.fieldAddress.ResumeLayout(false);
            this.fieldAddress.PerformLayout();
            this.fieldPassword.ResumeLayout(false);
            this.fieldPassword.PerformLayout();
            this.fieldConfirmPassword.ResumeLayout(false);
            this.fieldConfirmPassword.PerformLayout();
            this.fieldGender.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        // ---- Removes flicker/jitter caused by transparent controls repainting ----
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
                return cp;
            }
        }

        // ---- Hover effect for the "Login" link (kept outside the generated region) ----
        private void BackLink_MouseEnter(object sender, EventArgs e)
        {
            this.btnBackToLogin.ForeColor = System.Drawing.Color.FromArgb(0, 229, 255);
        }

        private void BackLink_MouseLeave(object sender, EventArgs e)
        {
            this.btnBackToLogin.ForeColor = System.Drawing.Color.FromArgb(203, 213, 235);
        }

        private GlassPanel glassPanel1;
        private System.Windows.Forms.Label Username;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.ComboBox cmbGender;
        private GlowButton btnRegister;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label btnBackToLogin;
        private EyeLabel btnToggleConfirmPassword;
        private EyeLabel btnTogglePassword;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label lblMessage;
        private NeonFieldHost fieldUsername;
        private NeonFieldHost fieldEmail;
        private NeonFieldHost fieldPhone;
        private NeonFieldHost fieldAddress;
        private NeonFieldHost fieldPassword;
        private NeonFieldHost fieldConfirmPassword;
        private NeonFieldHost fieldGender;
    }
}