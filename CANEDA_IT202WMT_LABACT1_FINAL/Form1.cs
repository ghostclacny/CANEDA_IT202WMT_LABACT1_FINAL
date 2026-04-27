using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CANEDA_IT202WMT_LABACT1_FINAL
{
    public partial class Form1 : Form
    {
        Parking_Reservation activeReservation;
        string previousSlot = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "A1";
        }

        private void button29_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "E4";
        }

        private void button25_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "D5";
        }

        private void button24_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "D4";
        }

        private void button20_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "C5";
        }

        private void button19_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "C4";
        }

        private void button28_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "E3";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "B5";
        }

        private void button23_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "D3";
        }

        private void button14_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "B4";
        }

        private void button18_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "C3";
        }

        private void button27_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "E2";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "A5";
        }

        private void button22_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "D2";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "B3";
        }

        private void button17_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "C2";
        }

        private void button26_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "E1";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "A4";
        }

        private void button21_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "D1";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "B2";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "A1";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "C1";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "B1";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "A2";
        }

        private void button30_Click(object sender, EventArgs e)
        {
            txtAssignedSlot.Text = "E5";
        }

        private void btnRegisterVehicle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPlateNo.Text) || string.IsNullOrEmpty(cbxVehicleType.Text))
            {
                MessageBox.Show("Please fill in all the details.");
                return;
            }

            string plate = txtPlateNo.Text;
            string type = cbxVehicleType.Text;
            double hours = double.Parse(txtHoursParked.Text);
            string slot = txtAssignedSlot.Text;

            activeReservation = new Parking_Reservation(txtPlateNo.Text, double.Parse(txtHoursParked.Text), txtAssignedSlot.Text, cbxVehicleType.Text);
            previousSlot = activeReservation.AssignedSlot;

            MessageBox.Show("Vehicle registered to the slot: " + slot);
            foreach (Control c in groupBox3.Controls)
            {
                if (c is Button && c.Text == activeReservation.AssignedSlot)
                {
                    c.BackColor = Color.Red;
                    c.Enabled = false;
                }
            }
        }

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            txtPlateNo.Clear();
            txtHoursParked.Clear();
            txtAssignedSlot.Clear();
            txtPayAmount.Clear();
            cbxVehicleType.SelectedIndex = -1;
            cbxDiscount.SelectedIndex = -1;

            previousSlot = "";

            foreach (Control c in groupBox3.Controls)
            {
                if (c is Button)
                {
                    c.BackColor = Color.LimeGreen;
                    c.Enabled = true;
                }
            }

            plateNumber.Text = "---";
            totalAmt.Text = "P0.00";
            rtbReceipt.Clear();
        }

        private void btnGenerateReceipt_Click(object sender, EventArgs e)
        {
            if (activeReservation == null) return;

            rtbReceipt.Clear();
            rtbReceipt.SelectionFont = new Font(rtbReceipt.Font, FontStyle.Bold);
            rtbReceipt.AppendText("--- SMART PARKING RECEIPT ---\n");
            rtbReceipt.AppendText($"Plate No: {activeReservation.PlateNumber}\n");
            rtbReceipt.AppendText($"Vehicle: {activeReservation.VehicleType}\n");
            rtbReceipt.AppendText($"Slot: {activeReservation.AssignedSlot}\n");
            rtbReceipt.AppendText($"Duration: {activeReservation.HoursParked} hrs\n");
            rtbReceipt.AppendText("-----------------------------\n");
            rtbReceipt.AppendText($"TOTAL PAID: {totalAmt.Text}\n");
            rtbReceipt.AppendText($"CHANGE: {amountChange.Text}\n");
            rtbReceipt.AppendText("-----------------------------\n");
            rtbReceipt.AppendText("Thank you for parking!");
        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            if (activeReservation != null)
            {
                double stdFee = activeReservation.CalculateStandardFee();
                double service = activeReservation.ServiceCharge;
                double overtime = activeReservation.CalculateOvertimeFee();
                double total = activeReservation.CalculateFinalTotal(cbxDiscount.Text);

                //Labels
                //Current Transactions
                plateNumber.Text = activeReservation.PlateNumber;
                vehicleInfo.Text = activeReservation.VehicleType;
                durattion.Text = activeReservation.HoursParked.ToString() + " hrs";
                slotAssigned.Text = activeReservation.AssignedSlot;

                //Calculation Fees
                isOvertime.Text = "P" + activeReservation.CalculateOvertimeFee().ToString("N2");
                standardFee.Text = "P" + stdFee.ToString("N2");
                serviceCharge.Text = "P" + service.ToString("N2");
                totalAmt.Text = "P" + total.ToString("N2");

                //Calculate and Display
                if (double.TryParse(txtPayAmount.Text, out double payAmt))
                {
                    double change = payAmt - total;
                    amountChange.Text = "P" + change.ToString("N2");
                }
            }
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (activeReservation == null)
            {
                MessageBox.Show("Please register a vehicle first.");
                return;
            }
            string currentSelectedSlot = txtAssignedSlot.Text;

            if (currentSelectedSlot == previousSlot && !string.IsNullOrEmpty(previousSlot))
            {
                MessageBox.Show("This slot is already assigned to this vehicle.");
                return;
            }

            foreach (Control c in groupBox3.Controls)
            {
                if (c is Button btn)
                {
                    if (!string.IsNullOrEmpty(previousSlot) && btn.Text == previousSlot)
                    {
                        btn.BackColor = Color.LimeGreen;
                        btn.Enabled = true;
                    }

                    if (btn.Text == currentSelectedSlot)
                    {
                        if (btn.BackColor == Color.Red && btn.Text != previousSlot)
                        {
                            MessageBox.Show("That slot is already occupied by another vehicle!");
                            return;
                        }

                        btn.BackColor = Color.Red;
                        btn.Enabled = false;

                        activeReservation.AssignedSlot = currentSelectedSlot;
                        slotAssigned.Text = currentSelectedSlot;

                        MessageBox.Show($"Status Updated: Slot {btn.Text} is now occupied");
                    }
                }
            }
            previousSlot = currentSelectedSlot;
        }

        private void isOvertime_Click(object sender, EventArgs e)
        {

        }

        private void slotAssigned_Click(object sender, EventArgs e)
        {

        }

        private void durattion_Click(object sender, EventArgs e)
        {

        }

        private void vehicleInfo_Click(object sender, EventArgs e)
        {

        }

        private void plateNumber_Click(object sender, EventArgs e)
        {

        }

        private void standardFee_Click(object sender, EventArgs e)
        {

        }

        private void serviceCharge_Click(object sender, EventArgs e)
        {

        }

        private void totalAmt_Click(object sender, EventArgs e)
        {

        }

        private void txtPayAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbxDiscount_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void amountChange_Click(object sender, EventArgs e)
        {

        }
    }
}
