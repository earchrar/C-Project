using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    partial class ReportsForm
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
        public ReportsForm() : this(0, "User")
        {
        }

        #region Windows Form Designer generated code

        // Layout grid (Dashboard နဲ့ တူတူ - 1550 x 950 @120 DPI)
        //   Form        1550 x 950   (outer margin 45)
        //   Main panel  x45 y45  1460 x 860   (inner padding 50, content width 1360)
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.pnlMain = new FitnessTrackerAssignment.GlassPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.mainDivider = new System.Windows.Forms.Panel();
            this.lblFilter = new System.Windows.Forms.Label();
            this.cboActivity = new System.Windows.Forms.ComboBox();
            this.btnShow = new FitnessTrackerAssignment.NeonButton();
            this.lblChart = new System.Windows.Forms.Label();
            this.chart = new FitnessTrackerAssignment.BarChartPanel();
            this.lblRecords = new System.Windows.Forms.Label();
            this.dgvRecords = new System.Windows.Forms.DataGridView();
            this.colRid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAccountId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCalBurned = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnBack = new FitnessTrackerAssignment.NeonButton();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.Transparent;
            this.pnlMain.Controls.Add(this.lblTitle);
            this.pnlMain.Controls.Add(this.lblSubtitle);
            this.pnlMain.Controls.Add(this.mainDivider);
            this.pnlMain.Controls.Add(this.lblFilter);
            this.pnlMain.Controls.Add(this.cboActivity);
            this.pnlMain.Controls.Add(this.btnShow);
            this.pnlMain.Controls.Add(this.lblChart);
            this.pnlMain.Controls.Add(this.chart);
            this.pnlMain.Controls.Add(this.lblRecords);
            this.pnlMain.Controls.Add(this.dgvRecords);
            this.pnlMain.Controls.Add(this.lblTotal);
            this.pnlMain.Controls.Add(this.btnBack);
            this.pnlMain.Location = new System.Drawing.Point(45, 45);
            this.pnlMain.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1460, 860);
            this.pnlMain.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Courier New", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(50, 30);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(900, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Activity Reports & Analytics";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.UseMnemonic = false;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Courier New", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(174)))), ((int)(((byte)(200)))));
            this.lblSubtitle.Location = new System.Drawing.Point(50, 84);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(900, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Review calories burned and your recorded activities";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSubtitle.UseMnemonic = false;
            // 
            // mainDivider
            // 
            this.mainDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(115)))));
            this.mainDivider.Location = new System.Drawing.Point(50, 125);
            this.mainDivider.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.mainDivider.Name = "mainDivider";
            this.mainDivider.Size = new System.Drawing.Size(1360, 1);
            this.mainDivider.TabIndex = 2;
            // 
            // lblFilter
            // 
            this.lblFilter.BackColor = System.Drawing.Color.Transparent;
            this.lblFilter.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.lblFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(93)))), ((int)(((byte)(255)))));
            this.lblFilter.Location = new System.Drawing.Point(50, 150);
            this.lblFilter.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(290, 40);
            this.lblFilter.TabIndex = 3;
            this.lblFilter.Text = "FILTER BY ACTIVITY";
            this.lblFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFilter.UseMnemonic = false;
            // 
            // cboActivity
            // 
            this.cboActivity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(66)))));
            this.cboActivity.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cboActivity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboActivity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboActivity.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold);
            this.cboActivity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.cboActivity.FormattingEnabled = true;
            this.cboActivity.Items.AddRange(new object[] {
            "All Activities",
            "Walking",
            "Swimming",
            "Cycling",
            "Jumping",
            "Yoga",
            "Badminton"});
            this.cboActivity.Location = new System.Drawing.Point(345, 152);
            this.cboActivity.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboActivity.Name = "cboActivity";
            this.cboActivity.Size = new System.Drawing.Size(400, 36);
            this.cboActivity.TabIndex = 4;
            // 
            // btnShow
            // 
            this.btnShow.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.btnShow.BackColor = System.Drawing.Color.Transparent;
            this.btnShow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShow.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Bold);
            this.btnShow.Location = new System.Drawing.Point(775, 145);
            this.btnShow.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(170, 50);
            this.btnShow.TabIndex = 5;
            this.btnShow.Text = "Show";
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // lblChart
            // 
            this.lblChart.BackColor = System.Drawing.Color.Transparent;
            this.lblChart.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.lblChart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(64)))), ((int)(((byte)(160)))));
            this.lblChart.Location = new System.Drawing.Point(50, 215);
            this.lblChart.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChart.Name = "lblChart";
            this.lblChart.Size = new System.Drawing.Size(900, 30);
            this.lblChart.TabIndex = 6;
            this.lblChart.Text = "📊 CALORIES BURNED BY ACTIVITY";
            this.lblChart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblChart.UseMnemonic = false;
            // 
            // chart
            // 
            this.chart.BackColor = System.Drawing.Color.Transparent;
            this.chart.Location = new System.Drawing.Point(50, 252);
            this.chart.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chart.Name = "chart";
            this.chart.Size = new System.Drawing.Size(1360, 255);
            this.chart.TabIndex = 7;
            this.chart.TabStop = false;
            // 
            // lblRecords
            // 
            this.lblRecords.BackColor = System.Drawing.Color.Transparent;
            this.lblRecords.Font = new System.Drawing.Font("Courier New", 11F, System.Drawing.FontStyle.Bold);
            this.lblRecords.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.lblRecords.Location = new System.Drawing.Point(50, 525);
            this.lblRecords.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecords.Name = "lblRecords";
            this.lblRecords.Size = new System.Drawing.Size(900, 30);
            this.lblRecords.TabIndex = 8;
            this.lblRecords.Text = "📋 DETAILED ACTIVITY RECORDS";
            this.lblRecords.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRecords.UseMnemonic = false;
            // 
            // dgvRecords
            // 
            this.dgvRecords.AllowUserToAddRows = false;
            this.dgvRecords.AllowUserToDeleteRows = false;
            this.dgvRecords.AllowUserToResizeRows = false;
            this.dgvRecords.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecords.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(48)))));
            this.dgvRecords.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecords.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRecords.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(46)))), ((int)(((byte)(84)))));
            headerStyle.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(46)))), ((int)(((byte)(84)))));
            headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvRecords.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvRecords.ColumnHeadersHeight = 40;
            this.dgvRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRecords.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRid,
            this.colAccountId,
            this.colActName,
            this.colActDate,
            this.colDuration,
            this.colCalBurned});
            cellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(48)))));
            cellStyle.Font = new System.Drawing.Font("Courier New", 10F);
            cellStyle.ForeColor = System.Drawing.Color.White;
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(93)))), ((int)(((byte)(255)))));
            cellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvRecords.DefaultCellStyle = cellStyle;
            altStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(36)))), ((int)(((byte)(66)))));
            this.dgvRecords.AlternatingRowsDefaultCellStyle = altStyle;
            this.dgvRecords.EnableHeadersVisualStyles = false;
            this.dgvRecords.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(80)))), ((int)(((byte)(115)))));
            this.dgvRecords.Location = new System.Drawing.Point(50, 562);
            this.dgvRecords.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvRecords.MultiSelect = false;
            this.dgvRecords.Name = "dgvRecords";
            this.dgvRecords.ReadOnly = true;
            this.dgvRecords.RowHeadersVisible = false;
            this.dgvRecords.RowTemplate.Height = 32;
            this.dgvRecords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecords.Size = new System.Drawing.Size(1360, 205);
            this.dgvRecords.TabIndex = 9;
            // 
            // colRid
            // 
            this.colRid.DataPropertyName = "activity_id";
            this.colRid.FillWeight = 12F;
            this.colRid.HeaderText = "activity_id";
            this.colRid.Name = "colRid";
            this.colRid.ReadOnly = true;
            // 
            // colAccountId
            // 
            this.colAccountId.DataPropertyName = "user_id";
            this.colAccountId.FillWeight = 12F;
            this.colAccountId.HeaderText = "user_id";
            this.colAccountId.Name = "colAccountId";
            this.colAccountId.ReadOnly = true;
            // 
            // colActName
            // 
            this.colActName.DataPropertyName = "activity_type";
            this.colActName.FillWeight = 20F;
            this.colActName.HeaderText = "activity_type";
            this.colActName.Name = "colActName";
            this.colActName.ReadOnly = true;
            // 
            // colActDate
            // 
            this.colActDate.DataPropertyName = "activity_date";
            this.colActDate.FillWeight = 20F;
            this.colActDate.HeaderText = "activity_date";
            this.colActDate.Name = "colActDate";
            this.colActDate.ReadOnly = true;
            // 
            // colDuration
            // 
            this.colDuration.DataPropertyName = "duration_minutes";
            this.colDuration.FillWeight = 20F;
            this.colDuration.HeaderText = "duration_minutes";
            this.colDuration.Name = "colDuration";
            this.colDuration.ReadOnly = true;
            // 
            // colCalBurned
            // 
            this.colCalBurned.DataPropertyName = "calburned";
            this.colCalBurned.FillWeight = 16F;
            this.colCalBurned.HeaderText = "calburned";
            this.colCalBurned.Name = "colCalBurned";
            this.colCalBurned.ReadOnly = true;
            // 
            // lblTotal
            // 
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(174)))), ((int)(((byte)(200)))));
            this.lblTotal.Location = new System.Drawing.Point(50, 790);
            this.lblTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(800, 36);
            this.lblTotal.TabIndex = 10;
            this.lblTotal.Text = "Records: 0   |   Total: 0 kcal";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTotal.UseMnemonic = false;
            // 
            // btnBack
            // 
            this.btnBack.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(64)))), ((int)(((byte)(160)))));
            this.btnBack.BackColor = System.Drawing.Color.Transparent;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.Font = new System.Drawing.Font("Courier New", 10F, System.Drawing.FontStyle.Bold);
            this.btnBack.Location = new System.Drawing.Point(1160, 783);
            this.btnBack.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(250, 52);
            this.btnBack.TabIndex = 11;
            this.btnBack.Text = "Back to Dashboard";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackgroundImage = global::FitnessTrackerAssignment.Properties.Resources.background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1550, 950);
            this.Controls.Add(this.pnlMain);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fitness Tracker - Activity Reports & Analytics";
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            this.pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).EndInit();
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

        private GlassPanel pnlMain;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel mainDivider;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cboActivity;
        private NeonButton btnShow;
        private System.Windows.Forms.Label lblChart;
        private BarChartPanel chart;
        private System.Windows.Forms.Label lblRecords;
        private System.Windows.Forms.DataGridView dgvRecords;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAccountId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDuration;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCalBurned;
        private System.Windows.Forms.Label lblTotal;
        private NeonButton btnBack;
    }
}