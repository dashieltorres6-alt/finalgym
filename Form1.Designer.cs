namespace finalss
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            picQRcode = new PictureBox();
            txtQrcode = new TextBox();
            btnShowQr = new Button();
            ((System.ComponentModel.ISupportInitialize)picQRcode).BeginInit();
            SuspendLayout();
            // 
            // picQRcode
            // 
            picQRcode.Location = new Point(106, 119);
            picQRcode.Name = "picQRcode";
            picQRcode.Size = new Size(222, 155);
            picQRcode.SizeMode = PictureBoxSizeMode.StretchImage;
            picQRcode.TabIndex = 0;
            picQRcode.TabStop = false;
            // 
            // txtQrcode
            // 
            txtQrcode.Location = new Point(90, 54);
            txtQrcode.Name = "txtQrcode";
            txtQrcode.Size = new Size(144, 23);
            txtQrcode.TabIndex = 1;
            // 
            // btnShowQr
            // 
            btnShowQr.Location = new Point(253, 53);
            btnShowQr.Name = "btnShowQr";
            btnShowQr.Size = new Size(108, 23);
            btnShowQr.TabIndex = 2;
            btnShowQr.Text = "Show QR";
            btnShowQr.UseVisualStyleBackColor = true;
            btnShowQr.Click += btnShowQr_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnShowQr);
            Controls.Add(txtQrcode);
            Controls.Add(picQRcode);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picQRcode).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picQRcode;
        private TextBox txtQrcode;
        private Button btnShowQr;
    }
}
