using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;


namespace ScannerDashBoard
{
    public partial class Report : Form
    {

        public Report()
        {
            InitializeComponent();
        }

        string connectionString =
      @"Server=DESKTOP-SA897SF\SQLEXPRESS;
      Database=BarcodeDB;
      Integrated Security=True;
      TrustServerCertificate=True;";

        private void LoadReport()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = "SELECT * FROM BarcodeScan";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);
                    BindGrid(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Report_Load(object sender, EventArgs e)
        {

            cmbShift.Items.Add("All");
            cmbShift.Items.Add("A Shift");
            cmbShift.Items.Add("B Shift");
            cmbShift.Items.Add("C Shift");
            cmbShift.SelectedIndex = 0;

            LoadReport();

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void panelTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearchBarcode.Text.Trim() == "")
            {
                LoadReport();
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"SELECT * FROM BarcodeScan
                             WHERE Barcode LIKE @Barcode";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    da.SelectCommand.Parameters.AddWithValue(
                        "@Barcode",
                        "%" + txtSearchBarcode.Text.Trim() + "%");

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    BindGrid(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void UpdateTotalRecords()
        {
            lblTotalRecords.Text =
        "Total Records : " +
        dataGridViewReport.Rows
            .Cast<DataGridViewRow>()
            .Count(r => !r.IsNewRow);
        }

        private void btnDateFilter_Click(object sender, EventArgs e)
        {
            using (SqlConnection con =
         new SqlConnection(connectionString))
            {
                con.Open();

                string query =
                       @"SELECT *
                       FROM BarcodeScan
                       WHERE ScanDate
                       BETWEEN @FromDate
                       AND @ToDate";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                da.SelectCommand.Parameters.AddWithValue(
                    "@FromDate",
                    dtpFrom.Value.Date);

                da.SelectCommand.Parameters.AddWithValue(
                    "@ToDate",
                    dtpTo.Value.Date);

                DataTable dt = new DataTable();

                da.Fill(dt);

                BindGrid(dt);
            }
        }
        private void BindGrid(DataTable dt)
        {
            dataGridViewReport.DataSource = dt;
            UpdateTotalRecords();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnShiftSearch_Click(object sender, EventArgs e)
        {
            if (cmbShift.Text == "All")
            {
                LoadReport();
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"SELECT * FROM BarcodeScan
                             WHERE Shift = @Shift";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    da.SelectCommand.Parameters.AddWithValue("@Shift", cmbShift.Text);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    BindGrid(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "CSV File (*.csv)|*.csv";
            sfd.FileName = "ProductionReport.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    // Write Column Headers
                    for (int i = 0; i < dataGridViewReport.Columns.Count; i++)
                    {
                        sw.Write(dataGridViewReport.Columns[i].HeaderText);

                        if (i < dataGridViewReport.Columns.Count - 1)
                            sw.Write(",");
                    }

                    sw.WriteLine();

                    // Write Data Rows
                    foreach (DataGridViewRow row in dataGridViewReport.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            for (int i = 0; i < dataGridViewReport.Columns.Count; i++)
                            {
                                sw.Write(row.Cells[i].Value?.ToString());

                                if (i < dataGridViewReport.Columns.Count - 1)
                                    sw.Write(",");
                            }

                            sw.WriteLine();
                        }
                    }
                }

                MessageBox.Show("CSV Report Exported Successfully!");
            }
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadReport();
        }
    }
}
