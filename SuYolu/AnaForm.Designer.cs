namespace SuYolu
{
    partial class AnaForm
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuOyun = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSeviyeler = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOturumKapat = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCikis = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSkorlar = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSkorTablosu = new System.Windows.Forms.ToolStripMenuItem();
            this.menuYardim = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNasilOynanir = new System.Windows.Forms.ToolStripMenuItem();
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.lblPuan = new System.Windows.Forms.Label();
            this.lblSec = new System.Windows.Forms.Label();
            this.pnlSeviyeler = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSkorlar = new System.Windows.Forms.Button();
            this.btnNasil = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.menuOyun, this.menuSkorlar, this.menuYardim });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(460, 24);
            // 
            // menuOyun
            // 
            this.menuOyun.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.menuSeviyeler, this.menuOturumKapat, this.menuCikis });
            this.menuOyun.Name = "menuOyun";
            this.menuOyun.Text = "Oyun";
            // 
            // menuSeviyeler
            // 
            this.menuSeviyeler.Name = "menuSeviyeler";
            this.menuSeviyeler.Text = "Seviye Seç";
            // 
            // menuOturumKapat
            // 
            this.menuOturumKapat.Name = "menuOturumKapat";
            this.menuOturumKapat.Text = "Oturumu Kapat";
            this.menuOturumKapat.Click += new System.EventHandler(this.menuOturumKapat_Click);
            // 
            // menuCikis
            // 
            this.menuCikis.Name = "menuCikis";
            this.menuCikis.Text = "Çıkış";
            this.menuCikis.Click += new System.EventHandler(this.menuCikis_Click);
            // 
            // menuSkorlar
            // 
            this.menuSkorlar.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.menuSkorTablosu });
            this.menuSkorlar.Name = "menuSkorlar";
            this.menuSkorlar.Text = "Skorlar";
            // 
            // menuSkorTablosu
            // 
            this.menuSkorTablosu.Name = "menuSkorTablosu";
            this.menuSkorTablosu.Text = "Skor Tablosu ve Grafik";
            this.menuSkorTablosu.Click += new System.EventHandler(this.menuSkorTablosu_Click);
            // 
            // menuYardim
            // 
            this.menuYardim.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.menuNasilOynanir });
            this.menuYardim.Name = "menuYardim";
            this.menuYardim.Text = "Yardım";
            // 
            // menuNasilOynanir
            // 
            this.menuNasilOynanir.Name = "menuNasilOynanir";
            this.menuNasilOynanir.Text = "Nasıl Oynanır?";
            this.menuNasilOynanir.Click += new System.EventHandler(this.menuNasilOynanir_Click);
            // 
            // lblHosgeldin
            // 
            this.lblHosgeldin.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHosgeldin.Location = new System.Drawing.Point(30, 45);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(400, 30);
            this.lblHosgeldin.TabIndex = 0;
            this.lblHosgeldin.Text = "Hoş geldin";
            this.lblHosgeldin.ForeColor = System.Drawing.Color.SteelBlue;
            // 
            // lblPuan
            // 
            this.lblPuan.Location = new System.Drawing.Point(32, 80);
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new System.Drawing.Size(400, 20);
            this.lblPuan.TabIndex = 1;
            this.lblPuan.Text = "Toplam puan: 0";
            // 
            // lblSec
            // 
            this.lblSec.Location = new System.Drawing.Point(32, 120);
            this.lblSec.Name = "lblSec";
            this.lblSec.Size = new System.Drawing.Size(200, 20);
            this.lblSec.TabIndex = 2;
            this.lblSec.Text = "Seviye seç:";
            // 
            // pnlSeviyeler
            // 
            this.pnlSeviyeler.Location = new System.Drawing.Point(30, 143);
            this.pnlSeviyeler.Name = "pnlSeviyeler";
            this.pnlSeviyeler.Size = new System.Drawing.Size(400, 100);
            this.pnlSeviyeler.TabIndex = 3;
            // 
            // btnSkorlar
            // 
            this.btnSkorlar.Location = new System.Drawing.Point(33, 265);
            this.btnSkorlar.Name = "btnSkorlar";
            this.btnSkorlar.Size = new System.Drawing.Size(190, 35);
            this.btnSkorlar.TabIndex = 4;
            this.btnSkorlar.Text = "Skor Tablosu";
            this.btnSkorlar.Click += new System.EventHandler(this.btnSkorlar_Click);
            // 
            // btnNasil
            // 
            this.btnNasil.Location = new System.Drawing.Point(237, 265);
            this.btnNasil.Name = "btnNasil";
            this.btnNasil.Size = new System.Drawing.Size(190, 35);
            this.btnNasil.TabIndex = 5;
            this.btnNasil.Text = "Nasıl Oynanır?";
            this.btnNasil.Click += new System.EventHandler(this.menuNasilOynanir_Click);
            // 
            // AnaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 330);
            this.Controls.Add(this.lblHosgeldin);
            this.Controls.Add(this.lblPuan);
            this.Controls.Add(this.lblSec);
            this.Controls.Add(this.pnlSeviyeler);
            this.Controls.Add(this.btnSkorlar);
            this.Controls.Add(this.btnNasil);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Su Yolu";
            this.MainMenuStrip = this.menuStrip1;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuOyun;
        private System.Windows.Forms.ToolStripMenuItem menuSeviyeler;
        private System.Windows.Forms.ToolStripMenuItem menuOturumKapat;
        private System.Windows.Forms.ToolStripMenuItem menuCikis;
        private System.Windows.Forms.ToolStripMenuItem menuSkorlar;
        private System.Windows.Forms.ToolStripMenuItem menuSkorTablosu;
        private System.Windows.Forms.ToolStripMenuItem menuYardim;
        private System.Windows.Forms.ToolStripMenuItem menuNasilOynanir;
        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.Label lblPuan;
        private System.Windows.Forms.Label lblSec;
        private System.Windows.Forms.FlowLayoutPanel pnlSeviyeler;
        private System.Windows.Forms.Button btnSkorlar;
        private System.Windows.Forms.Button btnNasil;
    }
}
