using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    partial class SwimmingForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblIcon;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlContent = new FitnessTrackerAssignment.GlassPanel();
            this.lblActivity = new System.Windows.Forms.Label();
            this.lblIcon = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.lblLaps = new System.Windows.Forms.Label();
            this.txtLaps = new FitnessTrackerAssignment.NeonTextBox();
            this.lblTime = new System.Windows.Forms.Label();
            this.txtTime = new FitnessTrackerAssignment.NeonTextBox();
            this.lblHeartRate = new System.Windows.Forms.Label();
            this.txtHeartRate = new FitnessTrackerAssignment.NeonTextBox();
            this.btnCalculate = new FitnessTrackerAssignment.GlowButton();
            this.pnlContent.SuspendLayout();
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
            this.pnlContent.Controls.Add(this.lblLaps);
            this.pnlContent.Controls.Add(this.txtLaps);
            this.pnlContent.Controls.Add(this.lblTime);
            this.pnlContent.Controls.Add(this.txtTime);
            this.pnlContent.Controls.Add(this.lblHeartRate);
            this.pnlContent.Controls.Add(this.txtHeartRate);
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
            this.lblActivity.Size = new System.Drawing.Size(200, 38);
            this.lblActivity.TabIndex = 0;
            this.lblActivity.Text = "SWIMMING";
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
            this.lblIcon.Text = "🏊";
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
            this.lblSubtitle.Text = "Log your swim & calculate calories";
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
            // lblLaps
            // 
            this.lblLaps.BackColor = System.Drawing.Color.Transparent;
            this.lblLaps.Font = new System.Drawing.Font("Courier New", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLaps.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(192)))), ((int)(((byte)(216)))));
            this.lblLaps.Location = new System.Drawing.Point(42, 132);
            this.lblLaps.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLaps.Name = "lblLaps";
            this.lblLaps.Size = new System.Drawing.Size(375, 22);
            this.lblLaps.TabIndex = 4;
            this.lblLaps.Text = "NUMBER OF LAPS *";
            // 
            // txtLaps
            // 
            this.txtLaps.BackColor = System.Drawing.Color.Transparent;
            this.txtLaps.CornerRadius = 10;
            this.txtLaps.Location = new System.Drawing.Point(40, 160);
            this.txtLaps.Margin = new System.Windows.Forms.Padding(4);
            this.txtLaps.Name = "txtLaps";
            this.txtLaps.Placeholder = "Enter number of laps (e.g., 20)";
            this.txtLaps.Size = new System.Drawing.Size(595, 55);
            this.txtLaps.TabIndex = 5;
            // 
            // lblTime
            // 
            this.lblTime.BackColor = System.Drawing.Color.Transparent;
            this.lblTime.Font = new System.Drawing.Font("Courier New", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(192)))), ((int)(((byte)(216)))));
            this.lblTime.Location = new System.Drawing.Point(42, 232);
            this.lblTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(375, 22);
            this.lblTime.TabIndex = 6;
            this.lblTime.Text = "TIME TAKEN (mins) *";
            // 
            // txtTime
            // 
            this.txtTime.BackColor = System.Drawing.Color.Transparent;
            this.txtTime.CornerRadius = 10;
            this.txtTime.Location = new System.Drawing.Point(40, 260);
            this.txtTime.Margin = new System.Windows.Forms.Padding(4);
            this.txtTime.Name = "txtTime";
            this.txtTime.Placeholder = "Enter time taken (e.g., 45)";
            this.txtTime.Size = new System.Drawing.Size(595, 55);
            this.txtTime.TabIndex = 7;
            // 
            // lblHeartRate
            // 
            this.lblHeartRate.BackColor = System.Drawing.Color.Transparent;
            this.lblHeartRate.Font = new System.Drawing.Font("Courier New", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHeartRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(192)))), ((int)(((byte)(216)))));
            this.lblHeartRate.Location = new System.Drawing.Point(42, 332);
            this.lblHeartRate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeartRate.Name = "lblHeartRate";
            this.lblHeartRate.Size = new System.Drawing.Size(375, 22);
            this.lblHeartRate.TabIndex = 8;
            this.lblHeartRate.Text = "AVERAGE HEART RATE (bpm) *";
            // 
            // txtHeartRate
            // 
            this.txtHeartRate.BackColor = System.Drawing.Color.Transparent;
            this.txtHeartRate.CornerRadius = 10;
            this.txtHeartRate.Location = new System.Drawing.Point(40, 360);
            this.txtHeartRate.Margin = new System.Windows.Forms.Padding(4);
            this.txtHeartRate.Name = "txtHeartRate";
            this.txtHeartRate.Placeholder = "Enter avg heart rate (e.g., 130)";
            this.txtHeartRate.Size = new System.Drawing.Size(595, 55);
            this.txtHeartRate.TabIndex = 9;
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.Transparent;
            this.btnCalculate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(35, 442);
            this.btnCalculate.Margin = new System.Windows.Forms.Padding(4);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(605, 70);
            this.btnCalculate.TabIndex = 10;
            this.btnCalculate.Text = "CALCULATE CALORIES";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // SwimmingForm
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
            this.Name = "SwimmingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fitness Tracker - Swimming";
            this.Load += new System.EventHandler(this.SwimmingForm_Load);
            this.pnlContent.ResumeLayout(false);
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
        private System.Windows.Forms.Label lblLaps;
        private NeonTextBox txtLaps;
        private System.Windows.Forms.Label lblTime;
        private NeonTextBox txtTime;
        private System.Windows.Forms.Label lblHeartRate;
        private NeonTextBox txtHeartRate;
        private GlowButton btnCalculate;
    }
}