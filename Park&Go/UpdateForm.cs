using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ParkingLib;

namespace Park_Go
{
    public partial class UpdateForm : Form
    {
        private string vehicleType;
        public string UpdatedPlateNo { get; set; }
        public string UpdatedTimeIn { get; set; }
        public string UpdatedTimeOut { get; set; }
        ParkingCalculator class1 = new ParkingCalculator();
        private void UpdateFeePreview()
        {
            if (!DateTime.TryParse(tbTimeIn.Text, out DateTime timeIn) ||
                !DateTime.TryParse(tbTimeOut.Text, out DateTime timeOut))
            {
                Output.Text = "  0 hours \r\nFee: ₱0.00";
                return;
            }

            if (timeOut <= timeIn)
            {
                Output.Text = "  0 hours \r\nFee: ₱0.00";
                return;
            }

            int hours = class1.CalculateHours(timeIn, timeOut);
            double fee = class1.CalculateFee(hours, vehicleType);

            Output.Text = hours + " hours \r\nFee: ₱" + fee.ToString("0.00");
        }
        public void LoadRecord(string plateNo, string timeIn, string timeOut, string vehicle)
        {
            tbPlateNo.Text = plateNo;
            tbTimeIn.Text = timeIn;
            tbTimeOut.Text = timeOut;
            vehicleType = vehicle;
            UpdateFeePreview();
        }
        public UpdateForm()
        {
            InitializeComponent();
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbPlateNo.Text) ||
            tbPlateNo.Text == tbPlateNo.Tag.ToString())
            {
                MessageBox.Show("Please enter a Plate Number.");
                return;
            }

            if (!DateTime.TryParseExact(
                tbTimeIn.Text,
                "HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime timeIn))
            {
                MessageBox.Show("Invalid Time-In! Please use HH:mm format.");
                return;
            }

            if (!DateTime.TryParseExact(
                tbTimeOut.Text,
                "HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime timeOut))
            {
                MessageBox.Show("Invalid Time-Out! Please use HH:mm format.");
                return;
            }

            if (timeOut <= timeIn)
            {
                MessageBox.Show("Time-Out must be later than Time-In.");
                return;
            }

            UpdatedPlateNo = tbPlateNo.Text.Trim();
            UpdatedTimeIn = tbTimeIn.Text;
            UpdatedTimeOut = tbTimeOut.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void UpdateTextBox_TextChanged(object sender, EventArgs e)
        {
            UpdateFeePreview();
        }

        private void Output_TextChanged(object sender, EventArgs e)
        {
            UpdateFeePreview();
        }

        private void UpdateForm_Load(object sender, EventArgs e)
        {

        }
    }
}
