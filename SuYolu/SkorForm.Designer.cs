namespace SuYolu
{
    partial class SkorForm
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
            this.lblTablo = new System.Windows.Forms.Label();
            this.dgvSkorlar = new System.Windows.Forms.DataGridView();
            this.lblGrafik = new System.Windows.Forms.Label();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnDosya = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTablo
            // 
            this.lblTablo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTablo.Location = new System.Drawing.Point(15, 12);
            this.lblTablo.Name = "lblTablo";
            this.lblTablo.Size = new System.Drawing.Size(360, 22);
            this.lblTablo.TabIndex = 0;
            this.lblTablo.Text = "En iyi 10 skor";
            // 
            // dgvSkorlar
            // 
            this.dgvSkorlar.Location = new System.Drawing.Point(15, 38);
            this.dgvSkorlar.Name = "dgvSkorlar";
            this.dgvSkorlar.Size = new System.Drawing.Size(750, 190);
            this.dgvSkorlar.TabIndex = 1;
            this.dgvSkorlar.AllowUserToAddRows = false;
            this.dgvSkorlar.AllowUserToDeleteRows = false;
            this.dgvSkorlar.ReadOnly = true;
            this.dgvSkorlar.RowHeadersVisible = false;
            this.dgvSkorlar.BackgroundColor = System.Drawing.Color.White;
            this.dgvSkorlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSkorlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // lblGrafik
            // 
            this.lblGrafik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblGrafik.Location = new System.Drawing.Point(15, 240);
            this.lblGrafik.Name = "lblGrafik";
            this.lblGrafik.Size = new System.Drawing.Size(360, 22);
            this.lblGrafik.TabIndex = 2;
            this.lblGrafik.Text = "Puan grafiğim";
            // 
            // chart1
            // 
            this.chart1.Location = new System.Drawing.Point(15, 266);
            this.chart1.Name = "chart1";
            this.chart1.Size = new System.Drawing.Size(750, 185);
            this.chart1.TabIndex = 3;
            // 
            // btnDosya
            // 
            this.btnDosya.Location = new System.Drawing.Point(565, 460);
            this.btnDosya.Name = "btnDosya";
            this.btnDosya.Size = new System.Drawing.Size(200, 30);
            this.btnDosya.TabIndex = 4;
            this.btnDosya.Text = "Skorlarımı Dosyaya Kaydet";
            this.btnDosya.Click += new System.EventHandler(this.btnDosya_Click);
            // 
            // SkorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 500);
            this.Controls.Add(this.lblTablo);
            this.Controls.Add(this.dgvSkorlar);
            this.Controls.Add(this.lblGrafik);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.btnDosya);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SkorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Skorlar";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTablo;
        private System.Windows.Forms.DataGridView dgvSkorlar;
        private System.Windows.Forms.Label lblGrafik;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Button btnDosya;
    }
}
