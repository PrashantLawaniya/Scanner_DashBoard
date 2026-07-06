using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.IO.Ports;
using Microsoft.Data.SqlClient;


namespace ScannerDashBoard
{
    public partial class Form2 : Form
    {
        private TcpClient? client;
        private NetworkStream? stream;

        private SerialPort plcPort = new SerialPort();
        private byte[] buffer = new byte[1024];

        private string? scannerIP;
        private int scannerPort;
        DataTable dt = new DataTable();

        private int serialNumber = 1;


        public Form2()
        {
            InitializeComponent();
        }

        private void panelGrid_Paint(object sender, PaintEventArgs e)
        {

        }
        private void ConfigurePLC()
        {
            plcPort.PortName = "COM3";
            plcPort.BaudRate = 9600;
            plcPort.Parity = Parity.None;
            plcPort.DataBits = 8;
            plcPort.StopBits = StopBits.One;
            plcPort.DataReceived += PlcPort_DataReceived;
        }
        private void PlcPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string data = plcPort.ReadLine().Trim();
            this.Invoke(new Action(() =>
            {
                ProcessPLCData(data);
            }));
        }

        private void LoadSimulationData()
        {
            lblModel.Text = "LH";
            lblStation.Text = "S1";
            lblHead.Text = "1";
            lblSerial.Text = serialNumber.ToString("D5");
        }

        private void ProcessPLCData(string data)
        {
            data = data.Trim().ToUpper();

            switch (data)
            {
                case "LH":
                    lblModel.Text = "LH";
                    cmbPartNo.Text = "P2138250-01-F:SMXP";
                    break;

                case "RH":
                    lblModel.Text = "RH";
                    cmbPartNo.Text = "P2138252-01-F:SMXP";
                    break;

                case "S1":
                    lblStation.Text = "S1";
                    break;

                case "S2":
                    lblStation.Text = "S2";
                    break;

                default:

                    if (int.TryParse(data, out _))
                    {
                        lblSerial.Text = data.PadLeft(5, '0');
                    }

                    break;
            }


        }

        private void Form2_Load(object sender, EventArgs e)
        {
            cmbPartNo.Items.Clear();

            cmbPartNo.Items.Add("Select Part Number");
            cmbPartNo.Items.Add("P21381212-01-F:SMXP");
            cmbPartNo.Items.Add("P21382512-01-F:SMXP");
            cmbPartNo.Items.Add("P21382121-01-F:SMXP");
            cmbPartNo.Items.Add("P213121212-01-F:SMXP");
            cmbPartNo.Items.Add("P21381212-01-F:SMXP");

            cmbPartNo.SelectedIndex = 0;

            // DataGridView Columns
            dt.Columns.Add("Part Number");
            dt.Columns.Add("Model");
            dt.Columns.Add("Station");
            dt.Columns.Add("Head");
            dt.Columns.Add("Serial");
            dt.Columns.Add("Marked Barcode");
            dt.Columns.Add("Scanned Barcode");
            dt.Columns.Add("Result");
            dt.Columns.Add("Date");
            dt.Columns.Add("Time");
            dt.Columns.Add("Shift");

            dgvScans.DataSource = dt;

            timer1.Start();

            lblDate.Text = DateTime.Now.ToString("dd-MM-yyyy");
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");

            ConfigurePLC();

            LoadSimulationData();

            ProcessPLCData("LH");
            ProcessPLCData("S1");
            ProcessPLCData("00025");
        }
        private string GetScannedBarcode(string markedBarcode)
        {
            // Simulation: scanner reads the same barcode
            return markedBarcode;
        }
        string connectionString =
            @"Server=DESKTOP-SA897SF\SQLEXPRESS;
            Database=BarcodeDB;
              Integrated Security=True;
                TrustServerCertificate=True;";
        private string GetShift()
        {
            int hour = DateTime.Now.Hour;

            if (hour >= 6 && hour < 14)
            {
                return "A Shift";
            }
            else if (hour >= 14 && hour < 22)
            {
                return "B Shift";
            }
            else
            {
                return "C Shift";
            }
        }
        private string GenerateBarcode(string headNumber)
        {
            string partNumber = cmbPartNo.Text;

            string year = DateTime.Now.ToString("yy");

            string dayOfYear = DateTime.Now.DayOfYear.ToString("D3");

            string shift = GetShift().Substring(0, 1);

            string serial = lblSerial.Text;

            return partNumber +
                   year +
                   dayOfYear +
                   shift +
                   headNumber +
                   serial;
        }
        private string GenerateHead1Barcode()
        {
            return GenerateBarcode("1");
        }

        private string GenerateHead2Barcode()
        {
            return GenerateBarcode("2");
        }

        private string StartMachineCycle(DateTime currentTime, string shift)
        {
            string head1Barcode = GenerateHead1Barcode();
            string head2Barcode = GenerateHead2Barcode();

            string barcode = head1Barcode;
            if (BarcodeExists(barcode))
            {
                MessageBox.Show("Barcode already exists!");
                return "";
            }

            txtBarcode.Text = barcode;
            txtHead1Barcode.Text = head1Barcode;
            txtHead2Barcode.Text = head2Barcode;
            CreateSerialFile(head1Barcode);
            CreateSerial1File(head2Barcode);

            return barcode;
        }

