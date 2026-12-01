namespace Park_Go
{
    partial class UpdateForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tbTimeOut = new System.Windows.Forms.TextBox();
            this.tbTimeIn = new System.Windows.Forms.TextBox();
            this.panelOutput = new System.Windows.Forms.Panel();
            this.Output = new System.Windows.Forms.Label();
            this.tbPlateNo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.panelOutput.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Sylfaen", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(31, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 18);
            this.label2.TabIndex = 8;
            this.label2.Text = "Parking Fee Log";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Georgia", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 40);
            this.label1.TabIndex = 7;
            this.label1.Text = "Park&Go\r\n";
            this.label1.UseCompatibleTextRendering = true;
            this.label1.UseMnemonic = false;
            this.label1.UseWaitCursor = true;
            // 
            // tbTimeOut
            // 
            this.tbTimeOut.BackColor = System.Drawing.Color.Gainsboro;
            this.tbTimeOut.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTimeOut.Location = new System.Drawing.Point(34, 251);
            this.tbTimeOut.Name = "tbTimeOut";
            this.tbTimeOut.Size = new System.Drawing.Size(273, 29);
            this.tbTimeOut.TabIndex = 10;
            this.tbTimeOut.Tag = "Time-Out (00:00)";
            this.tbTimeOut.Text = "Time-Out (00:00)";
            this.tbTimeOut.TextChanged += new System.EventHandler(this.UpdateTextBox_TextChanged);
            // 
            // tbTimeIn
            // 
            this.tbTimeIn.BackColor = System.Drawing.Color.Gainsboro;
            this.tbTimeIn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTimeIn.Location = new System.Drawing.Point(34, 205);
            this.tbTimeIn.Name = "tbTimeIn";
            this.tbTimeIn.Size = new System.Drawing.Size(273, 29);
            this.tbTimeIn.TabIndex = 9;
            this.tbTimeIn.Tag = "Time-In (00:00)";
            this.tbTimeIn.Text = "Time-In (00:00)";
            this.tbTimeIn.TextChanged += new System.EventHandler(this.UpdateTextBox_TextChanged);
            // 
            // panelOutput
            // 
            this.panelOutput.BackColor = System.Drawing.Color.Gainsboro;
            this.panelOutput.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panelOutput.Controls.Add(this.Output);
            this.panelOutput.Location = new System.Drawing.Point(34, 301);
            this.panelOutput.Name = "panelOutput";
            this.panelOutput.Size = new System.Drawing.Size(126, 68);
            this.panelOutput.TabIndex = 11;
            // 
            // Output
            // 
            this.Output.AutoSize = true;
            this.Output.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Output.Location = new System.Drawing.Point(17, 11);
            this.Output.Name = "Output";
            this.Output.Size = new System.Drawing.Size(85, 42);
            this.Output.TabIndex = 0;
            this.Output.Text = "  0 hours \r\nFee: ₱0.00";
            this.Output.TextChanged += new System.EventHandler(this.Output_TextChanged);
            // 
            // tbPlateNo
            // 
            this.tbPlateNo.BackColor = System.Drawing.Color.Gainsboro;
            this.tbPlateNo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPlateNo.Location = new System.Drawing.Point(95, 156);
            this.tbPlateNo.Name = "tbPlateNo";
            this.tbPlateNo.Size = new System.Drawing.Size(162, 29);
            this.tbPlateNo.TabIndex = 12;
            this.tbPlateNo.Tag = "Plate No.";
            this.tbPlateNo.Text = "Plate No.";
            this.tbPlateNo.TextChanged += new System.EventHandler(this.UpdateTextBox_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Sylfaen", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(99, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(158, 70);
            this.label3.TabIndex = 13;
            this.label3.Text = "Parking Fee\r\n   Update";
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.Gold;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(223, 314);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(84, 45);
            this.btnUpdate.TabIndex = 14;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // UpdateForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(336, 384);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbPlateNo);
            this.Controls.Add(this.panelOutput);
            this.Controls.Add(this.tbTimeOut);
            this.Controls.Add(this.tbTimeIn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "UpdateForm";
            this.Text = "UpdateForm";
            this.Load += new System.EventHandler(this.UpdateForm_Load);
            this.panelOutput.ResumeLayout(false);
            this.panelOutput.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbTimeOut;
        private System.Windows.Forms.TextBox tbTimeIn;
        private System.Windows.Forms.Panel panelOutput;
        private System.Windows.Forms.Label Output;
        private System.Windows.Forms.TextBox tbPlateNo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnUpdate;
    }
}