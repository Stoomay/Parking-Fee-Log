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
        public DateTime UpdatedTimeIn { get; set; }
        public DateTime UpdatedTimeOut { get; set; }

        private ParkingCalculator class1 = new ParkingCalculator();

        public UpdateForm()
        {
            InitializeComponent();

            tbTimeIn.Format = DateTimePickerFormat.Custom;
            tbTimeIn.CustomFormat = "MM/dd/yyyy hh:mm tt";

            tbTimeOut.Format = DateTimePickerFormat.Custom;
            tbTimeOut.CustomFormat = "MM/dd/yyyy hh:mm tt";

            tbPlateNo.ReadOnly = true;
            tbTimeIn.Enabled = false;

            tbTimeOut.ValueChanged += UpdateTimeOut_ValueChanged;
        }

        public void LoadRecord(
            string plateNo,
            string timeIn,
            string timeOut,
            string vehicle)
        {
            tbPlateNo.Text = plateNo;
            vehicleType = vehicle;

            if (DateTime.TryParse(timeIn, out DateTime parsedTimeIn))
            {
                tbTimeIn.Value = parsedTimeIn;
            }

            if (DateTime.TryParse(timeOut, out DateTime parsedTimeOut))
            {
                tbTimeOut.Value = parsedTimeOut;
            }

            UpdateFeePreview();
        }

        private void UpdateFeePreview()
        {
            DateTime timeIn = tbTimeIn.Value;
            DateTime timeOut = tbTimeOut.Value;

            if (timeOut <= timeIn)
            {
                Output.Text = "0 hours\r\nFee: ₱0.00";
                return;
            }

            int hours = class1.CalculateHours(timeIn, timeOut);

            double fee = class1.CalculateFee(hours, vehicleType);

            Output.Text = hours + " hours\r\nFee: ₱" +
                          fee.ToString("0.00");
        }

        private void UpdateTimeOut_ValueChanged(object sender, EventArgs e)
        {
            UpdateFeePreview();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            DateTime timeIn = tbTimeIn.Value;
            DateTime timeOut = tbTimeOut.Value;

            if (timeOut <= timeIn)
            {
                MessageBox.Show(
                    "Time-Out must be later than Time-In.",
                    "Invalid Time",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            UpdatedPlateNo = tbPlateNo.Text.Trim();

            UpdatedTimeIn = tbTimeIn.Value;
            UpdatedTimeOut = tbTimeOut.Value;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}