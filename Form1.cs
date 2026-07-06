using System.Reflection.Emit;
using static System.Net.Mime.MediaTypeNames;
using System.ComponentModel;

namespace ScannerDashBoard
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

            textBox2.PasswordChar = '*';
            textBox2.MaxLength = 8;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = cmbOperator.Text;
            string password = textBox2.Text;

            if (username=="")
            {
                MessageBox.Show("Please Select User");
                return;
            }
            else if (password=="")
            {
                MessageBox.Show("Please Write Password");
                return;
            }

            if (username=="Operator" && password=="admin" || username=="Supervisor" && password=="admin1")
            {
                MessageBox.Show("Login Successful!");

                Form2 f2 = new Form2();
                f2.Show();
                this.Hide();

            }
            else
            {
                MessageBox.Show("Login Failed!");
            }
            cmbOperator.SelectedIndex = 0;
            textBox2.Clear();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }


        private void Form1_Load(object sender, EventArgs e)
        {
            cmbOperator.Items.Add("Operator");
            cmbOperator.Items.Add("Supervisor");

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
