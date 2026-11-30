using System.Globalization;
using ParkingLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Park_Go
{
    public partial class Form1 : Form
    {
        DateTime timeIn;
        DateTime timeOut;
        Class1 class1 = new Class1();

        private void ClearInput()
        {
            tbPlateNo.Text = tbPlateNo.Tag.ToString();
            tbTimeIn.Text = tbTimeIn.Tag.ToString();
            tbTimeOut.Text = tbTimeOut.Tag.ToString();
            cbVehicle.Items.Remove("Select Vehicle");
            cbVehicle.Items.Insert(0, "Select Vehicle");
            cbVehicle.SelectedIndex = 0;
        }
        private void SearchRecords()
        {
            string searchText = tbSearch.Text.Trim();

            bool isPlaceholder = searchText == tbSearch.Tag.ToString();

            if (isPlaceholder)
            {
                searchText = "";
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string plateNo = row.Cells[0].Value?.ToString() ?? "";

                row.Visible = string.IsNullOrEmpty(searchText) ||
                              plateNo.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0;
            }
        }

        private void UpdateFeePreview()
        {
            if (!DateTime.TryParse(tbTimeIn.Text, out timeIn) ||
                !DateTime.TryParse(tbTimeOut.Text, out timeOut))
            {
                Output.Text = "  0 hours \r\nFee: ₱0.00";
                return;
            }

            if (cbVehicle.SelectedIndex == -1)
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
            double fee = class1.CalculateFee(hours, cbVehicle.Text);

            Output.Text = hours + " hours \r\nFee: ₱" + fee.ToString("0.00");
        }

        public Form1()
        {
            InitializeComponent();
            cbVehicle.Items.Insert(0, "Select Vehicle");
            cbVehicle.SelectedIndex = 0;

        }
        private void TextBox_Enter(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;

            if (tb.Text == tb.Tag.ToString())
            {
                tb.Text = "";
            }
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;

            if (tb.Text == "")
            {
                tb.Text = tb.Tag.ToString();
            }
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        private void Form1_Click_1(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Adding to the Fee Log",
            "Confirm",
             MessageBoxButtons.YesNo,
             MessageBoxIcon.Information
             );
            if (result == DialogResult.Yes) 
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(tbPlateNo.Text) ||
                        tbPlateNo.Text == tbPlateNo.Tag.ToString())
                    {
                        MessageBox.Show("Please enter a Plate Number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    if (cbVehicle.SelectedIndex <= -1 ||
                        cbVehicle.Text == "Select Vehicle")
                    {
                        MessageBox.Show("Please select a Vehicle.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    if (tbTimeIn.Text == tbTimeIn.Tag.ToString() ||
                        !DateTime.TryParseExact(
                            tbTimeIn.Text,
                            "HH:mm",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out timeIn))
                    {
                        MessageBox.Show("Invalid Time-In! Please use HH:mm format (e.g. 08:30).",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    if (tbTimeOut.Text == tbTimeOut.Tag.ToString() ||
                        !DateTime.TryParseExact(
                            tbTimeOut.Text,
                            "HH:mm",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out timeOut))
                    {
                        MessageBox.Show("Invalid Time-Out! Please use HH:mm format (e.g. 17:30).",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    if (timeOut <= timeIn)
                    {
                        MessageBox.Show("Time-Out must be later than Time-In.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        string existingPlateNo = row.Cells[0].Value?.ToString() ?? "";

                        if (existingPlateNo.Equals(
                            tbPlateNo.Text.Trim(),
                            StringComparison.OrdinalIgnoreCase))
                        {
                            MessageBox.Show("This Plate Number already exists!",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }
                    string plateNo = tbPlateNo.Text;
                    string vehicle = cbVehicle.Text;


                    int hours = class1.CalculateHours(timeIn, timeOut);
                    double fee = class1.CalculateFee(hours, vehicle);

                    dataGridView1.Rows.Add(
                        plateNo,
                        vehicle,
                        hours,
                        "₱" + fee.ToString("0.00")
                    );
                    MessageBox.Show("Added to the Fee Log\n\nShow Receipt",
                    "Added!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridView1.ClearSelection();
                    ClearInput();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Something went wrong while adding the record.\n\n" + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateFeePreview();
        }

        private void cbVehicle_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFeePreview();
        }

        private void cbVehicle_DropDown(object sender, EventArgs e)
        {
            if (cbVehicle.Items.Contains("Select Vehicle"))
            {
                cbVehicle.Items.Remove("Select Vehicle");
            }
        }
        private void txtBoxTimeIn_TextChanged(object sender, EventArgs e)
        {
            UpdateFeePreview();
        }

        private void txtBoxTimeOut_TextChanged(object sender, EventArgs e)
        {
            UpdateFeePreview();
        }

        private void cbVehicle_DropDownClosed(object sender, EventArgs e)
        {
            if (cbVehicle.SelectedIndex == -1)
            {
                cbVehicle.Items.Insert(0, "Select Vehicle");
                cbVehicle.SelectedIndex = 0;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this record?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    for (int i = dataGridView1.Rows.Count - 1; i >= 0; i--)
                    {
                        if (dataGridView1.Rows[i].Selected &&
                            !dataGridView1.Rows[i].IsNewRow)
                        {
                            dataGridView1.Rows.RemoveAt(i);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a record to delete.");
            }
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            SearchRecords();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInput();
        }
    }
}
