using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    partial class YogaForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblIcon;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        // Design size: 775 x 600 (same as WalkingForm)
        private void InitializeComponent()
        {
            this.pnlContent = new FitnessTrackerAssignment.GlassPanel();
            this.lblActivity = new System.Windows.Forms.Label();
            this.lblIcon = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.lblPoses = new System.Windows.Forms.Label();
            this.txtPoses = new FitnessTrackerAssignment.NeonTextBox();
            this.lblDifficulty = new System.Windows.Forms.Label();
            this.cmbDifficulty = new System.Windows.Forms.ComboBox();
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
            this.pnlContent.Controls.Add(this.lblPoses);
            this.pnlContent.Controls.Add(this.txtPoses);
            this.pnlContent.Controls.Add(this.lblDifficulty);
            this.pnlContent.Controls.Add(this.cmbDifficulty);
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
            this.lblActivity.ForeColor = System.Drawing.Color.FromArgb(0, 229, 255);
            this.lblActivity.Location = new System.Drawing.Point(99, 22);
            this.lblActivity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblActivity.Name = "lblActivity";
            this.lblActivity.Size = new System.Drawing.Size(154, 38);
            this.lblActivity.TabIndex = 0;
            this.lblActivity.Text = "YOGA";
            // 
            // lblIcon
            // 
            this.lblIcon.BackColor = System.Drawing.Color.Transparent;
            this.lblIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 28F);
            this.lblIcon.ForeColor = System.Drawing.Color.FromArgb(0, 229, 255);
            this.lblIcon.Location = new System.Drawing.Point(34, 13);
            this.lblIcon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIcon.Name = "lblIcon";
            this.lblIcon.Size = new System.Drawing.Size(80, 75);
            this.lblIcon.TabIndex = 11;
            this.lblIcon.Text = "\U0001F9D8";
            this.lblIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Courier New", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(150, 164, 195);
            this.lblSubtitle.Location = new System.Drawing.Point(111, 60);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(325, 22);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Log your session & calculate calories";
            // 
            // dtpDate
            // 
            this.dtpDate.CalendarForeColor = System.Drawing.Color.White;
            this.dtpDate.CalendarMonthBackground = System.Drawing.Color.FromArgb(30, 36, 66);
            this.dtpDate.CalendarTitleBackColor = System.Drawing.Color.FromArgb(155, 93, 255);
            this.dtpDate.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dtpDate.CalendarTrailingForeColor = System.Drawing.Color.FromArgb(120, 134, 165);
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
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(70, 80, 125);
            this.pnlDivider.Location = new System.Drawing.Point(40, 112);
            this.pnlDivider.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(595, 1);
            this.pnlDivider.TabIndex = 3;
            // 
            // lblPoses
            // 
            this.lblPoses.BackColor = System.Drawing.Color.Transparent;
            this.lblPoses.Font = new System.Drawing.Font("Courier New", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPoses.ForeColor = System.Drawing.Color.FromArgb(180, 192, 216);
            this.lblPoses.Location = new System.Drawing.Point(42, 132);
            this.lblPoses.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPoses.Name = "lblPoses";
            this.lblPoses.Size = new System.Drawing.Size(375, 22);
            this.lblPoses.TabIndex = 4;
            this.lblPoses.Text = "POSE COUNT *";
            // 
            // txtPoses
            // 
            this.txtPoses.BackColor = System.Drawing.Color.Transparent;
            this.txtPoses.CornerRadius = 10;
            this.txtPoses.Location = new System.Drawing.Point(40, 160);
            this.txtPoses.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtPoses.Name = "txtPoses";
            this.txtPoses.Placeholder = "Enter pose count (e.g., 12)";
            this.txtPoses.Size = new System.Drawing.Size(595, 55);
            this.txtPoses.TabIndex = 5;
            // 
            // lblDifficulty
            // 
            this.lblDifficulty.BackColor = System.Drawing.Color.Transparent;
            this.lblDifficulty.Font = new System.Drawing.Font("Courier New", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDifficulty.ForeColor = System.Drawing.Color.FromArgb(180, 192, 216);
            this.lblDifficulty.Location = new System.Drawing.Point(42, 232);
            this.lblDifficulty.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDifficulty.Name = "lblDifficulty";
            this.lblDifficulty.Size = new System.Drawing.Size(375, 22);
            this.lblDifficulty.TabIndex = 6;
            this.lblDifficulty.Text = "DIFFICULTY LEVEL *";
            // 
            // cmbDifficulty
            // 
            this.cmbDifficulty.BackColor = System.Drawing.Color.FromArgb(30, 36, 66);
            this.cmbDifficulty.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDifficulty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDifficulty.Font = new System.Drawing.Font("Courier New", 12F);
            this.cmbDifficulty.ForeColor = System.Drawing.Color.White;
            this.cmbDifficulty.FormattingEnabled = true;
            this.cmbDifficulty.Items.AddRange(new object[] {
            "Beginner",
            "Advanced"});
            this.cmbDifficulty.Location = new System.Drawing.Point(50, 272);
            this.cmbDifficulty.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbDifficulty.Name = "cmbDifficulty";
            this.cmbDifficulty.Size = new System.Drawing.Size(575, 31);
            this.cmbDifficulty.TabIndex = 7;
            // 
            // lblTime
            // 
            this.lblTime.BackColor = System.Drawing.Color.Transparent;
            this.lblTime.Font = new System.Drawing.Font("Courier New", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(180, 192, 216);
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
            this.btnCalculate.Location = new System.Drawing.Point(35, 442);
            this.btnCalculate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(605, 70);
            this.btnCalculate.TabIndex = 10;
            this.btnCalculate.Text = "CALCULATE CALORIES";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // YogaForm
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
            this.Name = "YogaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fitness Tracker - Yoga";
            this.Load += new System.EventHandler(this.YogaForm_Load);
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
        private System.Windows.Forms.Label lblPoses;
        private NeonTextBox txtPoses;
        private System.Windows.Forms.Label lblDifficulty;
        private System.Windows.Forms.ComboBox cmbDifficulty;
        private System.Windows.Forms.Label lblTime;
        private NeonTextBox txtTime;
        private GlowButton btnCalculate;
    }
}