using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    partial class UserProfileForm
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

        // MainDashboardForm နဲ့ အတူတူ grid ကို သုံးထားတယ်
        //   Form        1240 x 760   (outer margin 36, gap between panels 28)
        //   Sidebar     x36  y36  280 x 688
        //   Main panel  x344 y36  860 x 688   (inner padding 40, content width 780)
        private void InitializeComponent()
        {
            this.pnlSidebar = new FitnessTrackerAssignment.GlassPanel();
            this.avatar = new FitnessTrackerAssignment.AvatarPanel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.sidebarDivider = new System.Windows.Forms.Panel();
            this.navDashboard = new FitnessTrackerAssignment.SidebarButton();
            this.navActivities = new FitnessTrackerAssignment.SidebarButton();
            this.navProfile = new FitnessTrackerAssignment.SidebarButton();
            this.navLogout = new FitnessTrackerAssignment.SidebarButton();
            this.pnlMain = new FitnessTrackerAssignment.GlassPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.mainDivider = new System.Windows.Forms.Panel();
            this.infoPanel = new FitnessTrackerAssignment.ProfileInfoPanel();
            this.pnlSidebar.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.Transparent;
            this.pnlSidebar.Controls.Add(this.avatar);
            this.pnlSidebar.Controls.Add(this.lblWelcome);
            this.pnlSidebar.Controls.Add(this.lblUsername);
            this.pnlSidebar.Controls.Add(this.sidebarDivider);
            this.pnlSidebar.Controls.Add(this.navDashboard);
            this.pnlSidebar.Controls.Add(this.navActivities);
            this.pnlSidebar.Controls.Add(this.navProfile);
            this.pnlSidebar.Controls.Add(this.navLogout);
            this.pnlSidebar.Location = new System.Drawing.Point(36, 36);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(280, 688);
            this.pnlSidebar.TabIndex = 0;
            // 
            // avatar
            // 
            this.avatar.BackColor = System.Drawing.Color.Transparent;
            this.avatar.Location = new System.Drawing.Point(80, 44);
            this.avatar.Name = "avatar";
            this.avatar.Size = new System.Drawing.Size(120, 120);
            this.avatar.TabIndex = 0;
            this.avatar.TabStop = false;
            // 
            // lblWelcome
            // 
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Font = new System.Drawing.Font("Courier New", 11F);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(174)))), ((int)(((byte)(200)))));
            this.lblWelcome.Location = new System.Drawing.Point(0, 184);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(280, 24);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Welcome,";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoEllipsis = true;
            this.lblUsername.BackColor = System.Drawing.Color.Transparent;
            this.lblUsername.Font = new System.Drawing.Font("Courier New", 15F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.lblUsername.Location = new System.Drawing.Point(16, 212);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(248, 34);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "username";
            this.lblUsername.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // sidebarDivider
            // 
            this.sidebarDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(115)))));
            this.sidebarDivider.Location = new System.Drawing.Point(32, 270);
            this.sidebarDivider.Name = "sidebarDivider";
            this.sidebarDivider.Size = new System.Drawing.Size(216, 1);
            this.sidebarDivider.TabIndex = 3;
            // 
            // navDashboard
            // 
            this.navDashboard.Active = false;
            this.navDashboard.BackColor = System.Drawing.Color.Transparent;
            this.navDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navDashboard.Danger = false;
            this.navDashboard.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.navDashboard.IconKind = FitnessTrackerAssignment.SidebarIcon.Dashboard;
            this.navDashboard.Location = new System.Drawing.Point(20, 298);
            this.navDashboard.Name = "navDashboard";
            this.navDashboard.Size = new System.Drawing.Size(240, 52);
            this.navDashboard.TabIndex = 4;
            this.navDashboard.Text = "Dashboard";
            this.navDashboard.Click += new System.EventHandler(this.navDashboard_Click);
            // 
            // navActivities
            // 
            this.navActivities.Active = false;
            this.navActivities.BackColor = System.Drawing.Color.Transparent;
            this.navActivities.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navActivities.Danger = false;
            this.navActivities.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.navActivities.IconKind = FitnessTrackerAssignment.SidebarIcon.Activity;
            this.navActivities.Location = new System.Drawing.Point(20, 366);
            this.navActivities.Name = "navActivities";
            this.navActivities.Size = new System.Drawing.Size(240, 52);
            this.navActivities.TabIndex = 5;
            this.navActivities.Text = "Goal Settings";
            this.navActivities.Click += new System.EventHandler(this.navActivities_Click);
            // 
            // navProfile
            // 
            this.navProfile.Active = true;
            this.navProfile.BackColor = System.Drawing.Color.Transparent;
            this.navProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navProfile.Danger = false;
            this.navProfile.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.navProfile.IconKind = FitnessTrackerAssignment.SidebarIcon.Profile;
            this.navProfile.Location = new System.Drawing.Point(20, 434);
            this.navProfile.Name = "navProfile";
            this.navProfile.Size = new System.Drawing.Size(240, 52);
            this.navProfile.TabIndex = 6;
            this.navProfile.Text = "Profile";
            // 
            // navLogout
            // 
            this.navLogout.Active = false;
            this.navLogout.BackColor = System.Drawing.Color.Transparent;
            this.navLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navLogout.Danger = true;
            this.navLogout.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.navLogout.IconKind = FitnessTrackerAssignment.SidebarIcon.Logout;
            this.navLogout.Location = new System.Drawing.Point(20, 600);
            this.navLogout.Name = "navLogout";
            this.navLogout.Size = new System.Drawing.Size(240, 52);
            this.navLogout.TabIndex = 7;
            this.navLogout.Text = "Logout";
            this.navLogout.Click += new System.EventHandler(this.navLogout_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.Transparent;
            this.pnlMain.Controls.Add(this.lblTitle);
            this.pnlMain.Controls.Add(this.lblSubtitle);
            this.pnlMain.Controls.Add(this.mainDivider);
            this.pnlMain.Controls.Add(this.infoPanel);
            this.pnlMain.Location = new System.Drawing.Point(344, 36);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(860, 688);
            this.pnlMain.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Courier New", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(40, 34);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(780, 42);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Profile Information";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Courier New", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(174)))), ((int)(((byte)(200)))));
            this.lblSubtitle.Location = new System.Drawing.Point(40, 78);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(780, 22);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Your personal account details";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSubtitle.UseMnemonic = false;
            // 
            // mainDivider
            // 
            this.mainDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(115)))));
            this.mainDivider.Location = new System.Drawing.Point(40, 124);
            this.mainDivider.Name = "mainDivider";
            this.mainDivider.Size = new System.Drawing.Size(780, 1);
            this.mainDivider.TabIndex = 2;
            // 
            // infoPanel
            // 
            this.infoPanel.BackColor = System.Drawing.Color.Transparent;
            this.infoPanel.Location = new System.Drawing.Point(40, 152);
            this.infoPanel.Name = "infoPanel";
            this.infoPanel.Size = new System.Drawing.Size(780, 496);
            this.infoPanel.TabIndex = 3;
            this.infoPanel.TabStop = false;
            // 
            // UserProfileForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackgroundImage = global::FitnessTrackerAssignment.Properties.Resources.background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1240, 760);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlMain);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "UserProfileForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fitness Tracker - Profile";
            this.Load += new System.EventHandler(this.UserProfileForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);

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

        private GlassPanel pnlSidebar;
        private GlassPanel pnlMain;
        private AvatarPanel avatar;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Panel sidebarDivider;
        private SidebarButton navDashboard;
        private SidebarButton navActivities;
        private SidebarButton navProfile;
        private SidebarButton navLogout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel mainDivider;
        private ProfileInfoPanel infoPanel;
    }
}