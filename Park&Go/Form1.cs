using ParkingLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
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
            try
            {
                if (string.IsNullOrWhiteSpace(tbPlateNo.Text) ||
                    tbPlateNo.Text == tbPlateNo.Tag.ToString())
                {
                    MessageBox.Show("Please enter a Plate Number.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                // Show confirmation only after all validations pass
                DialogResult result = MessageBox.Show(
                    "Adding this to Fee Log",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information
                );

                if (result == DialogResult.Yes)
                {
                    string plateNo = tbPlateNo.Text;
                    string vehicle = cbVehicle.Text;

                    int hours = class1.CalculateHours(timeIn, timeOut);
                    double fee = class1.CalculateFee(hours, vehicle);

                    dataGridView1.Rows.Add(
                        plateNo,
                        vehicle,
                        hours,
                        "₱" + fee.ToString("0.00"),
                        tbTimeIn.Text,
                        tbTimeOut.Text
                    );

                    MessageBox.Show("Added to the Fee\n\nProceed to view receipt",
                    "Added!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Form2 receipt = new Form2();

                    receipt.LoadReceipt(
                        plateNo,
                        vehicle,
                        tbTimeIn.Text,
                        tbTimeOut.Text,
                        hours,
                        fee
                    );

                    receipt.ShowDialog();
                    dataGridView1.ClearSelection();
                    ClearInput();
                }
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

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.Rows.Count == 0 ||
                    (dataGridView1.Rows.Count == 1 && dataGridView1.Rows[0].IsNewRow))
                {
                    MessageBox.Show(
                        "There are no records to export!",
                        "Export Logs",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                string folderPath = Path.Combine(
                    Application.StartupPath,
                    "Parking Logs"
                );

                Directory.CreateDirectory(folderPath);

                string date = DateTime.Now.ToString("yyyy-MM-dd");
                string fileName = "ParkingLog_" + date + ".txt";
                string filePath = Path.Combine(folderPath, fileName);

                int count = 2;

                while (File.Exists(filePath))
                {
                    fileName = "ParkingLog_" + date + " (" + count + ").txt";
                    filePath = Path.Combine(folderPath, fileName);
                    count++;
                }

                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine("========================================");
                    writer.WriteLine("          PARK&GO TRANSACTION LOG");
                    writer.WriteLine("========================================");
                    writer.WriteLine();
                    writer.WriteLine("Export Date: " + DateTime.Now.ToString("MMMM dd, yyyy"));
                    writer.WriteLine("Export Time: " + DateTime.Now.ToString("hh:mm tt"));

                    int totalRecords = 0;

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (!row.IsNewRow)
                            totalRecords++;
                    }

                    writer.WriteLine("Total Records: " + totalRecords);
                    writer.WriteLine();

                    int transactionNumber = 1;

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        writer.WriteLine("========================================");
                        writer.WriteLine("TRANSACTION #" + transactionNumber);
                        writer.WriteLine("----------------------------------------");
                        writer.WriteLine("Plate Number : " + row.Cells[0].Value);
                        writer.WriteLine("Vehicle Type : " + row.Cells[1].Value);
                        writer.WriteLine("Hours        : " + row.Cells[2].Value);
                        writer.WriteLine("Fee          : " + row.Cells[3].Value);
                        writer.WriteLine();

                        transactionNumber++;
                    }

                    writer.WriteLine("========================================");
                    writer.WriteLine("             END OF LOG");
                    writer.WriteLine("========================================");
                }

                MessageBox.Show(
                    "Logs exported successfully!\n\nSaved as: " + fileName,
                    "Export Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Something went wrong while exporting the logs.\n\n" + ex.Message,
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to update.");
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];

            UpdateForm updateForm = new UpdateForm();

            updateForm.LoadRecord(
            row.Cells[0].Value.ToString(),
            row.Cells["colTimeIn"].Value.ToString(),
            row.Cells["colTimeOut"].Value.ToString(),
            row.Cells[1].Value.ToString()
            );

            if (updateForm.ShowDialog() == DialogResult.OK)
            {
                string plateNo = updateForm.UpdatedPlateNo;
                string timeInText = updateForm.UpdatedTimeIn;
                string timeOutText = updateForm.UpdatedTimeOut;

                DateTime timeIn = DateTime.ParseExact(
                    timeInText, "HH:mm", CultureInfo.InvariantCulture);

                DateTime timeOut = DateTime.ParseExact(
                    timeOutText, "HH:mm", CultureInfo.InvariantCulture);

                int hours = class1.CalculateHours(timeIn, timeOut);
                double fee = class1.CalculateFee(hours, row.Cells[1].Value.ToString());

                row.Cells[0].Value = plateNo;
                row.Cells[2].Value = hours;
                row.Cells[3].Value = "₱" + fee.ToString("0.00");
                row.Cells["colTimeIn"].Value = timeInText;
                row.Cells["colTimeOut"].Value = timeOutText;

                MessageBox.Show("Record updated successfully!", "Success",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
        }
    }
}
