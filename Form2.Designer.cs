namespace ScannerDashBoard
{
    partial class Form2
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            panelHeader = new Panel();
            label6 = new Label();
            pictureBox1 = new PictureBox();
            btnReport = new Button();
            button1 = new Button();
            label1 = new Label();
            panelLeft = new Panel();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            lblSerial = new Label();
            lblHead = new Label();
            lblStation = new Label();
            lblModel = new Label();
            btnAddScan = new Button();
            txtBarcode = new TextBox();
            cmbPartNo = new ComboBox();
            panelGrid = new Panel();
            panelGrid1 = new Panel();
            groupBox2 = new GroupBox();
            txtHead2Barcode = new TextBox();
            groupBox1 = new GroupBox();
            txtHead1Barcode = new TextBox();
            btnPLCDisconnect = new Button();
            btnPLCConnect = new Button();
            lblMachineStatus = new Label();
            lblMachine = new Label();
            lblScanner2Status = new Label();
            lblScanner2 = new Label();
            lblScanner1Status = new Label();
            lblScanner1 = new Label();
            lblPLCStatus = new Label();
            lblPLC = new Label();
            btnExport = new Button();
            lblTime = new Label();
            lblDate = new Label();
            dgvScans = new DataGridView();
            panel1 = new Panel();
            timer1 = new System.Windows.Forms.Timer(components);
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelLeft.SuspendLayout();
            panelGrid1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvScans).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.LightSteelBlue;
            panelHeader.Controls.Add(label6);
            panelHeader.Controls.Add(pictureBox1);
            panelHeader.Controls.Add(btnReport);
            panelHeader.Controls.Add(button1);
            panelHeader.Controls.Add(label1);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1370, 124);
            panelHeader.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.GhostWhite;
            label6.BorderStyle = BorderStyle.Fixed3D;
            label6.Font = new Font("Segoe UI", 20F);
            label6.Location = new Point(305, 5);
            label6.Name = "label6";
            label6.Size = new Size(609, 39);
            label6.TabIndex = 4;
            label6.Text = "EMTEX INDUSTRIAL SOLUTIONS PRIVATE LIMITED";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(138, 104);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // btnReport
            // 
            btnReport.Location = new Point(975, 5);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(116, 46);
            btnReport.TabIndex = 2;
            btnReport.Text = "Reports";
            btnReport.UseVisualStyleBackColor = true;
            btnReport.Click += btnReport_Click_1;
            // 
            // button1
            // 
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.BackgroundImageLayout = ImageLayout.None;
            button1.Font = new Font("Segoe UI", 20F);
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(1149, 5);
            button1.Name = "button1";
            button1.Size = new Size(151, 55);
            button1.TabIndex = 1;
            button1.Text = "Logout";
            button1.TextAlign = ContentAlignment.MiddleRight;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(430, 61);
            label1.Name = "label1";
            label1.Size = new Size(341, 42);
            label1.TabIndex = 1;
            label1.Text = "SCANNER DASHBOARD";
            label1.Click += label1_Click;
            // 
            // panelLeft
            // 
            panelLeft.BackColor = SystemColors.MenuHighlight;
            panelLeft.Controls.Add(label5);
            panelLeft.Controls.Add(label4);
            panelLeft.Controls.Add(label3);
            panelLeft.Controls.Add(label2);
            panelLeft.Controls.Add(lblSerial);
            panelLeft.Controls.Add(lblHead);
            panelLeft.Controls.Add(lblStation);
            panelLeft.Controls.Add(lblModel);
            panelLeft.Controls.Add(btnAddScan);
            panelLeft.Controls.Add(txtBarcode);
            panelLeft.Controls.Add(cmbPartNo);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panelLeft.Location = new Point(0, 124);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(339, 394);
            panelLeft.TabIndex = 1;
            panelLeft.Paint += panelLeft_Paint;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 230);
            label5.Name = "label5";
            label5.Size = new Size(82, 28);
            label5.TabIndex = 11;
            label5.Text = "Serial  :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 181);
            label4.Name = "label4";
            label4.Size = new Size(78, 28);
            label4.TabIndex = 10;
            label4.Text = "Head  :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 138);
            label3.Name = "label3";
            label3.Size = new Size(91, 28);
            label3.TabIndex = 9;
            label3.Text = "Station :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 92);
            label2.Name = "label2";
            label2.Size = new Size(113, 28);
            label2.TabIndex = 8;
            label2.Text = "Model no :";
            // 
            // lblSerial
            // 
            lblSerial.AutoSize = true;
            lblSerial.Location = new Point(152, 230);
            lblSerial.Name = "lblSerial";
            lblSerial.Size = new Size(98, 28);
            lblSerial.TabIndex = 7;
            lblSerial.Text = "Serial : --";
            // 
            // lblHead
            // 
            lblHead.AutoSize = true;
            lblHead.Location = new Point(152, 181);
            lblHead.Name = "lblHead";
            lblHead.Size = new Size(94, 28);
            lblHead.TabIndex = 6;
            lblHead.Text = "Head : --";
            // 
            // lblStation
            // 
            lblStation.AutoSize = true;
            lblStation.Location = new Point(152, 138);
            lblStation.Name = "lblStation";
            lblStation.Size = new Size(113, 28);
            lblStation.TabIndex = 5;
            lblStation.Text = "Station : --";
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Location = new Point(152, 92);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(105, 28);
            lblModel.TabIndex = 4;
            lblModel.Text = "Model : --";
            // 
            // btnAddScan
            // 
            btnAddScan.Location = new Point(54, 372);
            btnAddScan.Name = "btnAddScan";
            btnAddScan.Size = new Size(192, 42);
            btnAddScan.TabIndex = 3;
            btnAddScan.Text = "Generate Barcode";
            btnAddScan.UseVisualStyleBackColor = true;
            btnAddScan.Click += btnAddScan_Click;
            // 
            // txtBarcode
            // 
            txtBarcode.Font = new Font("Segoe UI", 15F);
            txtBarcode.Location = new Point(12, 300);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(296, 34);
            txtBarcode.TabIndex = 3;
            txtBarcode.TextChanged += txtBarcode_TextChanged;
            // 
            // cmbPartNo
            // 
            cmbPartNo.AutoCompleteSource = AutoCompleteSource.RecentlyUsedList;
            cmbPartNo.Font = new Font("Segoe UI", 15F);
            cmbPartNo.FormattingEnabled = true;
            cmbPartNo.Location = new Point(12, 29);
            cmbPartNo.Name = "cmbPartNo";
            cmbPartNo.Size = new Size(296, 36);
            cmbPartNo.TabIndex = 3;
            cmbPartNo.Text = "Part Number";
            cmbPartNo.SelectedIndexChanged += cmbPartNo_SelectedIndexChanged;
            // 
            // panelGrid
            // 
            panelGrid.Dock = DockStyle.Right;
            panelGrid.Location = new Point(1370, 124);
            panelGrid.Name = "panelGrid";
            panelGrid.Size = new Size(0, 394);
            panelGrid.TabIndex = 2;
            panelGrid.Paint += panelGrid_Paint;
            // 
            // panelGrid1
            // 
            panelGrid1.Controls.Add(groupBox2);
            panelGrid1.Controls.Add(groupBox1);
            panelGrid1.Controls.Add(btnPLCDisconnect);
            panelGrid1.Controls.Add(btnPLCConnect);
            panelGrid1.Controls.Add(lblMachineStatus);
            panelGrid1.Controls.Add(lblMachine);
            panelGrid1.Controls.Add(lblScanner2Status);
            panelGrid1.Controls.Add(lblScanner2);
            panelGrid1.Controls.Add(lblScanner1Status);
            panelGrid1.Controls.Add(lblScanner1);
            panelGrid1.Controls.Add(lblPLCStatus);
            panelGrid1.Controls.Add(lblPLC);
            panelGrid1.Location = new Point(339, 124);
            panelGrid1.Name = "panelGrid1";
            panelGrid1.Size = new Size(560, 258);
            panelGrid1.TabIndex = 3;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtHead2Barcode);
            groupBox2.Location = new Point(265, 169);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(210, 72);
            groupBox2.TabIndex = 11;
            groupBox2.TabStop = false;
            groupBox2.Text = "Laser Head 2";
            // 
            // txtHead2Barcode
            // 
            txtHead2Barcode.Location = new Point(6, 33);
            txtHead2Barcode.Name = "txtHead2Barcode";
            txtHead2Barcode.ReadOnly = true;
            txtHead2Barcode.Size = new Size(204, 23);
            txtHead2Barcode.TabIndex = 0;
            txtHead2Barcode.Text = "txtHead2";
            txtHead2Barcode.TextAlign = HorizontalAlignment.Center;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtHead1Barcode);
            groupBox1.Location = new Point(265, 29);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(211, 71);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Laser Head 1";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // txtHead1Barcode
            // 
            txtHead1Barcode.Location = new Point(6, 31);
            txtHead1Barcode.Name = "txtHead1Barcode";
            txtHead1Barcode.ReadOnly = true;
            txtHead1Barcode.Size = new Size(204, 23);
            txtHead1Barcode.TabIndex = 0;
            txtHead1Barcode.Text = "txtHead1";
            txtHead1Barcode.TextAlign = HorizontalAlignment.Center;
            // 
            // btnPLCDisconnect
            // 
            btnPLCDisconnect.Location = new Point(57, 230);
            btnPLCDisconnect.Name = "btnPLCDisconnect";
            btnPLCDisconnect.Size = new Size(112, 23);
            btnPLCDisconnect.TabIndex = 9;
            btnPLCDisconnect.Text = "Disconnect PLC";
            btnPLCDisconnect.UseVisualStyleBackColor = true;
            btnPLCDisconnect.Click += btnPLCDisconnect_Click;
            // 
            // btnPLCConnect
            // 
            btnPLCConnect.Location = new Point(57, 201);
            btnPLCConnect.Name = "btnPLCConnect";
            btnPLCConnect.Size = new Size(113, 23);
            btnPLCConnect.TabIndex = 8;
            btnPLCConnect.Text = "Connect PLC";
            btnPLCConnect.UseVisualStyleBackColor = true;
            btnPLCConnect.Click += btnPLCConnect_Click;
            // 
            // lblMachineStatus
            // 
            lblMachineStatus.AutoSize = true;
            lblMachineStatus.BackColor = Color.Green;
            lblMachineStatus.Location = new Point(109, 162);
            lblMachineStatus.Name = "lblMachineStatus";
            lblMachineStatus.Size = new Size(39, 15);
            lblMachineStatus.TabIndex = 7;
            lblMachineStatus.Text = "Ready";
            // 
            // lblMachine
            // 
            lblMachine.AutoSize = true;
            lblMachine.Location = new Point(14, 162);
            lblMachine.Name = "lblMachine";
            lblMachine.Size = new Size(53, 15);
            lblMachine.TabIndex = 6;
            lblMachine.Text = "Machine";
            // 
            // lblScanner2Status
            // 
            lblScanner2Status.AutoSize = true;
            lblScanner2Status.BackColor = Color.Red;
            lblScanner2Status.Location = new Point(91, 105);
            lblScanner2Status.Name = "lblScanner2Status";
            lblScanner2Status.Size = new Size(79, 15);
            lblScanner2Status.TabIndex = 5;
            lblScanner2Status.Text = "Disconnected";
            // 
            // lblScanner2
            // 
            lblScanner2.AutoSize = true;
            lblScanner2.Location = new Point(14, 110);
            lblScanner2.Name = "lblScanner2";
            lblScanner2.Size = new Size(58, 15);
            lblScanner2.TabIndex = 4;
            lblScanner2.Text = "Scanner 2";
            // 
            // lblScanner1Status
            // 
            lblScanner1Status.AutoSize = true;
            lblScanner1Status.BackColor = Color.Red;
            lblScanner1Status.Location = new Point(91, 60);
            lblScanner1Status.Name = "lblScanner1Status";
            lblScanner1Status.Size = new Size(79, 15);
            lblScanner1Status.TabIndex = 3;
            lblScanner1Status.Text = "Disconnected";
            // 
            // lblScanner1
            // 
            lblScanner1.AutoSize = true;
            lblScanner1.Location = new Point(14, 60);
            lblScanner1.Name = "lblScanner1";
            lblScanner1.Size = new Size(58, 15);
            lblScanner1.TabIndex = 2;
            lblScanner1.Text = "Scanner 1";
            // 
            // lblPLCStatus
            // 
            lblPLCStatus.AutoSize = true;
            lblPLCStatus.BackColor = Color.White;
            lblPLCStatus.ForeColor = Color.Red;
            lblPLCStatus.Location = new Point(91, 17);
            lblPLCStatus.Name = "lblPLCStatus";
            lblPLCStatus.Size = new Size(79, 15);
            lblPLCStatus.TabIndex = 1;
            lblPLCStatus.Text = "Disconnected";
            // 
            // lblPLC
            // 
            lblPLC.AutoSize = true;
            lblPLC.Location = new Point(19, 17);
            lblPLC.Name = "lblPLC";
            lblPLC.Size = new Size(28, 15);
            lblPLC.TabIndex = 0;
            lblPLC.Text = "PLC";
            // 
            // btnExport
            // 
            btnExport.BackColor = SystemColors.WindowFrame;
            btnExport.BackgroundImage = (Image)resources.GetObject("btnExport.BackgroundImage");
            btnExport.BackgroundImageLayout = ImageLayout.None;
            btnExport.ImageAlign = ContentAlignment.MiddleLeft;
            btnExport.Location = new Point(1160, 162);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(100, 59);
            btnExport.TabIndex = 0;
            btnExport.Text = "Excel";
            btnExport.TextAlign = ContentAlignment.MiddleRight;
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 18F);
            lblTime.Location = new Point(962, 261);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(67, 32);
            lblTime.TabIndex = 2;
            lblTime.Text = "Time";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 18F);
            lblDate.Location = new Point(965, 153);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(64, 32);
            lblDate.TabIndex = 1;
            lblDate.Text = "Date";
            // 
            // dgvScans
            // 
            dgvScans.AllowUserToAddRows = false;
            dgvScans.AllowUserToDeleteRows = false;
            dgvScans.AllowUserToResizeColumns = false;
            dgvScans.AllowUserToResizeRows = false;
            dgvScans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvScans.Location = new Point(0, 0);
            dgvScans.Name = "dgvScans";
            dgvScans.Size = new Size(1084, 175);
            dgvScans.TabIndex = 1;
            dgvScans.CellContentClick += dgvScans_CellContentClick;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.InactiveCaption;
            panel1.Controls.Add(dgvScans);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(339, 383);
            panel1.Name = "panel1";
            panel1.Size = new Size(1031, 135);
            panel1.TabIndex = 4;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1370, 518);
            Controls.Add(panel1);
            Controls.Add(panelGrid1);
            Controls.Add(panelGrid);
            Controls.Add(btnExport);
            Controls.Add(panelLeft);
            Controls.Add(lblTime);
            Controls.Add(panelHeader);
            Controls.Add(lblDate);
            Name = "Form2";
            StartPosition = FormStartPosition.Manual;
            Text = "Form2";
            Load += Form2_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            panelGrid1.ResumeLayout(false);
            panelGrid1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvScans).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelHeader;
        private Button button1;
        private Label label1;
        private Panel panelLeft;
        private Panel panelGrid;
        private Panel panelGrid1;
        private Button btnExport;
        private Panel panel1;
        private System.Windows.Forms.Timer timer1;
        private DataGridView dgvScans;
        private Label lblTime;
        private Label lblDate;
        private TextBox txtBarcode;
        private ComboBox cmbPartNo;
        private Button btnAddScan;
        private TextBox txtHead1Barcode;
        private Button btnReport;
        private Label lblPLC;
        private Label lblMachineStatus;
        private Label lblMachine;
        private Label lblScanner2Status;
        private Label lblScanner2;
        private Label lblScanner1Status;
        private Label lblScanner1;
        private Label lblPLCStatus;
        private Button btnPLCConnect;
        private Button btnPLCDisconnect;
        private Label lblSerial;
        private Label lblHead;
        private Label lblStation;
        private Label lblModel;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label5;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private TextBox txtHead2Barcode;
        private PictureBox pictureBox1;
        private Label label6;
    }
}