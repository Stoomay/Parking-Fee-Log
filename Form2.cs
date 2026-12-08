using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Printing;

namespace Park_Go
{
    public partial class Form2 : Form
    {
        PrintDocument printDocument = new PrintDocument();
        PrintPreviewDialog printPreview = new PrintPreviewDialog();
        public void LoadReceipt(string plateNo, string vehicle, string timeIn,
                        string timeOut, int hours, double fee)
        {
            DateTime receiptDate = DateTime.Now;

            lblReceiptNo.Text = "RCP-" + receiptDate.ToString("yyyyMMddHHmmssfff");
            lblDate.Text = receiptDate.ToString("dd MMM yyyy, hh:mm tt");

            lblPlateNo.Text = plateNo;
            lblVehicle.Text = vehicle;
            lblTimeIn.Text = timeIn;
            lblTimeOut.Text = timeOut;
            lblHours.Text = hours + (hours == 1 ? " hour" : " hours");

            lblTotalFee.Text = "₱" + fee.ToString("0.00");
        }
        public Form2()
        {
            InitializeComponent();
            printDocument.PrintPage += printDocument_PrintPage;
            btnPrint.Click += btnPrint_Click;
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            printPreview.Document = printDocument;
            printPreview.ShowDialog();
        }
        private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            btnPrint.Visible = false;

            Bitmap receiptImage = new Bitmap(pnlReceipt.Width, pnlReceipt.Height);

            pnlReceipt.DrawToBitmap(
                receiptImage,
                new Rectangle(0, 0, pnlReceipt.Width, pnlReceipt.Height)
            );

            btnPrint.Visible = true;

            Rectangle area = e.MarginBounds;

            float scale = Math.Min(
                (float)area.Width / receiptImage.Width,
                (float)area.Height / receiptImage.Height
            );

            int width = (int)(receiptImage.Width * scale);
            int height = (int)(receiptImage.Height * scale);

            int x = area.Left + (area.Width - width) / 2;

            e.Graphics.DrawImage(
                receiptImage,
                new Rectangle(x, area.Top, width, height)
            );

            receiptImage.Dispose();
        }
    }
}
