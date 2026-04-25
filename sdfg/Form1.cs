using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sdfg
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void A4_Click(object sender, EventArgs e)
        {

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            Slotnum(textBox3.Text);
        }

        public string Slotnum(string loc)
        {

            MessageBox.Show($"{loc}");
            if (loc == "A1")
            {
                A1.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked A1"));
            }
            else if (loc == "A2")
            {
                A2.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked A2"));
            }
            else if (loc == "A3")
            {
                A3.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked A3"));
            }
            else if (loc == "A4")
            {
                A4.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked A4"));
            }
            else if (loc == "A5")
            {
                A5.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked A5"));
            }
            else if (loc == "B1")
            {
                B1.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked B1"));
            }
            else if (loc == "B2")
            {
                B2.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked B2"));
            }
            else if (loc == "B3")
            {
                B3.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked B3"));
            }
            else if (loc == "B4")
            {
                B4.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked B4"));
            }
            else if (loc == "B5")
            {
                B5.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked B5"));
            }
            else if (loc == "C1")
            {
                C1.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked C1"));
            }
            else if (loc == "C2")
            {
                C2.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked C2"));
            }
            else if (loc == "C3")
            {
                C3.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked C3"));
            }
            else if (loc == "C4")
            {
                C4.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked C4"));
            }
            else if (loc == "C5")
            {
                C5.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked C5"));
            }
            else if (loc == "D1")
            {
                D1.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked D1"));
            }
            else if (loc == "D2")
            {
                D2.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked D2"));
            }
            else if (loc == "D3")
            {
                D3.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked D3"));
            }
            else if (loc == "D4")
            {
                D4.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked D4"));
            }
            else if (loc == "D5")
            {
                D5.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked D5"));
            }
            else if (loc == "E1")
            {
                E1.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked E1"));
            }
            else if (loc == "E2")
            {
                E2.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked E2"));
            }
            else if (loc == "E3")
            {
                E3.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked E3"));
            }
            else if (loc == "E4")
            {
                E4.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked E4"));
            }
            else if (loc == "E5")
            {
                E5.BackColor = Color.Red;
                return Convert.ToString(MessageBox.Show("Parked E5"));
            }
            else
            {
                return Convert.ToString(MessageBox.Show("Cannot Park"));
            }

        }
    }
}
