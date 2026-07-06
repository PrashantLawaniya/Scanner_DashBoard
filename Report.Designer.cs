namespace ScannerDashBoard
{
    partial class Report
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Report));
            lblTitle = new Label();
            dataGridViewReport = new DataGridView();
            panelTop = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            label2 = new Label();
            btnShiftSearch = new Button();
            cmbShift = new ComboBox();
            lblShift = new Label();
            btnDateFilter = new Button();
            dtpTo = new DateTimePicker();
            dtpFrom = new DateTimePicker();
            btnSearch = new Button();
            txtSearchBarcode = new TextBox();
            lblSearch = new Label();
            panelBottom = new Panel();
            btnExportCSV = new Button();
            lblTotalRecords = new Label();
            btnClose = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReport).BeginInit();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelBottom.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BorderStyle = BorderStyle.Fixed3D;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(390, 59);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(273, 34);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "PRODUCTION REPORT";
            // 
            // dataGridViewReport
            // 
            dataGridViewReport.AllowUserToAddRows = false;
            dataGridViewReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewReport.Location = new Point(0, 205);
            dataGridViewReport.Name = "dataGridViewReport";
            dataGridViewReport.ReadOnly = true;
            dataGridViewReport.RowHeadersVisible = false;
            dataGridViewReport.Size = new Size(1101, 157);
            dataGridViewReport.TabIndex = 1;
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.SkyBlue;
            panelTop.Controls.Add(label1);
            panelTop.Controls.Add(pictureBox1);
            panelTop.Controls.Add(label3);
            panelTop.Controls.Add(label2);
            panelTop.Controls.Add(btnShiftSearch);
            panelTop.Controls.Add(cmbShift);
            panelTop.Controls.Add(lblShift);
            panelTop.Controls.Add(btnDateFilter);
            panelTop.Controls.Add(dtpTo);
            panelTop.Controls.Add(dtpFrom);
            panelTop.Controls.Add(btnSearch);
            panelTop.Controls.Add(txtSearchBarcode);
            panelTop.Controls.Add(lblSearch);
            panelTop.Controls.Add(lblTitle);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1101, 209);
            panelTop.TabIndex = 2;
            panelTop.Paint += panelTop_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.GhostWhite;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(273, 9);
            label1.Name = "label1";
            label1.Size = new Size(609, 39);
            label1.TabIndex = 11;
            label1.Text = "EMTEX INDUSTRIAL SOLUTIONS PRIVATE LIMITED";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(132, 84);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(643, 118);
            label3.Name = "label3";
            label3.Size = new Size(20, 15);
            label3.TabIndex = 9;
            label3.Text = "To";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(421, 121);
            label2.Name = "label2";
            label2.Size = new Size(35, 15);
            label2.TabIndex = 8;
            label2.Text = "From";
            // 
            // btnShiftSearch
            // 
            btnShiftSearch.Location = new Point(273, 162);
            btnShiftSearch.Name = "btnShiftSearch";
            btnShiftSearch.Size = new Size(65, 23);
            btnShiftSearch.TabIndex = 7;
            btnShiftSearch.Text = " Search Shift";
            btnShiftSearch.UseVisualStyleBackColor = true;
            btnShiftSearch.Click += btnShiftSearch_Click;
            // 
            // cmbShift
            // 
            cmbShift.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbShift.FormattingEnabled = true;
            cmbShift.Location = new Point(161, 162);
            cmbShift.Name = "cmbShift";
            cmbShift.Size = new Size(100, 23);
            cmbShift.TabIndex = 4;
            // 
            // lblShift
            // 
            lblShift.AutoSize = true;
            lblShift.Font = new Font("Segoe UI", 10F);
            lblShift.Location = new Point(108, 162);
            lblShift.Name = "lblShift";
            lblShift.Size = new Size(36, 19);
            lblShift.TabIndex = 6;
            lblShift.Text = "Shift";
            // 
            // btnDateFilter
            // 
            btnDateFilter.Location = new Point(875, 117);
            btnDateFilter.Name = "btnDateFilter";
            btnDateFilter.Size = new Size(75, 23);
            btnDateFilter.TabIndex = 5;
            btnDateFilter.Text = "Filter Date";
            btnDateFilter.UseVisualStyleBackColor = true;
            btnDateFilter.Click += btnDateFilter_Click;
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(669, 116);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(200, 23);
            dtpTo.TabIndex = 5;
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(462, 116);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(175, 23);
            dtpFrom.TabIndex = 4;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(273, 118);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(78, 23);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearchBarcode
            // 
            txtSearchBarcode.Location = new Point(161, 118);
            txtSearchBarcode.Name = "txtSearchBarcode";
            txtSearchBarcode.Size = new Size(100, 23);
            txtSearchBarcode.TabIndex = 2;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(67, 121);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(88, 15);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Search Barcode";
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(btnExportCSV);
            panelBottom.Controls.Add(lblTotalRecords);
            panelBottom.Controls.Add(btnClose);
            panelBottom.Controls.Add(btnRefresh);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 360);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(1101, 90);
            panelBottom.TabIndex = 3;
            // 
            // btnExportCSV
            // 
            btnExportCSV.Location = new Point(513, 42);
            btnExportCSV.Name = "btnExportCSV";
            btnExportCSV.Size = new Size(88, 48);
            btnExportCSV.TabIndex = 6;
            btnExportCSV.Text = "Export CSV";
            btnExportCSV.UseVisualStyleBackColor = true;
            btnExportCSV.Click += btnExportCSV_Click;
            // 
            // lblTotalRecords
            // 
            lblTotalRecords.AutoSize = true;
            lblTotalRecords.BorderStyle = BorderStyle.Fixed3D;
            lblTotalRecords.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalRecords.Location = new Point(43, 5);
            lblTotalRecords.Name = "lblTotalRecords";
            lblTotalRecords.Size = new Size(112, 19);
            lblTotalRecords.TabIndex = 4;
            lblTotalRecords.Text = "Total Records : 0";
            // 
            // btnClose
            // 
            btnClose.Location = new Point(986, 42);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(103, 48);
            btnClose.TabIndex = 4;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(43, 42);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(101, 48);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click_1;
            // 
            // Report
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1101, 450);
            Controls.Add(panelBottom);
            Controls.Add(panelTop);
            Controls.Add(dataGridViewReport);
            Name = "Report";
            StartPosition = FormStartPosition.Manual;
            Text = "Production Report";
            Load += Report_Load;
            Click += Report_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewReport).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private DataGridView dataGridViewReport;
        private Panel panelTop;
        private Panel panelBottom;
        private Button btnSearch;
        private Button btnClose;
        private Button btnRefresh;
        private TextBox txtSearchBarcode;
        private Label lblSearch;
        private Label lblTotalRecords;
        private DateTimePicker dtpTo;
        private DateTimePicker dtpFrom;
        private Button btnDateFilter;
        private Label label1;
        private ComboBox cmbShift;
        private Label lblShift;
        private Button btnShiftSearch;
        private Button btnExportCSV;
        private Label label3;
        private Label label2;
        private PictureBox pictureBox1;
    }
}