using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    partial class BadmintonForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblIcon;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        // Design size: 775 x 600 (same layout as WalkingForm)
        private void InitializeComponent()
        {
            this.pnlContent = new FitnessTrackerAssignment.GlassPanel();
            this.lblActivity = new System.Windows.Forms.Label();
            this.lblIcon = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.lblCount = new System.Windows.Forms.Label();
            this.txtCount = new FitnessTrackerAssignment.NeonTextBox();
            this.lblLevel = new System.Windows.Forms.Label();
            this.pnlLevel = new System.Windows.Forms.Panel();
            this.cmbLevel = new System.Windows.Forms.ComboBox();
            this.lblTime = new System.Windows.Forms.Label();
            this.txtTime = new FitnessTrackerAssignment.NeonTextBox();
            this.btnCalculate = new FitnessTrackerAssignment.GlowButton();
            this.pnlContent.SuspendLayout();
            this.pnlLevel.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.Transparent;
            this.pnlContent.Controls.Add(this.lblActivity);
            this.pnlContent.Controls.Add(this.lblIcon);
            this.pnlContent.Controls.Add(this.lblSubtitle);
            this.pnlContent.Controls.Add(this.dtpDate);
            this.pnlContent.Controls.Add(this.pnlDivider);
            this.pnlContent.Controls.Add(this.lblCount);
            this.pnlContent.Controls.Add(this.txtCount);
            this.pnlContent.Controls.Add(this.lblLevel);
            this.pnlContent.Controls.Add(this.pnlLevel);
            this.pnlContent.Controls.Add(this.lblTime);
            this.pnlContent.Controls.Add(this.txtTime);
            this.pnlContent.Controls.Add(this.btnCalculate);
            this.pnlContent.Location = new System.Drawing.Point(50, 35);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(4);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(675, 530);
            this.pnlContent.TabIndex = 0;
            // 
            // lblActivity
            // 
            this.lblActivity.BackColor = System.Drawing.Color.Transparent;
            this.lblActivity.Font = new System.Drawing.Font("Courier New", 18F, System.Drawing.FontStyle.Bold);
            this.lblActivity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(93)))), ((int)(((byte)(255)))));
            this.lblActivity.Location = new System.Drawing.Point(99, 22);
            this.lblActivity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblActivity.Name = "lblActivity";
            this.lblActivity.Size = new System.Drawing.Size(240, 38);
            this.lblActivity.TabIndex = 0;
            this.lblActivity.Text = "BADMINTON";
            // 
            // lblIcon
            // 
            this.lblIcon.BackColor = System.Drawing.Color.Transparent;
            this.lblIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 28F);
            this.lblIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(93)))), ((int)(((byte)(255)))));
            this.lblIcon.Location = new System.Drawing.Point(34, 13);
            this.lblIcon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIcon.Name = "lblIcon";
            this.lblIcon.Size = new System.Drawing.Size(80, 75);
            this.lblIcon.TabIndex = 11;
            this.lblIcon.Text = "🏸";
            this.lblIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Courier New", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(164)))), ((int)(((byte)(195)))));
            this.lblSubtitle.Location = new System.Drawing.Point(111, 60);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(325, 22);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Log your match & calculate calories";
            // 
            // dtpDate
            // 
            this.dtpDate.CalendarForeColor = System.Drawing.Color.White;
            this.dtpDate.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(66)))));
            this.dtpDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(93)))), ((int)(((byte)(255)))));
            this.dtpDate.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(134)))), ((int)(((byte)(165)))));
            this.dtpDate.CustomFormat = "yyyy-MM-dd";
            this.dtpDate.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(440, 25);
            this.dtpDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(212, 28);
            this.dtpDate.TabIndex = 2;
            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(125)))));
            this.pnlDivider.Location = new System.Drawing.Point(40, 112);
            this.pnlDivider.Margin = new System.Windows.Forms.Padding(4);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(595, 1);
            this.pnlDivider.TabIndex = 3;
            // 
            // lblCount
            // 
            this.lblCount.BackColor = System.Drawing.Color.Transparent;
            this.lblCount.Font = new System.Drawing.Font("Courier New", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(192)))), ((int)(((byte)(216)))));
            this.lblCount.Location = new System.Drawing.Point(42, 132);
            this.lblCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(375, 22);
            this.lblCount.TabIndex = 4;
            this.lblCount.Text = "GAMES PLAYED *";
            // 
            // txtCount
            // 
            this.txtCount.BackColor = System.Drawing.Color.Transparent;
            this.txtCount.CornerRadius = 10;
            this.txtCount.Location = new System.Drawing.Point(40, 160);
            this.txtCount.Margin = new System.Windows.Forms.Padding(4);
            this.txtCount.Name = "txtCount";
            this.txtCount.Placeholder = "Enter games played (e.g., 3)";
            this.txtCount.Size = new System.Drawing.Size(595, 55);
            this.txtCount.TabIndex = 5;
            // 
            // lblLevel
            // 
            this.lblLevel.BackColor = System.Drawing.Color.Transparent;
            this.lblLevel.Font = new System.Drawing.Font("Courier New", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(192)))), ((int)(((byte)(216)))));
            this.lblLevel.Location = new System.Drawing.Point(42, 232);
            this.lblLevel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(375, 22);
            this.lblLevel.TabIndex = 6;
            this.lblLevel.Text = "INTENSITY LEVEL *";
            // 
            // pnlLevel
            // 
            this.pnlLevel.BackColor = System.Drawing.Color.Transparent;
            this.pnlLevel.Controls.Add(this.cmbLevel);
            this.pnlLevel.Location = new System.Drawing.Point(40, 260);
            this.pnlLevel.Margin = new System.Windows.Forms.Padding(4);
            this.pnlLevel.Name = "pnlLevel";
            this.pnlLevel.Size = new System.Drawing.Size(595, 34);
            this.pnlLevel.TabIndex = 7;
            // 
            // cmbLevel
            // 
            this.cmbLevel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(30)))), ((int)(((byte)(58)))));
            this.cmbLevel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLevel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbLevel.Font = new System.Drawing.Font("Courier New", 11F);
            this.cmbLevel.ForeColor = System.Drawing.Color.White;
            this.cmbLevel.FormattingEnabled = true;
            this.cmbLevel.Items.AddRange(new object[] {
            "Casual",
            "Competitive"});
            this.cmbLevel.Location = new System.Drawing.Point(2, 2);
            this.cmbLevel.Margin = new System.Windows.Forms.Padding(4);
            this.cmbLevel.Name = "cmbLevel";
            this.cmbLevel.Size = new System.Drawing.Size(591, 28);
            this.cmbLevel.TabIndex = 0;
            // 
            // lblTime
            // 
            this.lblTime.BackColor = System.Drawing.Color.Transparent;
            this.lblTime.Font = new System.Drawing.Font("Courier New", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(192)))), ((int)(((byte)(216)))));
            this.lblTime.Location = new System.Drawing.Point(42, 323);
            this.lblTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(375, 22);
            this.lblTime.TabIndex = 8;
            this.lblTime.Text = "TIME TAKEN (mins) *";
            // 
            // txtTime
            // 
            this.txtTime.BackColor = System.Drawing.Color.Transparent;
            this.txtTime.CornerRadius = 10;
            this.txtTime.Location = new System.Drawing.Point(40, 351);
            this.txtTime.Margin = new System.Windows.Forms.Padding(4);
            this.txtTime.Name = "txtTime";
            this.txtTime.Placeholder = "Enter time taken (e.g., 45)";
            this.txtTime.Size = new System.Drawing.Size(595, 55);
            this.txtTime.TabIndex = 9;
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.Transparent;
            this.btnCalculate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(30, 436);
            this.btnCalculate.Margin = new System.Windows.Forms.Padding(4);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(605, 70);
            this.btnCalculate.TabIndex = 10;
            this.btnCalculate.Text = "CALCULATE CALORIES";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // BadmintonForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackgroundImage = global::FitnessTrackerAssignment.Properties.Resources.background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(775, 600);
            this.Controls.Add(this.pnlContent);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "BadmintonForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fitness Tracker - Badminton";
            this.Load += new System.EventHandler(this.BadmintonForm_Load);
            this.pnlContent.ResumeLayout(false);
            this.pnlLevel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        // ---- Removes flicker ----
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
                return cp;
            }
        }

        private GlassPanel pnlContent;
        private System.Windows.Forms.Label lblActivity;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Label lblCount;
        private NeonTextBox txtCount;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Panel pnlLevel;
        private System.Windows.Forms.ComboBox cmbLevel;
        private System.Windows.Forms.Label lblTime;
        private NeonTextBox txtTime;
        private GlowButton btnCalculate;
    }
}