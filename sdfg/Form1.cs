using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static sdfg.Class1;

namespace sdfg
{
    public partial class Form1 : Form
    {
        private List<ParkingVehicle> parkedVehicles = new List<ParkingVehicle>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
            listBox2.Items.AddRange(new object[] { "None", "Student", "Senior", "Disabled" });
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void A4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                listBox1.SelectedIndex < 0)
            {
                MessageBox.Show("Please fill in all fields and select a vehicle type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string plate = textBox1.Text.Trim().ToUpper();
            string type = listBox1.SelectedItem.ToString();
            int hours = int.TryParse(textBox2.Text, out int h) ? h : 0;
            string slot = textBox3.Text.Trim().ToUpper();
            string discount = listBox2.SelectedItem != null ? listBox2.SelectedItem.ToString() : "None";

            int slotNum = Convert.ToInt32(textBox3.Text);
            if (slotNum == -1)
            {
                MessageBox.Show("Invalid slot. Use format A1 to E5.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ParkingVehicle v = new ParkingVehicle(plate, type, hours, slotNum, discount);
            parkedVehicles.Add(v);

            double baseFee = v.GetHourlyRate() * hours;
            double overtime = hours > 8 ? (hours - 8) * 25.0 : 0;

            label4.Text = $"Plate Number: {plate}";
            label5.Text = $"Vehicle Info: {type}";
            label6.Text = $"Duration: {hours} hrs";
            label7.Text = $"Slot: {slot}";
            label8.Text = $"Overtime Fee: PHP {overtime}";

            label13.Text = $"Standard Fee: PHP {baseFee}";
            label12.Text = $"Service Charge: PHP 20.00";
            label11.Text = $"Total: PHP {v.ComputeTotal()}";

            Slotnum(slot);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (parkedVehicles.Count == 0)
            {
                MessageBox.Show("No vehicle registered.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var v = parkedVehicles[parkedVehicles.Count - 1];
            double total = v.ComputeTotal();
            double paid = double.TryParse(textBox4.Text, out double p) ? p : 0;
            double change = paid - total;

            label9.Text = $"Change: PHP {change:F2}";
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

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (parkedVehicles.Count == 0)
            {
                MessageBox.Show("No vehicle registered.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var v = parkedVehicles[parkedVehicles.Count - 1];
            double total = v.ComputeTotal();
            double paid = double.TryParse(textBox4.Text, out double p) ? p : 0;
            double change = paid - total;

            label9.Text = $"Change: PHP {change}";
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            if (parkedVehicles.Count == 0)
            {
                MessageBox.Show("No vehicle registered.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var v = parkedVehicles[parkedVehicles.Count - 1];
            double paid = double.TryParse(textBox4.Text, out double p) ? p : 0;
            double change = paid - v.ComputeTotal();

            richTextBox1.Text = v.GenerateReceipt();
            richTextBox1.AppendText($"  Paid    : PHP {paid}\n");
            richTextBox1.AppendText($"  Change  : PHP {change}\n");
            richTextBox1.AppendText("================================\n");
        }
    }
}