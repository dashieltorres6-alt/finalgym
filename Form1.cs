using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QRCoder;




namespace finalss
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
        private void showQrCode(string code)
        {
            QRCodeGenerator qrCodegen = new QRCodeGenerator();
            QRCodeData codeData = qrCodegen.CreateQrCode(code, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(codeData);

            Bitmap qrCodeImage = qrCode.GetGraphic(10, Color.Black, Color.White, true);

            picQRcode.Image = qrCodeImage;
        }

        private void btnShowQr_Click(object sender, EventArgs e)
        {
            showQrCode(txtQrcode.Text);
        }
    }
}
