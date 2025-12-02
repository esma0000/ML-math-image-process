using System;
using System.Drawing;
using System.Windows.Forms;

namespace ML_math_image_process
{
    public partial class Form1 : Form
    {
        Bitmap? originalImage;
        Bitmap? grayImage;

        public
            Form1()
        {
            InitializeComponent();
        }

        private void btnYukle_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resim Dosyaları|*.jpg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                originalImage = new Bitmap(ofd.FileName);
                pictureBox1.Image = originalImage;
            }
        }
        private void lblAnalizSonucu_Click(object sender, EventArgs e)
        {

        }


        private void btnGri_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;

            grayImage = new Bitmap(originalImage.Width, originalImage.Height);

            for (int x = 0; x < originalImage.Width; x++)
            {
                for (int y = 0; y < originalImage.Height; y++)
                {
                    Color c = originalImage.GetPixel(x, y);
                    int gri = (c.R + c.G + c.B) / 3;
                    grayImage.SetPixel(x, y, Color.FromArgb(gri, gri, gri));
                }
            }

            pictureBox2.Image = grayImage;
        }

        private void btnAnaliz_Click(object sender, EventArgs e)
        {
            if (grayImage == null) return;

            long toplam = 0;
            int adet = grayImage.Width * grayImage.Height;

            for (int x = 0; x < grayImage.Width; x++)
            {
                for (int y = 0; y < grayImage.Height; y++)
                {
                    toplam += grayImage.GetPixel(x, y).R;
                }
            }

            double ort = (double)toplam / adet;
            string sinif = ort > 120 ? "Aydınlık" : "Karanlık";
            lblAnalizSonucu.Text = $"Ortalama Parlaklık = {ort:F2} → {sinif}";
        }
    }
}
