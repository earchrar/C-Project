using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    partial class WalkingForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblIcon;

        private static readonly Color FillColor = Color.FromArgb(24, 30, 58);

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        // Design size: 620 x 480
        //   Content x40  y28   540 x 424
        //   Inner width 476 (margin 32)
        private void InitializeComponent()
        {
            this.pnlContent = new FitnessTrackerAssignment.GlassPanel();
            this.lblActivity = new System.Windows.Forms.Label();
            this.lblIcon = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.lblSteps = new System.Windows.Forms.Label();
            this.txtSteps = new FitnessTrackerAssignment.NeonTextBox();
            this.lblDistance = new System.Windows.Forms.Label();
            this.txtDistance = new FitnessTrackerAssignment.NeonTextBox();
            this.lblTime = new System.Windows.Forms.Label();
            this.txtTime = new FitnessTrackerAssignment.NeonTextBox();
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
            this.pnlContent.Controls.Add(this.lblSteps);
            this.pnlContent.Controls.Add(this.txtSteps);
            this.pnlContent.Controls.Add(this.lblDistance);
            this.pnlContent.Controls.Add(this.txtDistance);
            this.pnlContent.Controls.Add(this.lblTime);
            this.pnlContent.Controls.Add(this.txtTime);
            this.pnlContent.Controls.Add(this.btnCalculate);
            this.pnlContent.Location = new System.Drawing.Point(50, 35);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(675, 530);
            this.pnlContent.TabIndex = 0;
            // 
            // lblActivity
            // 
            this.lblActivity.BackColor = System.Drawing.Color.Transparent;
            this.lblActivity.Font = new System.Drawing.Font("Courier New", 18F, System.Drawing.FontStyle.Bold);
            this.lblActivity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.lblActivity.Location = new System.Drawing.Point(99, 22);
            this.lblActivity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblActivity.Name = "lblActivity";
            this.lblActivity.Size = new System.Drawing.Size(154, 38);
            this.lblActivity.TabIndex = 0;
            this.lblActivity.Text = "WALKING";
            // 
            // lblIcon
            // 
            this.lblIcon.BackColor = System.Drawing.Color.Transparent;
            this.lblIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 28F);
            this.lblIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.lblIcon.Location = new System.Drawing.Point(34, 13);
            this.lblIcon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIcon.Name = "lblIcon";
            this.lblIcon.Size = new System.Drawing.Size(80, 75);
            this.lblIcon.TabIndex = 11;
            this.lblIcon.Text = "🚶";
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
            this.lblSubtitle.Text = "Log your walk & calculate calories";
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
            this.dtpDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(212, 28);
            this.dtpDate.TabIndex = 2;
            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(125)))));
            this.pnlDivider.Location = new System.Drawing.Point(40, 112);
            this.pnlDivider.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(595, 1);
            this.pnlDivider.TabIndex = 3;
            // 
            // lblSteps
            // 
            this.lblSteps.BackColor = System.Drawing.Color.Transparent;
            this.lblSteps.Font = new System.Drawing.Font("Courier New", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSteps.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(192)))), ((int)(((byte)(216)))));
            this.lblSteps.Location = new System.Drawing.Point(42, 132);
            this.lblSteps.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSteps.Name = "lblSteps";
            this.lblSteps.Size = new System.Drawing.Size(375, 22);
            this.lblSteps.TabIndex = 4;
            this.lblSteps.Text = "STEPS *";
            // 
            // txtSteps
            // 
            this.txtSteps.BackColor = System.Drawing.Color.Transparent;
            this.txtSteps.CornerRadius = 10;
            this.txtSteps.Location = new System.Drawing.Point(40, 160);
            this.txtSteps.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSteps.Name = "txtSteps";
            this.txtSteps.Placeholder = "Enter steps count (e.g., 5000)";
            this.txtSteps.Size = new System.Drawing.Size(595, 55);
            this.txtSteps.TabIndex = 5;
            // 
            // lblDistance
            // 
            this.lblDistance.BackColor = System.Drawing.Color.Transparent;
            this.lblDistance.Font = new System.Drawing.Font("Courier New", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDistance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(192)))), ((int)(((byte)(216)))));
            this.lblDistance.Location = new System.Drawing.Point(42, 232);
            this.lblDistance.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDistance.Name = "lblDistance";
            this.lblDistance.Size = new System.Drawing.Size(375, 22);
            this.lblDistance.TabIndex = 6;
            this.lblDistance.Text = "DISTANCE (km) *";
            // 
            // txtDistance
            // 
            this.txtDistance.BackColor = System.Drawing.Color.Transparent;
            this.txtDistance.CornerRadius = 10;
            this.txtDistance.Location = new System.Drawing.Point(40, 260);
            this.txtDistance.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDistance.Name = "txtDistance";
            this.txtDistance.Placeholder = "Enter distance (e.g., 3.5)";
            this.txtDistance.Size = new System.Drawing.Size(595, 55);
            this.txtDistance.TabIndex = 7;
            // 
            // lblTime
            // 
            this.lblTime.BackColor = System.Drawing.Color.Transparent;
            this.lblTime.Font = new System.Drawing.Font("Courier New", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(192)))), ((int)(((byte)(216)))));
            this.lblTime.Location = new System.Drawing.Point(42, 332);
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
            this.txtTime.Location = new System.Drawing.Point(40, 360);
            this.txtTime.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTime.Name = "txtTime";
            this.txtTime.Placeholder = "Enter time taken (e.g., 40)";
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
            this.btnCalculate.Location = new System.Drawing.Point(35, 442);
            this.btnCalculate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(605, 70);
            this.btnCalculate.TabIndex = 10;
            this.btnCalculate.Text = "CALCULATE CALORIES";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // WalkingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackgroundImage = global::FitnessTrackerAssignment.Properties.Resources.background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(775, 600);
            this.Controls.Add(this.pnlContent);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "WalkingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fitness Tracker - Walking";
            this.Load += new System.EventHandler(this.WalkingForm_Load);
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
        private System.Windows.Forms.Label lblSteps;
        private NeonTextBox txtSteps;
        private System.Windows.Forms.Label lblDistance;
        private NeonTextBox txtDistance;
        private System.Windows.Forms.Label lblTime;
        private NeonTextBox txtTime;
        private GlowButton btnCalculate;
    }
}