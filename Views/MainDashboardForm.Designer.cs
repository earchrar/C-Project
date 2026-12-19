using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    partial class MainDashboardForm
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

        // WinForms Designer အတွက်သာ (runtime မှာ မသုံးပါ)
        public MainDashboardForm() : this(0, "User")
        {
        }

        #region Windows Form Designer generated code

        // Layout grid
        //   Form        1240 x 760   (outer margin 36, gap between panels 28)
        //   Sidebar     x36  y36  280 x 688
        //   Main panel  x344 y36  860 x 688   (inner padding 40, content width 780)
        //   Cards       3 per row, 244 x 140, horizontal gap 24, vertical gap 24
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
            this.btnSetGoal = new FitnessTrackerAssignment.NeonButton();
            this.btnReports = new FitnessTrackerAssignment.NeonButton();
            this.mainDivider = new System.Windows.Forms.Panel();
            this.goalPanel = new FitnessTrackerAssignment.GoalProgressPanel();
            this.lblSelect = new System.Windows.Forms.Label();
            this.cardWalking = new FitnessTrackerAssignment.ActivityCard();
            this.cardSwimming = new FitnessTrackerAssignment.ActivityCard();
            this.cardCycling = new FitnessTrackerAssignment.ActivityCard();
            this.cardJumping = new FitnessTrackerAssignment.ActivityCard();
            this.cardYoga = new FitnessTrackerAssignment.ActivityCard();
            this.cardBadminton = new FitnessTrackerAssignment.ActivityCard();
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
            this.pnlSidebar.Location = new System.Drawing.Point(45, 45);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(350, 860);
            this.pnlSidebar.TabIndex = 0;
            // 
            // avatar
            // 
            this.avatar.BackColor = System.Drawing.Color.Transparent;
            this.avatar.Location = new System.Drawing.Point(100, 55);
            this.avatar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.avatar.Name = "avatar";
            this.avatar.Size = new System.Drawing.Size(150, 150);
            this.avatar.TabIndex = 0;
            this.avatar.TabStop = false;
            // 
            // lblWelcome
            // 
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Font = new System.Drawing.Font("Courier New", 11F);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(174)))), ((int)(((byte)(200)))));
            this.lblWelcome.Location = new System.Drawing.Point(0, 230);
            this.lblWelcome.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(350, 30);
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
            this.lblUsername.Location = new System.Drawing.Point(20, 265);
            this.lblUsername.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(310, 42);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "username";
            this.lblUsername.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // sidebarDivider
            // 
            this.sidebarDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(115)))));
            this.sidebarDivider.Location = new System.Drawing.Point(40, 338);
            this.sidebarDivider.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.sidebarDivider.Name = "sidebarDivider";
            this.sidebarDivider.Size = new System.Drawing.Size(270, 1);
            this.sidebarDivider.TabIndex = 3;
            // 
            // navDashboard
            // 
            this.navDashboard.Active = true;
            this.navDashboard.BackColor = System.Drawing.Color.Transparent;
            this.navDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navDashboard.Danger = false;
            this.navDashboard.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.navDashboard.IconKind = FitnessTrackerAssignment.SidebarIcon.Dashboard;
            this.navDashboard.Location = new System.Drawing.Point(25, 372);
            this.navDashboard.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.navDashboard.Name = "navDashboard";
            this.navDashboard.Size = new System.Drawing.Size(300, 65);
            this.navDashboard.TabIndex = 4;
            this.navDashboard.Text = "Dashboard";
            // 
            // navActivities
            // 
            this.navActivities.Active = false;
            this.navActivities.BackColor = System.Drawing.Color.Transparent;
            this.navActivities.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navActivities.Danger = false;
            this.navActivities.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.navActivities.IconKind = FitnessTrackerAssignment.SidebarIcon.Activity;
            this.navActivities.Location = new System.Drawing.Point(25, 458);
            this.navActivities.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.navActivities.Name = "navActivities";
            this.navActivities.Size = new System.Drawing.Size(300, 65);
            this.navActivities.TabIndex = 5;
            this.navActivities.Text = "Goal Settings";
            this.navActivities.Click += new System.EventHandler(this.navActivities_Click);
            // 
            // navProfile
            // 
            this.navProfile.Active = false;
            this.navProfile.BackColor = System.Drawing.Color.Transparent;
            this.navProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navProfile.Danger = false;
            this.navProfile.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.navProfile.IconKind = FitnessTrackerAssignment.SidebarIcon.Profile;
            this.navProfile.Location = new System.Drawing.Point(25, 542);
            this.navProfile.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.navProfile.Name = "navProfile";
            this.navProfile.Size = new System.Drawing.Size(300, 65);
            this.navProfile.TabIndex = 6;
            this.navProfile.Text = "Profile";
            this.navProfile.Click += new System.EventHandler(this.navProfile_Click);
            // 
            // navLogout
            // 
            this.navLogout.Active = false;
            this.navLogout.BackColor = System.Drawing.Color.Transparent;
            this.navLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navLogout.Danger = true;
            this.navLogout.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.navLogout.IconKind = FitnessTrackerAssignment.SidebarIcon.Logout;
            this.navLogout.Location = new System.Drawing.Point(25, 750);
            this.navLogout.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.navLogout.Name = "navLogout";
            this.navLogout.Size = new System.Drawing.Size(300, 65);
            this.navLogout.TabIndex = 7;
            this.navLogout.Text = "Logout";
            this.navLogout.Click += new System.EventHandler(this.navLogout_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.Transparent;
            this.pnlMain.Controls.Add(this.lblTitle);
            this.pnlMain.Controls.Add(this.lblSubtitle);
            this.pnlMain.Controls.Add(this.btnSetGoal);
            this.pnlMain.Controls.Add(this.btnReports);
            this.pnlMain.Controls.Add(this.mainDivider);
            this.pnlMain.Controls.Add(this.goalPanel);
            this.pnlMain.Controls.Add(this.lblSelect);
            this.pnlMain.Controls.Add(this.cardWalking);
            this.pnlMain.Controls.Add(this.cardSwimming);
            this.pnlMain.Controls.Add(this.cardCycling);
            this.pnlMain.Controls.Add(this.cardJumping);
            this.pnlMain.Controls.Add(this.cardYoga);
            this.pnlMain.Controls.Add(this.cardBadminton);
            this.pnlMain.Location = new System.Drawing.Point(430, 45);
            this.pnlMain.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1075, 860);
            this.pnlMain.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Courier New", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(50, 42);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(525, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Main Dashboard";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Courier New", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(174)))), ((int)(((byte)(200)))));
            this.lblSubtitle.Location = new System.Drawing.Point(50, 98);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(525, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Track your goal & record activities";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSubtitle.UseMnemonic = false;
            // 
            // btnSetGoal
            // 
            this.btnSetGoal.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.btnSetGoal.BackColor = System.Drawing.Color.Transparent;
            this.btnSetGoal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSetGoal.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Bold);
            this.btnSetGoal.Location = new System.Drawing.Point(618, 55);
            this.btnSetGoal.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSetGoal.Name = "btnSetGoal";
            this.btnSetGoal.Size = new System.Drawing.Size(188, 55);
            this.btnSetGoal.TabIndex = 2;
            this.btnSetGoal.Text = "Set Goal";
            this.btnSetGoal.Click += new System.EventHandler(this.btnSetGoal_Click);
            // 
            // btnReports
            // 
            this.btnReports.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(64)))), ((int)(((byte)(160)))));
            this.btnReports.BackColor = System.Drawing.Color.Transparent;
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Bold);
            this.btnReports.Location = new System.Drawing.Point(825, 55);
            this.btnReports.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(200, 55);
            this.btnReports.TabIndex = 3;
            this.btnReports.Text = "View Reports";
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // mainDivider
            // 
            this.mainDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(115)))));
            this.mainDivider.Location = new System.Drawing.Point(50, 155);
            this.mainDivider.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.mainDivider.Name = "mainDivider";
            this.mainDivider.Size = new System.Drawing.Size(975, 1);
            this.mainDivider.TabIndex = 4;
            // 
            // goalPanel
            // 
            this.goalPanel.BackColor = System.Drawing.Color.Transparent;
            this.goalPanel.Location = new System.Drawing.Point(50, 190);
            this.goalPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.goalPanel.Name = "goalPanel";
            this.goalPanel.Size = new System.Drawing.Size(975, 160);
            this.goalPanel.TabIndex = 5;
            this.goalPanel.TabStop = false;
            // 
            // lblSelect
            // 
            this.lblSelect.BackColor = System.Drawing.Color.Transparent;
            this.lblSelect.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.lblSelect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(93)))), ((int)(((byte)(255)))));
            this.lblSelect.Location = new System.Drawing.Point(50, 385);
            this.lblSelect.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSelect.Name = "lblSelect";
            this.lblSelect.Size = new System.Drawing.Size(975, 30);
            this.lblSelect.TabIndex = 6;
            this.lblSelect.Text = "SELECT AN ACTIVITY TO RECORD";
            this.lblSelect.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cardWalking
            // 
            this.cardWalking.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.cardWalking.BackColor = System.Drawing.Color.Transparent;
            this.cardWalking.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardWalking.Emoji = "🚶";
            this.cardWalking.Location = new System.Drawing.Point(50, 435);
            this.cardWalking.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cardWalking.Name = "cardWalking";
            this.cardWalking.Size = new System.Drawing.Size(305, 175);
            this.cardWalking.Subtitle = "Steps, Dist, Time";
            this.cardWalking.TabIndex = 7;
            this.cardWalking.Tag = "Walking";
            this.cardWalking.Title = "Walking";
            this.cardWalking.Click += new System.EventHandler(this.Card_Click);
            // 
            // cardSwimming
            // 
            this.cardSwimming.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(93)))), ((int)(((byte)(255)))));
            this.cardSwimming.BackColor = System.Drawing.Color.Transparent;
            this.cardSwimming.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardSwimming.Emoji = "🏊";
            this.cardSwimming.Location = new System.Drawing.Point(385, 435);
            this.cardSwimming.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cardSwimming.Name = "cardSwimming";
            this.cardSwimming.Size = new System.Drawing.Size(305, 175);
            this.cardSwimming.Subtitle = "Laps, Time, HR";
            this.cardSwimming.TabIndex = 8;
            this.cardSwimming.Tag = "Swimming";
            this.cardSwimming.Title = "Swimming";
            this.cardSwimming.Click += new System.EventHandler(this.Card_Click);
            // 
            // cardCycling
            // 
            this.cardCycling.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(64)))), ((int)(((byte)(160)))));
            this.cardCycling.BackColor = System.Drawing.Color.Transparent;
            this.cardCycling.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardCycling.Emoji = "🚴";
            this.cardCycling.Location = new System.Drawing.Point(720, 435);
            this.cardCycling.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cardCycling.Name = "cardCycling";
            this.cardCycling.Size = new System.Drawing.Size(305, 175);
            this.cardCycling.Subtitle = "Dist, Speed, Time";
            this.cardCycling.TabIndex = 9;
            this.cardCycling.Tag = "Cycling";
            this.cardCycling.Title = "Cycling";
            this.cardCycling.Click += new System.EventHandler(this.Card_Click);
            // 
            // cardJumping
            // 
            this.cardJumping.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(64)))), ((int)(((byte)(160)))));
            this.cardJumping.BackColor = System.Drawing.Color.Transparent;
            this.cardJumping.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardJumping.Emoji = "🤸";
            this.cardJumping.Location = new System.Drawing.Point(50, 640);
            this.cardJumping.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cardJumping.Name = "cardJumping";
            this.cardJumping.Size = new System.Drawing.Size(305, 175);
            this.cardJumping.Subtitle = "Jumps, Sets, Time";
            this.cardJumping.TabIndex = 10;
            this.cardJumping.Tag = "Jumping";
            this.cardJumping.Title = "Jumping";
            this.cardJumping.Click += new System.EventHandler(this.Card_Click);
            // 
            // cardYoga
            // 
            this.cardYoga.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.cardYoga.BackColor = System.Drawing.Color.Transparent;
            this.cardYoga.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardYoga.Emoji = "🧘";
            this.cardYoga.Location = new System.Drawing.Point(385, 640);
            this.cardYoga.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cardYoga.Name = "cardYoga";
            this.cardYoga.Size = new System.Drawing.Size(305, 175);
            this.cardYoga.Subtitle = "Poses, Level, Time";
            this.cardYoga.TabIndex = 11;
            this.cardYoga.Tag = "Yoga";
            this.cardYoga.Title = "Yoga";
            this.cardYoga.Click += new System.EventHandler(this.Card_Click);
            // 
            // cardBadminton
            // 
            this.cardBadminton.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(93)))), ((int)(((byte)(255)))));
            this.cardBadminton.BackColor = System.Drawing.Color.Transparent;
            this.cardBadminton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardBadminton.Emoji = "🏸";
            this.cardBadminton.Location = new System.Drawing.Point(720, 640);
            this.cardBadminton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cardBadminton.Name = "cardBadminton";
            this.cardBadminton.Size = new System.Drawing.Size(305, 175);
            this.cardBadminton.Subtitle = "Sets, Intensity";
            this.cardBadminton.TabIndex = 12;
            this.cardBadminton.Tag = "Badminton";
            this.cardBadminton.Title = "Badminton";
            this.cardBadminton.Click += new System.EventHandler(this.Card_Click);
            // 
            // MainDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackgroundImage = global::FitnessTrackerAssignment.Properties.Resources.background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1550, 950);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlMain);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "MainDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fitness Tracker - Main Dashboard";
            this.Load += new System.EventHandler(this.MainDashboardForm_Load);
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
        private NeonButton btnSetGoal;
        private NeonButton btnReports;
        private System.Windows.Forms.Panel mainDivider;
        private GoalProgressPanel goalPanel;
        private System.Windows.Forms.Label lblSelect;
        private ActivityCard cardWalking;
        private ActivityCard cardSwimming;
        private ActivityCard cardCycling;
        private ActivityCard cardJumping;
        private ActivityCard cardYoga;
        private ActivityCard cardBadminton;
    }
}