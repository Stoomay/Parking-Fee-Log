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
        ParkingCalculator parkingcalculator = new ParkingCalculator();
        List<ParkingRecord> records = new List<ParkingRecord>();
        FeeCalculatorDelegate feeCalculator;
        HoursCalculatorDelegate hoursCalculator;
        TimeValidatorDelegate timeValidator;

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

            if (searchText == tbSearch.Tag.ToString())
            {
                searchText = "";
            }

            List<ParkingRecord> searchResults = records.FindAll(
                record => record.PlateNo.IndexOf(
                    searchText,
                    StringComparison.OrdinalIgnoreCase) >= 0
            );

            dataGridView1.Rows.Clear();

            foreach (ParkingRecord record in searchResults)
            {
                dataGridView1.Rows.Add(
                    record.PlateNo,
                    record.Vehicle,
                    record.Hours,
                    "₱" + record.Fee.ToString("0.00"),
                    record.TimeIn.ToString("HH:mm"),
                    record.TimeOut.ToString("HH:mm")
                );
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

            int hours = parkingcalculator.CalculateHours(timeIn, timeOut);
            double fee = parkingcalculator.CalculateFee(hours, cbVehicle.Text);

            Output.Text = hours + " hours \r\nFee: ₱" + fee.ToString("0.00");
        }

        public Form1()
        {
            InitializeComponent();
            tbPlateNo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            cbVehicle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            tbTimeIn.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            tbTimeOut.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            panelOutput.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            dataGridView1.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            tbSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            this.MinimumSize = new Size(
            807 + (this.Width - this.ClientSize.Width),
            403 + (this.Height - this.ClientSize.Height)
            );

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            cbVehicle.Items.Insert(0, "Select Vehicle");
            cbVehicle.SelectedIndex = 0;
            feeCalculator = parkingcalculator.CalculateFee;
            hoursCalculator = parkingcalculator.CalculateHours;
            timeValidator = parkingcalculator.ValidateTime;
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

                try
                {
                    timeValidator(timeIn, timeOut);
                }
                catch (InvalidTimeException ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Invalid Time",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation
                    );

                    return;
                }

                List<ParkingRecord> duplicateRecords = records.FindAll(
                    record => record.PlateNo.Equals(
                        tbPlateNo.Text.Trim(),
                        StringComparison.OrdinalIgnoreCase
                    )
                );

                if (duplicateRecords.Count > 0)
                {
                    MessageBox.Show("This Plate Number already exists!",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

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

                    int hours = hoursCalculator(timeIn, timeOut);
                    double fee = feeCalculator(hours, vehicle);

                    ParkingRecord newRecord = new ParkingRecord();

                    newRecord.PlateNo = plateNo;
                    newRecord.Vehicle = vehicle;
                    newRecord.TimeIn = timeIn;
                    newRecord.TimeOut = timeOut;
                    newRecord.Hours = hours;
                    newRecord.Fee = fee;

                    records.Add(newRecord);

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
                    "Are you sure you want to delete the selected record(s)?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    List<string> plateNumbersToDelete = new List<string>();

                    foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                    {
                        if (!row.IsNewRow)
                        {
                            string plateNo = row.Cells[0].Value.ToString();

                            plateNumbersToDelete.Add(plateNo);
                        }
                    }

                    // Remove the selected records from our List
                    records.RemoveAll(record =>
                        plateNumbersToDelete.Contains(record.PlateNo)
                    );

                    // Refresh the DataGridView
                    SearchRecords();

                    MessageBox.Show(
                        "Selected record(s) deleted successfully!",
                        "Delete Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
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
            if (records.Count == 0)
            {
                MessageBox.Show(
                    "There are no records to export!",
                    "Export Logs",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            StringBuilder content = new StringBuilder();

            DateTime exportDate = DateTime.Now;

            content.AppendLine("========================================");
            content.AppendLine("          PARK&GO TRANSACTION LOG");
            content.AppendLine("========================================");
            content.AppendLine();
            content.AppendLine("Export Date: " + exportDate.ToString("MMMM dd, yyyy"));
            content.AppendLine("Export Time: " + exportDate.ToString("hh:mm tt"));
            content.AppendLine("Total Records: " + records.Count);
            content.AppendLine();

            int transactionNumber = 1;

            foreach (ParkingRecord record in records)
            {
                content.AppendLine("========================================");
                content.AppendLine("TRANSACTION #" + transactionNumber);
                content.AppendLine("----------------------------------------");
                content.AppendLine("Plate Number : " + record.PlateNo);
                content.AppendLine("Vehicle Type : " + record.Vehicle);
                content.AppendLine("Hours        : " + record.Hours);
                content.AppendLine("Fee          : ₱" + record.Fee.ToString("0.00"));
                content.AppendLine();

                transactionNumber++;
            }

            content.AppendLine("========================================");
            content.AppendLine("             END OF LOG");
            content.AppendLine("========================================");

            btnExport.Enabled = false;

            Thread exportThread = new Thread(() =>
            {
                try
                {
                    string folderPath = Path.Combine(
                        Application.StartupPath,
                        "Parking Logs"
                    );

                    Directory.CreateDirectory(folderPath);

                    string date = exportDate.ToString("yyyy-MM-dd");
                    string fileName = "ParkingLog_" + date + ".txt";
                    string filePath = Path.Combine(folderPath, fileName);

                    int count = 2;

                    while (File.Exists(filePath))
                    {
                        fileName = "ParkingLog_" + date + " (" + count + ").txt";
                        filePath = Path.Combine(folderPath, fileName);
                        count++;
                    }

                    File.WriteAllText(filePath, content.ToString());

                    BeginInvoke((Action)(() =>
                    {
                        btnExport.Enabled = true;

                        MessageBox.Show(
                            "Logs exported successfully!\n\nSaved as: " + fileName,
                            "Export Successful",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }));
                }
                catch (Exception ex)
                {
                    BeginInvoke((Action)(() =>
                    {
                        btnExport.Enabled = true;

                        MessageBox.Show(
                            "Something went wrong while exporting the logs.\n\n" + ex.Message,
                            "Export Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }));
                }
            });
            exportThread.IsBackground = true;

            // Start exporting
            exportThread.Start();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to update.");
                return;
            }else if(dataGridView1.SelectedRows.Count >= 2) 
            {
                MessageBox.Show("Please select only one item to edit", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                int hours = parkingcalculator.CalculateHours(timeIn, timeOut);
                double fee = parkingcalculator.CalculateFee(hours, row.Cells[1].Value.ToString());

                row.Cells[0].Value = plateNo;
                row.Cells[2].Value = hours;
                row.Cells[3].Value = "₱" + fee.ToString("0.00");
                row.Cells["colTimeIn"].Value = timeInText;
                row.Cells["colTimeOut"].Value = timeOutText;

                MessageBox.Show("Record updated successfully!", "Success",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[,] sampleData =
        {
        { "ABC 1234", "Car", "08:00", "11:00" },
        { "XYZ 5678", "Motorcycle", "09:00", "11:00" },
        { "DEF 9012", "Van", "07:00", "12:00" },
        { "GHI 3456", "Car", "10:00", "14:00" },
        { "JKL 7890", "Motorcycle", "08:00", "14:00" },
        { "MNO 1234", "Car", "07:30", "10:30" },
        { "PQR 5678", "Van", "08:00", "13:00" },
        { "STU 9012", "Motorcycle", "09:15", "12:15" },
        { "VWX 3456", "Car", "10:00", "15:30" },
        { "YZA 7890", "Van", "06:30", "11:30" },
        { "BCD 2468", "Motorcycle", "07:00", "09:00" },
        { "EFG 1357", "Car", "08:45", "12:45" },
        { "HIJ 8642", "Van", "09:00", "16:00" },
        { "KLM 9753", "Motorcycle", "10:30", "14:30" },
        { "NOP 1122", "Car", "06:00", "09:00" },
        { "QRS 3344", "Van", "07:15", "12:15" },
        { "TUV 5566", "Motorcycle", "08:30", "13:30" },
        { "WXY 7788", "Car", "11:00", "17:00" },
        { "ZAB 9900", "Van", "10:00", "14:00" },
        { "CDE 2233", "Motorcycle", "06:45", "10:45" },
        { "FGH 4455", "Car", "09:30", "16:30" },
        { "IJK 6677", "Van", "08:15", "15:15" },
        { "LMN 8899", "Motorcycle", "11:00", "16:00" },
        { "OPQ 1010", "Car", "07:00", "13:00" },
        { "RST 2020", "Van", "09:45", "17:45" },
        { "UVW 3141", "Car", "06:00", "09:30" },
        { "XYZ 2718", "Motorcycle", "07:15", "10:15" },
        { "ABC 1618", "Van", "08:00", "14:00" },
        { "DEF 1414", "Car", "09:30", "13:30" },
        { "GHI 1212", "Motorcycle", "10:00", "12:00" },
        { "JKL 3434", "Van", "06:45", "11:45" },
        { "MNP 5656", "Car", "07:30", "12:30" },
        { "QRS 7878", "Motorcycle", "08:15", "15:15" },
        { "TUV 9090", "Van", "09:00", "17:00" },
        { "WXY 1123", "Car", "10:30", "16:30" },
        { "ZAB 4456", "Motorcycle", "06:30", "09:30" },
        { "CDE 7789", "Van", "07:00", "13:00" },
        { "FGH 9901", "Car", "08:45", "11:45" },
        { "IJK 2234", "Motorcycle", "09:15", "14:15" },
        { "LMN 5567", "Van", "10:00", "15:00" },
        { "OPQ 8890", "Car", "06:15", "12:15" },
        { "RST 1357", "Motorcycle", "07:45", "11:45" },
        { "UVW 2468", "Van", "08:30", "16:30" },
        { "XYZ 3579", "Car", "09:00", "14:00" },
        { "ABC 4680", "Motorcycle", "10:15", "13:15" },
        { "DEF 5791", "Van", "06:00", "10:00" },
        { "GHI 6802", "Car", "07:15", "15:15" },
        { "JKL 7913", "Motorcycle", "08:00", "12:00" },
        { "MNP 8024", "Van", "09:30", "16:30" },
        { "QRS 9135", "Car", "10:45", "13:45" },
        { "TUV 0246", "Motorcycle", "06:30", "11:30" },
        { "WXY 1358", "Van", "07:30", "14:30" },
        { "ZAB 2469", "Car", "08:15", "17:15" },
        { "CDE 3570", "Motorcycle", "09:45", "12:45" },
        { "FGH 4681", "Van", "10:30", "17:30" },
        { "MNO 2468", "Car", "07:00", "10:00" },
        { "PQR 1357", "Motorcycle", "08:30", "12:00" },
        { "STU 8642", "Van", "06:00", "11:00" },
        { "VWX 9753", "Car", "09:00", "13:30" },
        { "YZA 1122", "Motorcycle", "10:00", "12:15" },
        { "BCD 3344", "Van", "07:30", "14:00" },
        { "EFG 5566", "Car", "11:00", "15:00" },
        { "HIJ 7788", "Motorcycle", "06:30", "09:00" },
        { "KLM 9900", "Car", "08:00", "16:00" },
        { "NOP 2233", "Van", "09:30", "14:30" },
        { "QRS 4455", "Motorcycle", "12:00", "15:00" },
        { "TUV 6677", "Car", "07:15", "11:45" },
        { "WXY 8899", "Van", "06:45", "12:15" },
        { "ZAB 1010", "Motorcycle", "13:00", "17:00" },
        { "CDE 2020", "Car", "10:30", "14:00" },
        { "FGH 3030", "Van", "08:15", "13:45" },
        { "IJK 4040", "Motorcycle", "09:45", "12:30" },
        { "LMN 5050", "Car", "06:00", "10:00" },
        { "OPQ 6060", "Van", "11:30", "16:30" },
        { "RST 7070", "Motorcycle", "07:45", "11:15" },
        { "UVW 8080", "Car", "12:30", "17:30" },
        { "XYZ 9090", "Van", "08:00", "15:00" },
        { "ABC 1212", "Motorcycle", "10:15", "13:45" },
        { "DEF 3434", "Car", "09:15", "12:45" },
        { "GHI 5656", "Van", "07:00", "13:00" },
        { "JKL 7878", "Motorcycle", "11:00", "14:30" },
        { "MNO 9091", "Car", "13:15", "17:45" },
        { "PQR 1123", "Van", "06:30", "10:30" },
        { "STU 4456", "Motorcycle", "08:45", "12:15" },
        { "VWX 7789", "Car", "07:30", "16:00" }
        };

            for (int i = 0; i < sampleData.GetLength(0); i++)
            {
                string plateNo = sampleData[i, 0];
                string vehicle = sampleData[i, 1];
                string timeInText = sampleData[i, 2];
                string timeOutText = sampleData[i, 3];

                // Check for duplicate plate numbers using FindAll()
                List<ParkingRecord> duplicateRecords = records.FindAll(
                    record => record.PlateNo.Equals(
                        plateNo,
                        StringComparison.OrdinalIgnoreCase
                    )
                );

                if (duplicateRecords.Count > 0)
                    continue;

                // Convert time strings into DateTime
                DateTime timeIn = DateTime.ParseExact(
                    timeInText,
                    "HH:mm",
                    CultureInfo.InvariantCulture
                );

                DateTime timeOut = DateTime.ParseExact(
                    timeOutText,
                    "HH:mm",
                    CultureInfo.InvariantCulture
                );

                // Calculate hours and fee using our delegates
                int hours = hoursCalculator(timeIn, timeOut);
                double fee = feeCalculator(hours, vehicle);

                // Create a new ParkingRecord
                ParkingRecord newRecord = new ParkingRecord();

                newRecord.PlateNo = plateNo;
                newRecord.Vehicle = vehicle;
                newRecord.TimeIn = timeIn;
                newRecord.TimeOut = timeOut;
                newRecord.Hours = hours;
                newRecord.Fee = fee;

                // Store in our List
                records.Add(newRecord);

                // Display in DataGridView
                dataGridView1.Rows.Add(
                    plateNo,
                    vehicle,
                    hours,
                    "₱" + fee.ToString("0.00"),
                    timeInText,
                    timeOutText
                );
            }

            SearchRecords();

            MessageBox.Show("Sample records loaded successfully!");
        }
    }
}