        private void CreateSerialFile(string barcode)
        {
            try
            {
                string filePath = @"C:\LaserData\serial.txt";

                File.WriteAllText(filePath, barcode);

                MessageBox.Show("serial.txt Created Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void CreateSerial1File(string barcode)
        {
            try
            {
                string filePath = @"C:\LaserData\serial1.txt";

                File.WriteAllText(filePath, barcode);

                MessageBox.Show("serial1.txt Created Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString("dd-MM-yyyy");
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");

        }

        private void panelLeft_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void cmbPartNo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private bool BarcodeExists(string barcode)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT COUNT(*) FROM BarcodeScan WHERE Barcode = @Barcode";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Barcode", barcode);

                    int count = (int)cmd.ExecuteScalar();

                    return count > 0;
                }
            }
        }
        //private void LoadScannerSettings()
        //{
        //    try
        //    {
        //        string[] data = File.ReadAllText("data1.txt").Split(',');

        //        scannerIP = data[0];
        //        scannerPort = Convert.ToInt32(data[1]);

        //        lblScannerIP.Text = scannerIP;
        //        lblPort.Text = scannerPort.ToString();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error loading scanner settings: " + ex.Message);
        //    }
        //}
        //private void ConnectToScanner()
        //{
        //    try
        //    {
        //        client = new TcpClient();

        //        client.Connect(scannerIP, scannerPort);

        //        stream = client.GetStream();
        //        lblScannerStatus.Text = "Connected";
        //        lblScannerStatus.ForeColor = Color.Green;



        //        // Later we will start reading barcode data here
        //    }
        //    catch (Exception )
        //    {
        //        lblScannerStatus.Text = "Disconnected";
        //        lblScannerStatus.ForeColor = Color.Red;
        //    }
        //}
        private void SaveToDatabase(string partNumber,
                    string model,
                    string station,
                    string head,
                   string serialNo,
                   string markedBarcode,
                   string scannedBarcode,
                   string result,
                   DateTime dt,
                   string shift)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"INSERT INTO BarcodeScan
                            (
                                PartNumber,
                                Model,
                                Station,
                                Head,
                                SerialNo,
                                MarkedBarcode,
                                ScannedBarcode,
                                Result,
                                ScanDate,
                                ScanTime,
                                Shift
                              )
                              VALUES
                              (
                                @PartNumber,
                                @Model,
                                @Station,
                                @Head,
                                @SerialNo,
                                @MarkedBarcode,
                                @ScannedBarcode,
                                @Result,
                                @Date,
                                @Time,
                                @Shift
                        )";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@PartNumber", partNumber);
                        cmd.Parameters.AddWithValue("@Model", model);
                        cmd.Parameters.AddWithValue("@Station", station);
                        cmd.Parameters.AddWithValue("@Head", head);
                        cmd.Parameters.AddWithValue("@SerialNo", serialNo);
                        cmd.Parameters.AddWithValue("@MarkedBarcode", markedBarcode);
                        cmd.Parameters.AddWithValue("@ScannedBarcode", scannedBarcode);
                        cmd.Parameters.AddWithValue("@Result", result);
                        cmd.Parameters.AddWithValue("@Date", dt.Date);
                        cmd.Parameters.AddWithValue("@Time", dt.TimeOfDay);
                        cmd.Parameters.AddWithValue("@Shift", shift);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL Error: " + ex.Message);
            }
        }

        private void btnAddScan_Click(object sender, EventArgs e)
        {
            if (cmbPartNo.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a Part Number.");
                return;
            }

            //string barcode = GenerateBarcode();
            //txtBarcode.Text = barcode;
            DateTime currentTime = DateTime.Now;
            string shift = GetShift();

            string barcode = StartMachineCycle(currentTime, shift);

            if (barcode == "")
            {
                return;
            }
            string scannedBarcode = GetScannedBarcode(barcode);

            string result = (barcode == scannedBarcode) ? "PASS" : "FAIL";
            SaveToDatabase(
                        cmbPartNo.Text,
                        lblModel.Text,
                        lblStation.Text,
                        lblHead.Text,
                        lblSerial.Text,
                        barcode,
                        scannedBarcode,
                        result,
                        currentTime,
                        shift
             );
            dt.Rows.Add(
                 cmbPartNo.Text,
                 lblModel.Text,
                 lblStation.Text,
                 lblHead.Text,
                 lblSerial.Text,
                 barcode,
                 scannedBarcode,
                 result,
                 DateTime.Now.ToString("dd-MM-yyyy"),
                 DateTime.Now.ToString("HH:mm:ss"),
                 GetShift()
            );


            //serialNumber++;
            txtBarcode.Focus();
        }
        private void btnExport_Click(object sender, EventArgs e)
        {

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV file (*.csv)|*.csv";
            sfd.FileName = "ScannedData.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    // Write column headers
                    for (int i = 0; i < dgvScans.Columns.Count; i++)
                    {
                        sw.Write(dgvScans.Columns[i].HeaderText + ",");
                    }
                    sw.WriteLine();

                    // Write rows
                    foreach (DataGridViewRow row in dgvScans.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            for (int i = 0; i < dgvScans.Columns.Count; i++)
                            {
                                sw.Write(row.Cells[i].Value + ",");
                            }
                            sw.WriteLine();
                        }
                    }
                }

                MessageBox.Show("Successfully Saved!");
            }
        }
        private void txtBarcode_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvScans_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 home = new Form1();
            home.ShowDialog();
        }

        private void btnReport_Click_1(object sender, EventArgs e)
        {
            Report rpt = new Report();
            rpt.ShowDialog();
        }


        private void ConnectPLC()
        {
            try
            {
                if (!plcPort.IsOpen)
                {
                    plcPort.Open();

                    lblPLCStatus.Text = "Connected";
                    lblPLCStatus.ForeColor = Color.Green;
                    lblPLCStatus.BackColor = Color.LightGreen;
                }
            }
            catch
            {
                lblPLCStatus.Text = "Disconnected";
                lblPLCStatus.ForeColor = Color.White;
                lblPLCStatus.BackColor = Color.Red;


            }
        }
        private void btnPLCConnect_Click(object sender, EventArgs e)
        {
            ConnectPLC();
        }

        private void btnPLCDisconnect_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
