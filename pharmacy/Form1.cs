using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pharmacy
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 doctor = new Form2();
            doctor.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btndoctor.Enabled = false;
            btnpateint.Enabled = false;
            btnpayment.Enabled = false;
            btnpharmacy.Enabled = false;
            btnoffice.Enabled = false;
            btngp.Enabled = false;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Form3 gp = new Form3();
            gp.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form4 patient = new Form4();
            patient.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form5 payment = new Form5();
            payment.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form6 pharmacy = new Form6();
            pharmacy.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form7 office = new Form7();
            office.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            DialogResult iexit;
            iexit = MessageBox.Show("confirm if you want to exit", "pharmacy managment system", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (iexit == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (txtusername.Text == "q1" && txtpassword.Text == "q2")
            {
                btndoctor.Enabled = true;
                btnpateint.Enabled = true;
                btnpayment.Enabled = true;
                btnpharmacy.Enabled = true;
                btnoffice.Enabled = true;
                btngp.Enabled = true;
                txtusername.Clear();
                txtpassword.Clear();
            }
            else
            {
                MessageBox.Show("please enter the correct login details", "pharmacy managment system");
                txtusername.Clear();
                txtpassword.Clear();
                txtusername.Focus();
                
            }
               

        }

        private void button8_Click(object sender, EventArgs e)
        {
            txtusername.Clear();
            txtpassword.Clear();
            txtusername.Focus();
            btndoctor.Enabled = false;
            btnpateint.Enabled = false;
            btnpayment.Enabled = false;
            btnpharmacy.Enabled = false;
            btnoffice.Enabled = false;
            btngp.Enabled = false;

        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            txtusername.Clear();
            txtpassword.Clear();
            txtusername.Focus();
            btndoctor.Enabled = false;
            btnpateint.Enabled = false;
            btnpayment.Enabled = false;
            btnpharmacy.Enabled = false;
            btnoffice.Enabled = false;
            btngp.Enabled = false;

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
