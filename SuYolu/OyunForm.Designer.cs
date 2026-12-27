namespace SuYolu
{
    partial class OyunForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            this.components = new System.ComponentModel.Container();
            this.picHarita = new System.Windows.Forms.PictureBox();
            this.lblSeviye = new System.Windows.Forms.Label();
            this.lblOyuncu = new System.Windows.Forms.Label();
            this.lblSuBaslik = new System.Windows.Forms.Label();
            this.pbSu = new System.Windows.Forms.ProgressBar();
            this.lblSu = new System.Windows.Forms.Label();
            this.lblKacak = new System.Windows.Forms.Label();
            this.lblEv = new System.Windows.Forms.Label();
            this.lblHamle = new System.Windows.Forms.Label();
            this.btnDuraklat = new System.Windows.Forms.Button();
            this.btnYeniden = new System.Windows.Forms.Button();
            this.btnMenu = new System.Windows.Forms.Button();
            this.lblIpucu = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picHarita)).BeginInit();
            this.SuspendLayout();
            // 
            // picHarita
            // 
            this.picHarita.Location = new System.Drawing.Point(12, 12);
            this.picHarita.Name = "picHarita";
            this.picHarita.Size = new System.Drawing.Size(540, 540);
            this.picHarita.TabIndex = 0;
            this.picHarita.BackColor = System.Drawing.Color.Honeydew;
            this.picHarita.Paint += new System.Windows.Forms.PaintEventHandler(this.picHarita_Paint);
            this.picHarita.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picHarita_MouseDown);
            // 
            // lblSeviye
            // 
            this.lblSeviye.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblSeviye.Location = new System.Drawing.Point(570, 15);
            this.lblSeviye.Name = "lblSeviye";
            this.lblSeviye.Size = new System.Drawing.Size(178, 32);
            this.lblSeviye.TabIndex = 1;
            this.lblSeviye.Text = "Seviye 1";
            this.lblSeviye.ForeColor = System.Drawing.Color.SteelBlue;
            // 
            // lblOyuncu
            // 
            this.lblOyuncu.Location = new System.Drawing.Point(572, 50);
            this.lblOyuncu.Name = "lblOyuncu";
            this.lblOyuncu.Size = new System.Drawing.Size(176, 20);
            this.lblOyuncu.TabIndex = 2;
            this.lblOyuncu.Text = "Oyuncu:";
            // 
            // lblSuBaslik
            // 
            this.lblSuBaslik.Location = new System.Drawing.Point(572, 90);
            this.lblSuBaslik.Name = "lblSuBaslik";
            this.lblSuBaslik.Size = new System.Drawing.Size(176, 20);
            this.lblSuBaslik.TabIndex = 3;
            this.lblSuBaslik.Text = "Depoda kalan su:";
            // 
            // pbSu
            // 
            this.pbSu.Location = new System.Drawing.Point(572, 112);
            this.pbSu.Name = "pbSu";
            this.pbSu.Size = new System.Drawing.Size(174, 24);
            this.pbSu.TabIndex = 4;
            // 
            // lblSu
            // 
            this.lblSu.Location = new System.Drawing.Point(572, 140);
            this.lblSu.Name = "lblSu";
            this.lblSu.Size = new System.Drawing.Size(176, 20);
            this.lblSu.TabIndex = 5;
            this.lblSu.Text = "0 litre";
            // 
            // lblKacak
            // 
            this.lblKacak.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKacak.Location = new System.Drawing.Point(572, 180);
            this.lblKacak.Name = "lblKacak";
            this.lblKacak.Size = new System.Drawing.Size(176, 22);
            this.lblKacak.TabIndex = 6;
            this.lblKacak.Text = "Kaçak: 0";
            this.lblKacak.ForeColor = System.Drawing.Color.Firebrick;
            // 
            // lblEv
            // 
            this.lblEv.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lblEv.Location = new System.Drawing.Point(572, 207);
            this.lblEv.Name = "lblEv";
            this.lblEv.Size = new System.Drawing.Size(176, 22);
            this.lblEv.TabIndex = 7;
            this.lblEv.Text = "Su giden ev: 0 / 0";
            // 
            // lblHamle
            // 
            this.lblHamle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lblHamle.Location = new System.Drawing.Point(572, 234);
            this.lblHamle.Name = "lblHamle";
            this.lblHamle.Size = new System.Drawing.Size(176, 22);
            this.lblHamle.TabIndex = 8;
            this.lblHamle.Text = "Hamle: 0";
            // 
            // btnDuraklat
            // 
            this.btnDuraklat.Location = new System.Drawing.Point(572, 290);
            this.btnDuraklat.Name = "btnDuraklat";
            this.btnDuraklat.Size = new System.Drawing.Size(174, 35);
            this.btnDuraklat.TabIndex = 9;
            this.btnDuraklat.Text = "Duraklat";
            this.btnDuraklat.Click += new System.EventHandler(this.btnDuraklat_Click);
            // 
            // btnYeniden
            // 
            this.btnYeniden.Location = new System.Drawing.Point(572, 333);
            this.btnYeniden.Name = "btnYeniden";
            this.btnYeniden.Size = new System.Drawing.Size(174, 35);
            this.btnYeniden.TabIndex = 10;
            this.btnYeniden.Text = "Yeni Harita";
            this.btnYeniden.Click += new System.EventHandler(this.btnYeniden_Click);
            // 
            // btnMenu
            // 
            this.btnMenu.Location = new System.Drawing.Point(572, 376);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(174, 35);
            this.btnMenu.TabIndex = 11;
            this.btnMenu.Text = "Menüye Dön";
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // lblIpucu
            // 
            this.lblIpucu.Location = new System.Drawing.Point(572, 480);
            this.lblIpucu.Name = "lblIpucu";
            this.lblIpucu.Size = new System.Drawing.Size(176, 70);
            this.lblIpucu.TabIndex = 12;
            this.lblIpucu.Text = "Sol tık: sağa döndür\r\nSağ tık: sola döndür\r\n\r\nKırmızı uçlar su kaçırıyor!";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // OyunForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(760, 564);
            this.Controls.Add(this.picHarita);
            this.Controls.Add(this.lblSeviye);
            this.Controls.Add(this.lblOyuncu);
            this.Controls.Add(this.lblSuBaslik);
            this.Controls.Add(this.pbSu);
            this.Controls.Add(this.lblSu);
            this.Controls.Add(this.lblKacak);
            this.Controls.Add(this.lblEv);
            this.Controls.Add(this.lblHamle);
            this.Controls.Add(this.btnDuraklat);
            this.Controls.Add(this.btnYeniden);
            this.Controls.Add(this.btnMenu);
            this.Controls.Add(this.lblIpucu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "OyunForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Su Yolu - Oyun";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OyunForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.picHarita)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox picHarita;
        private System.Windows.Forms.Label lblSeviye;
        private System.Windows.Forms.Label lblOyuncu;
        private System.Windows.Forms.Label lblSuBaslik;
        private System.Windows.Forms.ProgressBar pbSu;
        private System.Windows.Forms.Label lblSu;
        private System.Windows.Forms.Label lblKacak;
        private System.Windows.Forms.Label lblEv;
        private System.Windows.Forms.Label lblHamle;
        private System.Windows.Forms.Button btnDuraklat;
        private System.Windows.Forms.Button btnYeniden;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Label lblIpucu;
        private System.Windows.Forms.Timer timer1;
    }
}
