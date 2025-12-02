namespace ML_math_image_process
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
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            btnYukle = new Button();
            btnGri = new Button();
            btnAnaliz = new Button();
            lblAnalizSonucu = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(42, 77);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(335, 230);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(409, 77);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(334, 230);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // btnYukle
            // 
            btnYukle.Location = new Point(94, 12);
            btnYukle.Name = "btnYukle";
            btnYukle.Size = new Size(150, 46);
            btnYukle.TabIndex = 2;
            btnYukle.Text = "Resim Yükle";
            btnYukle.UseVisualStyleBackColor = true;
            btnYukle.Click += btnYukle_Click;
            // 
            // btnGri
            // 
            btnGri.Location = new Point(311, 12);
            btnGri.Name = "btnGri";
            btnGri.RightToLeft = RightToLeft.Yes;
            btnGri.Size = new Size(150, 46);
            btnGri.TabIndex = 3;
            btnGri.Text = "Gri yap";
            btnGri.UseVisualStyleBackColor = true;
            btnGri.Click += btnGri_Click;
            // 
            // btnAnaliz
            // 
            btnAnaliz.Location = new Point(549, 12);
            btnAnaliz.Name = "btnAnaliz";
            btnAnaliz.Size = new Size(150, 46);
            btnAnaliz.TabIndex = 4;
            btnAnaliz.Text = "Analiz Et";
            btnAnaliz.UseVisualStyleBackColor = true;
            btnAnaliz.Click += btnAnaliz_Click;
            // 
            // lblAnalizSonucu
            // 
            lblAnalizSonucu.AutoSize = true;
            lblAnalizSonucu.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblAnalizSonucu.Location = new Point(160, 359);
            lblAnalizSonucu.Name = "lblAnalizSonucu";
            lblAnalizSonucu.Size = new Size(117, 37);
            lblAnalizSonucu.TabIndex = 5;
            lblAnalizSonucu.Text = "Sonuç:";
            lblAnalizSonucu.Click += lblAnalizSonucu_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblAnalizSonucu);
            Controls.Add(btnAnaliz);
            Controls.Add(btnGri);
            Controls.Add(btnYukle);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Button btnYukle;
        private Button btnGri;
        private Button btnAnaliz;
        private Label lblAnalizSonucu;
    }
}
