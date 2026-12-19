using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    partial class GoalSettingsForm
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
        public GoalSettingsForm() : this(0, "User")
        {
        }

        #region Windows Form Designer generated code

        // Layout grid (Dashboard နဲ့ တူတူ - 1550 x 950 @120 DPI)
        //   Form        1550 x 950
        //   Card panel  x325 y45  900 x 860   (centered, inner padding 50, content width 800)
        private void InitializeComponent()
        {
            this.pnlCard = new FitnessTrackerAssignment.GlassPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.topDivider = new System.Windows.Forms.Panel();
            this.lblCurrentHeader = new System.Windows.Forms.Label();
            this.lblCurCal = new System.Windows.Forms.Label();
            this.lblCurWeekly = new System.Windows.Forms.Label();
            this.lblCurFocus = new System.Windows.Forms.Label();
            this.midDivider = new System.Windows.Forms.Panel();
            this.lblUpdateHeader = new System.Windows.Forms.Label();
            this.lblCalInput = new System.Windows.Forms.Label();
            this.numCalories = new System.Windows.Forms.NumericUpDown();
            this.lblWeeklyInput = new System.Windows.Forms.Label();
            this.numWeekly = new System.Windows.Forms.NumericUpDown();
            this.lblFocusInput = new System.Windows.Forms.Label();
            this.cboFocus = new System.Windows.Forms.ComboBox();
            this.lblGoalProgress = new System.Windows.Forms.Label();
            this.btnSave = new FitnessTrackerAssignment.NeonButton();
            this.btnBack = new FitnessTrackerAssignment.NeonButton();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCalories)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeekly)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Controls.Add(this.lblSubtitle);
            this.pnlCard.Controls.Add(this.topDivider);
            this.pnlCard.Controls.Add(this.lblCurrentHeader);
            this.pnlCard.Controls.Add(this.lblCurCal);
            this.pnlCard.Controls.Add(this.lblCurWeekly);
            this.pnlCard.Controls.Add(this.lblCurFocus);
            this.pnlCard.Controls.Add(this.midDivider);
            this.pnlCard.Controls.Add(this.lblUpdateHeader);
            this.pnlCard.Controls.Add(this.lblCalInput);
            this.pnlCard.Controls.Add(this.numCalories);
            this.pnlCard.Controls.Add(this.lblWeeklyInput);
            this.pnlCard.Controls.Add(this.numWeekly);
            this.pnlCard.Controls.Add(this.lblFocusInput);
            this.pnlCard.Controls.Add(this.cboFocus);
            this.pnlCard.Controls.Add(this.lblGoalProgress);
            this.pnlCard.Controls.Add(this.btnSave);
            this.pnlCard.Controls.Add(this.btnBack);
            this.pnlCard.Controls.Add(this.lblStatus);
            this.pnlCard.Location = new System.Drawing.Point(325, 45);
            this.pnlCard.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(900, 860);
            this.pnlCard.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Courier New", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(50, 38);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(800, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "TARGET FITNESS GOALS";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.UseMnemonic = false;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Courier New", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(174)))), ((int)(((byte)(200)))));
            this.lblSubtitle.Location = new System.Drawing.Point(50, 92);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(800, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Set the targets you want to reach";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSubtitle.UseMnemonic = false;
            // 
            // topDivider
            // 
            this.topDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(115)))));
            this.topDivider.Location = new System.Drawing.Point(50, 135);
            this.topDivider.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.topDivider.Name = "topDivider";
            this.topDivider.Size = new System.Drawing.Size(800, 1);
            this.topDivider.TabIndex = 2;
            // 
            // lblCurrentHeader
            // 
            this.lblCurrentHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblCurrentHeader.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.lblCurrentHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(93)))), ((int)(((byte)(255)))));
            this.lblCurrentHeader.Location = new System.Drawing.Point(50, 158);
            this.lblCurrentHeader.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCurrentHeader.Name = "lblCurrentHeader";
            this.lblCurrentHeader.Size = new System.Drawing.Size(800, 30);
            this.lblCurrentHeader.TabIndex = 3;
            this.lblCurrentHeader.Text = "CURRENT ACTIVE GOALS";
            this.lblCurrentHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCurrentHeader.UseMnemonic = false;
            // 
            // lblCurCal
            // 
            this.lblCurCal.BackColor = System.Drawing.Color.Transparent;
            this.lblCurCal.Font = new System.Drawing.Font("Courier New", 11F);
            this.lblCurCal.ForeColor = System.Drawing.Color.White;
            this.lblCurCal.Location = new System.Drawing.Point(70, 196);
            this.lblCurCal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCurCal.Name = "lblCurCal";
            this.lblCurCal.Size = new System.Drawing.Size(780, 30);
            this.lblCurCal.TabIndex = 4;
            this.lblCurCal.Text = "•  Daily Calorie Burn Target : 0 kcal";
            this.lblCurCal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCurCal.UseMnemonic = false;
            // 
            // lblCurWeekly
            // 
            this.lblCurWeekly.BackColor = System.Drawing.Color.Transparent;
            this.lblCurWeekly.Font = new System.Drawing.Font("Courier New", 11F);
            this.lblCurWeekly.ForeColor = System.Drawing.Color.White;
            this.lblCurWeekly.Location = new System.Drawing.Point(70, 230);
            this.lblCurWeekly.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCurWeekly.Name = "lblCurWeekly";
            this.lblCurWeekly.Size = new System.Drawing.Size(780, 30);
            this.lblCurWeekly.TabIndex = 5;
            this.lblCurWeekly.Text = "•  Weekly Workout Frequency  : 0 Sessions";
            this.lblCurWeekly.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCurWeekly.UseMnemonic = false;
            // 
            // lblCurFocus
            // 
            this.lblCurFocus.BackColor = System.Drawing.Color.Transparent;
            this.lblCurFocus.Font = new System.Drawing.Font("Courier New", 11F);
            this.lblCurFocus.ForeColor = System.Drawing.Color.White;
            this.lblCurFocus.Location = new System.Drawing.Point(70, 264);
            this.lblCurFocus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCurFocus.Name = "lblCurFocus";
            this.lblCurFocus.Size = new System.Drawing.Size(780, 30);
            this.lblCurFocus.TabIndex = 6;
            this.lblCurFocus.Text = "•  Primary Focus            : -";
            this.lblCurFocus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCurFocus.UseMnemonic = false;
            // 
            // midDivider
            // 
            this.midDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(115)))));
            this.midDivider.Location = new System.Drawing.Point(50, 318);
            this.midDivider.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.midDivider.Name = "midDivider";
            this.midDivider.Size = new System.Drawing.Size(800, 1);
            this.midDivider.TabIndex = 7;
            // 
            // lblUpdateHeader
            // 
            this.lblUpdateHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblUpdateHeader.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.lblUpdateHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.lblUpdateHeader.Location = new System.Drawing.Point(50, 340);
            this.lblUpdateHeader.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUpdateHeader.Name = "lblUpdateHeader";
            this.lblUpdateHeader.Size = new System.Drawing.Size(800, 30);
            this.lblUpdateHeader.TabIndex = 8;
            this.lblUpdateHeader.Text = "[+] SET / UPDATE YOUR TARGETS";
            this.lblUpdateHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUpdateHeader.UseMnemonic = false;
            // 
            // lblCalInput
            // 
            this.lblCalInput.BackColor = System.Drawing.Color.Transparent;
            this.lblCalInput.Font = new System.Drawing.Font("Courier New", 10F);
            this.lblCalInput.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(174)))), ((int)(((byte)(200)))));
            this.lblCalInput.Location = new System.Drawing.Point(50, 388);
            this.lblCalInput.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalInput.Name = "lblCalInput";
            this.lblCalInput.Size = new System.Drawing.Size(800, 28);
            this.lblCalInput.TabIndex = 9;
            this.lblCalInput.Text = "Daily Calorie Burn Target (kcal):";
            this.lblCalInput.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCalInput.UseMnemonic = false;
            // 
            // numCalories
            // 
            this.numCalories.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(66)))));
            this.numCalories.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numCalories.Font = new System.Drawing.Font("Courier New", 14F, System.Drawing.FontStyle.Bold);
            this.numCalories.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.numCalories.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            this.numCalories.Location = new System.Drawing.Point(50, 420);
            this.numCalories.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.numCalories.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numCalories.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numCalories.Name = "numCalories";
            this.numCalories.Size = new System.Drawing.Size(800, 40);
            this.numCalories.TabIndex = 10;
            this.numCalories.Value = new decimal(new int[] { 500, 0, 0, 0 });
            // 
            // lblWeeklyInput
            // 
            this.lblWeeklyInput.BackColor = System.Drawing.Color.Transparent;
            this.lblWeeklyInput.Font = new System.Drawing.Font("Courier New", 10F);
            this.lblWeeklyInput.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(174)))), ((int)(((byte)(200)))));
            this.lblWeeklyInput.Location = new System.Drawing.Point(50, 485);
            this.lblWeeklyInput.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWeeklyInput.Name = "lblWeeklyInput";
            this.lblWeeklyInput.Size = new System.Drawing.Size(800, 28);
            this.lblWeeklyInput.TabIndex = 11;
            this.lblWeeklyInput.Text = "Weekly Workout Sessions Target:";
            this.lblWeeklyInput.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblWeeklyInput.UseMnemonic = false;
            // 
            // numWeekly
            // 
            this.numWeekly.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(66)))));
            this.numWeekly.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numWeekly.Font = new System.Drawing.Font("Courier New", 14F, System.Drawing.FontStyle.Bold);
            this.numWeekly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.numWeekly.Location = new System.Drawing.Point(50, 517);
            this.numWeekly.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.numWeekly.Maximum = new decimal(new int[] { 21, 0, 0, 0 });
            this.numWeekly.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numWeekly.Name = "numWeekly";
            this.numWeekly.Size = new System.Drawing.Size(800, 40);
            this.numWeekly.TabIndex = 12;
            this.numWeekly.Value = new decimal(new int[] { 4, 0, 0, 0 });
            // 
            // lblFocusInput
            // 
            this.lblFocusInput.BackColor = System.Drawing.Color.Transparent;
            this.lblFocusInput.Font = new System.Drawing.Font("Courier New", 10F);
            this.lblFocusInput.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(174)))), ((int)(((byte)(200)))));
            this.lblFocusInput.Location = new System.Drawing.Point(50, 582);
            this.lblFocusInput.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFocusInput.Name = "lblFocusInput";
            this.lblFocusInput.Size = new System.Drawing.Size(800, 28);
            this.lblFocusInput.TabIndex = 13;
            this.lblFocusInput.Text = "Primary Fitness Goal Focus:";
            this.lblFocusInput.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFocusInput.UseMnemonic = false;
            // 
            // cboFocus
            // 
            this.cboFocus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(66)))));
            this.cboFocus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cboFocus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFocus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboFocus.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold);
            this.cboFocus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.cboFocus.FormattingEnabled = true;
            this.cboFocus.Items.AddRange(new object[] {
            "Weight Loss / Fat Burn",
            "Build Muscle",
            "Improve Endurance",
            "Stay Active / Maintain",
            "Flexibility & Wellness"});
            this.cboFocus.Location = new System.Drawing.Point(50, 614);
            this.cboFocus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboFocus.Name = "cboFocus";
            this.cboFocus.Size = new System.Drawing.Size(800, 36);
            this.cboFocus.TabIndex = 14;
            // 
            // lblGoalProgress
            // 
            this.lblGoalProgress.BackColor = System.Drawing.Color.Transparent;
            this.lblGoalProgress.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Bold);
            this.lblGoalProgress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(200)))), ((int)(((byte)(80)))));
            this.lblGoalProgress.Location = new System.Drawing.Point(50, 662);
            this.lblGoalProgress.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGoalProgress.Name = "lblGoalProgress";
            this.lblGoalProgress.Size = new System.Drawing.Size(800, 36);
            this.lblGoalProgress.TabIndex = 18;
            this.lblGoalProgress.Text = "";
            this.lblGoalProgress.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblGoalProgress.UseMnemonic = false;
            // 
            // btnSave
            // 
            this.btnSave.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(50, 705);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(385, 58);
            this.btnSave.TabIndex = 15;
            this.btnSave.Text = "SAVE GOALS";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnBack
            // 
            this.btnBack.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(64)))), ((int)(((byte)(160)))));
            this.btnBack.BackColor = System.Drawing.Color.Transparent;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Bold);
            this.btnBack.Location = new System.Drawing.Point(465, 705);
            this.btnBack.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(385, 58);
            this.btnBack.TabIndex = 16;
            this.btnBack.Text = "BACK TO DASH";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(255)))), ((int)(((byte)(160)))));
            this.lblStatus.Location = new System.Drawing.Point(50, 785);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(800, 36);
            this.lblStatus.TabIndex = 17;
            this.lblStatus.Text = "";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStatus.UseMnemonic = false;
            // 
            // GoalSettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackgroundImage = global::FitnessTrackerAssignment.Properties.Resources.background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1550, 950);
            this.Controls.Add(this.pnlCard);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "GoalSettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fitness Tracker - Goal Settings";
            this.Load += new System.EventHandler(this.GoalSettingsForm_Load);
            this.pnlCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numCalories)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeekly)).EndInit();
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

        private GlassPanel pnlCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel topDivider;
        private System.Windows.Forms.Label lblCurrentHeader;
        private System.Windows.Forms.Label lblCurCal;
        private System.Windows.Forms.Label lblCurWeekly;
        private System.Windows.Forms.Label lblCurFocus;
        private System.Windows.Forms.Panel midDivider;
        private System.Windows.Forms.Label lblUpdateHeader;
        private System.Windows.Forms.Label lblCalInput;
        private System.Windows.Forms.NumericUpDown numCalories;
        private System.Windows.Forms.Label lblWeeklyInput;
        private System.Windows.Forms.NumericUpDown numWeekly;
        private System.Windows.Forms.Label lblFocusInput;
        private System.Windows.Forms.ComboBox cboFocus;
        private System.Windows.Forms.Label lblGoalProgress;
        private NeonButton btnSave;
        private NeonButton btnBack;
        private System.Windows.Forms.Label lblStatus;
    }
}