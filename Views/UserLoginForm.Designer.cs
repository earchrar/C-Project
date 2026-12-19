using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    partial class UserLoginForm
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
            this.lblMessage = new System.Windows.Forms.Label();
            this.glassPanel1 = new FitnessTrackerAssignment.GlassPanel();
            this.picCharacter = new System.Windows.Forms.PictureBox();
            this.Username = new System.Windows.Forms.Label();
            this.fieldUsername = new FitnessTrackerAssignment.NeonFieldHost();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.Password = new System.Windows.Forms.Label();
            this.fieldPassword = new FitnessTrackerAssignment.NeonFieldHost();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnTogglePassword = new FitnessTrackerAssignment.EyeLabel();
            this.btnLogin = new FitnessTrackerAssignment.GlowButton();
            this.btnRegister = new FitnessTrackerAssignment.GlowButton();
            this.chkRememberMe = new System.Windows.Forms.CheckBox();
            this.lnkForgotPassword = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.glassPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCharacter)).BeginInit();
            this.fieldUsername.SuspendLayout();
            this.fieldPassword.SuspendLayout();
            this.SuspendLayout();
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            this.errorProvider1.SetIconAlignment(this.txtUsername, System.Windows.Forms.ErrorIconAlignment.MiddleRight);
            this.errorProvider1.SetIconPadding(this.txtUsername, 4);
            this.errorProvider1.SetIconAlignment(this.txtPassword, System.Windows.Forms.ErrorIconAlignment.MiddleRight);
            this.errorProvider1.SetIconPadding(this.txtPassword, 4);
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = false;
            this.lblMessage.BackColor = System.Drawing.Color.Transparent;
            this.lblMessage.Font = new System.Drawing.Font("Courier New", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.ForeColor = System.Drawing.Color.White;
            this.lblMessage.Location = new System.Drawing.Point(316, 566);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(500, 28);
            this.lblMessage.TabIndex = 2;
            this.lblMessage.Text = "";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // glassPanel1
            // 
            this.glassPanel1.BackColor = System.Drawing.Color.Transparent;
            this.glassPanel1.Controls.Add(this.picCharacter);
            this.glassPanel1.Controls.Add(this.Username);
            this.glassPanel1.Controls.Add(this.fieldUsername);
            this.glassPanel1.Controls.Add(this.Password);
            this.glassPanel1.Controls.Add(this.fieldPassword);
            this.glassPanel1.Controls.Add(this.btnLogin);
            this.glassPanel1.Controls.Add(this.btnRegister);
            this.glassPanel1.Controls.Add(this.chkRememberMe);
            this.glassPanel1.Controls.Add(this.lnkForgotPassword);
            this.glassPanel1.Location = new System.Drawing.Point(316, 45);
            this.glassPanel1.Name = "glassPanel1";
            this.glassPanel1.Size = new System.Drawing.Size(500, 513);
            this.glassPanel1.TabIndex = 1;
            // 
            // picCharacter
            // 
            this.picCharacter.BackColor = System.Drawing.Color.Transparent;
            this.picCharacter.Image = global::FitnessTrackerAssignment.Properties.Resources.character;
            this.picCharacter.Location = new System.Drawing.Point(180, 26);
            this.picCharacter.Name = "picCharacter";
            this.picCharacter.Size = new System.Drawing.Size(137, 89);
            this.picCharacter.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCharacter.TabIndex = 0;
            this.picCharacter.TabStop = false;
            // 
            // Username
            // 
            this.Username.AutoSize = true;
            this.Username.BackColor = System.Drawing.Color.Transparent;
            this.Username.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.Username.ForeColor = System.Drawing.Color.FromArgb(203, 213, 235);
            this.Username.Location = new System.Drawing.Point(44, 120);
            this.Username.Name = "Username";
            this.Username.Size = new System.Drawing.Size(98, 22);
            this.Username.TabIndex = 17;
            this.Username.Text = "Username";
            // 
            // fieldUsername
            // 
            this.fieldUsername.BackColor = System.Drawing.Color.Transparent;
            this.fieldUsername.Controls.Add(this.txtUsername);
            this.fieldUsername.Location = new System.Drawing.Point(36, 142);
            this.fieldUsername.Name = "fieldUsername";
            this.fieldUsername.Size = new System.Drawing.Size(428, 48);
            this.fieldUsername.TabIndex = 5;
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(22, 27, 46);
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUsername.Font = new System.Drawing.Font("Courier New", 11F);
            this.txtUsername.ForeColor = System.Drawing.Color.White;
            this.txtUsername.Location = new System.Drawing.Point(14, 14);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(370, 18);
            this.txtUsername.TabIndex = 0;
            // 
            // Password
            // 
            this.Password.AutoSize = true;
            this.Password.BackColor = System.Drawing.Color.Transparent;
            this.Password.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.Password.ForeColor = System.Drawing.Color.FromArgb(203, 213, 235);
            this.Password.Location = new System.Drawing.Point(44, 205);
            this.Password.Name = "Password";
            this.Password.Size = new System.Drawing.Size(98, 22);
            this.Password.TabIndex = 18;
            this.Password.Text = "Password";
            // 
            // fieldPassword
            // 
            this.fieldPassword.BackColor = System.Drawing.Color.Transparent;
            this.fieldPassword.Controls.Add(this.btnTogglePassword);
            this.fieldPassword.Controls.Add(this.txtPassword);
            this.fieldPassword.Location = new System.Drawing.Point(36, 227);
            this.fieldPassword.Name = "fieldPassword";
            this.fieldPassword.RightInset = 56;
            this.fieldPassword.Size = new System.Drawing.Size(428, 48);
            this.fieldPassword.TabIndex = 6;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(22, 27, 46);
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Courier New", 11F);
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.Location = new System.Drawing.Point(14, 14);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Size = new System.Drawing.Size(344, 18);
            this.txtPassword.TabIndex = 0;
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
            this.btnTogglePassword.Click += new System.EventHandler(this.btnTogglePassword_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.Transparent;
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Courier New", 13.2F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(40, 306);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(420, 48);
            this.btnLogin.TabIndex = 15;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.Transparent;
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Courier New", 13.2F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(40, 375);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(420, 48);
            this.btnRegister.TabIndex = 3;
            this.btnRegister.Text = "Register";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // chkRememberMe
            // 
            this.chkRememberMe.AutoSize = true;
            this.chkRememberMe.BackColor = System.Drawing.Color.Transparent;
            this.chkRememberMe.Font = new System.Drawing.Font("Courier New", 9.5F);
            this.chkRememberMe.ForeColor = System.Drawing.Color.FromArgb(203, 213, 235);
            this.chkRememberMe.Location = new System.Drawing.Point(44, 453);
            this.chkRememberMe.Name = "chkRememberMe";
            this.chkRememberMe.Size = new System.Drawing.Size(140, 22);
            this.chkRememberMe.TabIndex = 8;
            this.chkRememberMe.Text = "Remember me";
            this.chkRememberMe.UseVisualStyleBackColor = false;
            // 
            // lnkForgotPassword
            // 
            this.lnkForgotPassword.ActiveLinkColor = System.Drawing.Color.FromArgb(255, 64, 160);
            this.lnkForgotPassword.AutoSize = true;
            this.lnkForgotPassword.BackColor = System.Drawing.Color.Transparent;
            this.lnkForgotPassword.Font = new System.Drawing.Font("Courier New", 9.5F);
            this.lnkForgotPassword.LinkColor = System.Drawing.Color.FromArgb(0, 229, 255);
            this.lnkForgotPassword.Location = new System.Drawing.Point(292, 455);
            this.lnkForgotPassword.Name = "lnkForgotPassword";
            this.lnkForgotPassword.Size = new System.Drawing.Size(168, 18);
            this.lnkForgotPassword.TabIndex = 11;
            this.lnkForgotPassword.TabStop = true;
            this.lnkForgotPassword.Text = "Forgot Password?";
            this.lnkForgotPassword.VisitedLinkColor = System.Drawing.Color.FromArgb(0, 229, 255);
            this.lnkForgotPassword.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkForgotPassword_LinkClicked);
            // 
            // UserLoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::FitnessTrackerAssignment.Properties.Resources.background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1132, 703);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.glassPanel1);
            this.DoubleBuffered = true;
            this.Name = "UserLoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fitness Tracker - Login";
            this.Load += new System.EventHandler(this.UserLoginForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.glassPanel1.ResumeLayout(false);
            this.glassPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCharacter)).EndInit();
            this.fieldUsername.ResumeLayout(false);
            this.fieldUsername.PerformLayout();
            this.fieldPassword.ResumeLayout(false);
            this.fieldPassword.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        // ---- Removes flicker caused by transparent controls repainting ----
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
                return cp;
            }
        }

        private System.Windows.Forms.PictureBox picCharacter;
        private GlassPanel glassPanel1;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkRememberMe;
        private System.Windows.Forms.LinkLabel lnkForgotPassword;
        private GlowButton btnLogin;
        private GlowButton btnRegister;
        private System.Windows.Forms.Label Password;
        private System.Windows.Forms.Label Username;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label lblMessage;
        private EyeLabel btnTogglePassword;
        private NeonFieldHost fieldUsername;
        private NeonFieldHost fieldPassword;
    }

    /// <summary>
    /// Eye icon drawn with GDI+ (no emoji / font dependency).
    /// Text "👁" = eye open (password hidden). Any other non-empty text = eye with slash (password visible).
    /// </summary>
    internal class EyeLabel : Label
    {
        private static readonly Color IconColor = Color.FromArgb(0, 229, 255);

        public EyeLabel()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.ResizeRedraw, true);
            AutoSize = false;
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Size = new Size(28, 24);
        }

        private bool Revealed
        {
            get { return !string.IsNullOrEmpty(Text) && Text != "👁"; }
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color col = Enabled ? IconColor : Color.FromArgb(110, 120, 140);
            float w = Width, h = Height;
            float cx = w / 2f, cy = h / 2f;
            float half = w * 0.38f;
            float lift = h * 0.34f;

            PointF left = new PointF(cx - half, cy);
            PointF right = new PointF(cx + half, cy);

            using (Pen pen = new Pen(col, 1.8f))
            using (SolidBrush brush = new SolidBrush(col))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                // upper eyelid
                g.DrawBezier(pen, left,
                    new PointF(cx - half * 0.45f, cy - lift * 1.35f),
                    new PointF(cx + half * 0.45f, cy - lift * 1.35f),
                    right);
                // lower eyelid
                g.DrawBezier(pen, left,
                    new PointF(cx - half * 0.45f, cy + lift * 1.35f),
                    new PointF(cx + half * 0.45f, cy + lift * 1.35f),
                    right);

                // pupil
                float r = h * 0.16f;
                g.FillEllipse(brush, cx - r, cy - r, r * 2, r * 2);

                // slash when password is visible
                if (!Revealed)
                {
                    using (Pen slash = new Pen(col, 2f))
                    {
                        slash.StartCap = LineCap.Round;
                        slash.EndCap = LineCap.Round;
                        g.DrawLine(slash, cx - half * 0.8f, cy + h * 0.36f, cx + half * 0.8f, cy - h * 0.36f);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Input host that blends with the form background. When the child TextBox / ComboBox
    /// has focus it draws a static 3-color glowing border: Cyan -> Violet -> Pink.
    /// No hover effect, no timer / animation.
    /// </summary>
    internal class NeonFieldHost : Panel
    {
        private const int GlowPad = 4;
        private const int Radius = 10;
        private const int InnerLeft = 14;
        private const float Lighten = 0.08f;

        private bool _focused;
        private int _leftInset;
        private int _rightInset = 24;
        private Color _fieldColor = Color.FromArgb(22, 27, 46);

        private static readonly Color ColorA = Color.FromArgb(0, 229, 255);   // Cyan
        private static readonly Color ColorB = Color.FromArgb(155, 92, 255);  // Violet
        private static readonly Color ColorC = Color.FromArgb(255, 64, 160);  // Pink

        [DefaultValue(0)]
        public int LeftInset
        {
            get { return _leftInset; }
            set { _leftInset = value; CenterChildren(); Invalidate(); }
        }

        /// <summary>Space reserved on the right (eye icon + error icon).</summary>
        [DefaultValue(24)]
        public int RightInset
        {
            get { return _rightInset; }
            set { _rightInset = value; CenterChildren(); Invalidate(); }
        }

        public NeonFieldHost()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);

            if (IsInput(e.Control))
            {
                e.Control.Enter += Child_Enter;
                e.Control.Leave += Child_Leave;
                e.Control.SizeChanged += Child_SizeChanged;
            }

            CenterChildren();
            BringToggleToFront();
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            e.Control.Enter -= Child_Enter;
            e.Control.Leave -= Child_Leave;
            e.Control.SizeChanged -= Child_SizeChanged;
            base.OnControlRemoved(e);
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            CenterChildren();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            CenterChildren();
            BringToggleToFront();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible && !DesignMode) ApplyBackgroundColor();
            CenterChildren();
            BringToggleToFront();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            foreach (Control c in Controls)
            {
                if (IsInput(c)) { c.Focus(); break; }
            }
        }

        private static bool IsInput(Control c)
        {
            return c is TextBoxBase || c is ComboBox;
        }

        private static bool IsToggle(Control c)
        {
            return c is EyeLabel;
        }

        private void BringToggleToFront()
        {
            foreach (Control c in Controls)
            {
                if (IsToggle(c)) c.BringToFront();
            }
        }

        private void Child_Enter(object sender, EventArgs e) { _focused = true; Invalidate(); }
        private void Child_Leave(object sender, EventArgs e) { _focused = false; Invalidate(); }
        private void Child_SizeChanged(object sender, EventArgs e) { CenterChildren(); Invalidate(); }

        private void CenterChildren()
        {
            foreach (Control c in Controls)
            {
                if (IsInput(c))
                {
                    int left = InnerLeft + _leftInset;
                    int right = 14 + _rightInset;
                    int top = (Height - c.Height) / 2;
                    c.Location = new Point(left, top);
                    c.Width = Math.Max(20, Width - left - right);
                }
                else if (IsToggle(c))
                {
                    int top = (Height - c.Height) / 2;
                    c.Location = new Point(Width - c.Width - 14, top);
                }
            }
        }

        // Samples the form's background image behind this field so the TextBox/ComboBox
        // (which can't be transparent in WinForms) look like part of the background.
        private void ApplyBackgroundColor()
        {
            try
            {
                Form form = FindForm();
                Bitmap bmp = form == null ? null : form.BackgroundImage as Bitmap;
                if (bmp == null || form.ClientSize.Width < 1 || form.ClientSize.Height < 1) return;

                Point origin = form.PointToClient(PointToScreen(Point.Empty));
                int r = 0, g = 0, b = 0, n = 0;
                for (int ix = 0; ix < 5; ix++)
                {
                    for (int iy = 0; iy < 3; iy++)
                    {
                        int px = origin.X + (Width * (ix + 1)) / 6;
                        int py = origin.Y + (Height * (iy + 1)) / 4;
                        int bx = Math.Min(bmp.Width - 1, Math.Max(0, px * bmp.Width / form.ClientSize.Width));
                        int by = Math.Min(bmp.Height - 1, Math.Max(0, py * bmp.Height / form.ClientSize.Height));
                        Color c = bmp.GetPixel(bx, by);
                        r += c.R; g += c.G; b += c.B; n++;
                    }
                }
                r /= n; g /= n; b /= n;
                _fieldColor = Color.FromArgb(
                    (int)(r + (255 - r) * Lighten),
                    (int)(g + (255 - g) * Lighten),
                    (int)(b + (255 - b) * Lighten));

                foreach (Control c in Controls)
                {
                    if (IsInput(c)) c.BackColor = _fieldColor;
                }
                Invalidate();
            }
            catch
            {
                // keep fallback color
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(GlowPad, GlowPad, Width - (GlowPad * 2) - 1, Height - (GlowPad * 2) - 1);
            using (GraphicsPath path = GetRoundedRectangle(rect, Radius))
            {
                using (SolidBrush brush = new SolidBrush(_fieldColor))
                {
                    e.Graphics.FillPath(brush, path);
                }

                if (_focused)
                {
                    using (LinearGradientBrush lgb = new LinearGradientBrush(rect, ColorA, ColorC, 45f))
                    {
                        ColorBlend blend = new ColorBlend(3)
                        {
                            Colors = new Color[] { ColorA, ColorB, ColorC },
                            Positions = new float[] { 0.0f, 0.5f, 1.0f }
                        };
                        lgb.InterpolationColors = blend;

                        using (Pen pen = new Pen(lgb, 2))
                        {
                            e.Graphics.DrawPath(pen, path);
                        }
                    }
                }
                else
                {
                    using (Pen pen = new Pen(Color.FromArgb(40, 50, 80), 1))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            }
        }

        private GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(rect.Location, size);

            path.AddArc(arc, 180, 90);          // top left
            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);          // top right
            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);            // bottom right
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);           // bottom left

            path.CloseFigure();
            return path;
        }
    }
}