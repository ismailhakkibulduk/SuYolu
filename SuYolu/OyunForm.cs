using System.Drawing.Drawing2D;

namespace SuYolu
{
    public partial class OyunForm : Form
    {
        // Oyun bitince ana form bu değerleri okuyor
        public int Puan = 0;
        public int Hamle = 0;

        private Seviye seviye;
        private Harita harita;
        private int kalanSu;
        private bool duraklatildi = false;

        public OyunForm(Kullanici kullanici, Seviye s)
        {
            InitializeComponent();
            seviye = s;
            lblSeviye.Text = "Seviye " + s.No;
            lblOyuncu.Text = "Oyuncu: " + kullanici.Ad;
            YeniOyun();
        }

        private void YeniOyun()
        {
            harita = new Harita(seviye.Boyut, seviye.EvSayisi);
            kalanSu = seviye.Su;
            Hamle = 0;
            duraklatildi = false;
            btnDuraklat.Text = "Duraklat";
            pbSu.Maximum = seviye.Su;
            EkraniYenile();
            timer1.Start();
        }

        private void EkraniYenile()
        {
            pbSu.Value = kalanSu;
            lblSu.Text = kalanSu + " litre";
            lblKacak.Text = "Kaçak: " + harita.KacakSayisi;
            lblEv.Text = "Su giden ev: " + harita.SuluEvSayisi + " / " + harita.EvSayisi;
            lblHamle.Text = "Hamle: " + Hamle;
            picHarita.Invalidate(); // haritayı tekrar çizdir
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Her saniye 1 litre + kaçak sayısı kadar su gider
            kalanSu -= 1 + harita.KacakSayisi;
            if (kalanSu < 0)
                kalanSu = 0;
            EkraniYenile();

            if (kalanSu == 0)
            {
                timer1.Stop();
                DialogResult cevap = MessageBox.Show("Depodaki su bitti! Tekrar denemek ister misin?", "Kaybettin", MessageBoxButtons.YesNo);
                if (cevap == DialogResult.Yes)
                    YeniOyun();
                else
                    this.DialogResult = DialogResult.Cancel;
            }
        }

        private int HucreBoyu()
        {
            return Math.Min(picHarita.Width, picHarita.Height) / seviye.Boyut;
        }

        private void picHarita_MouseDown(object sender, MouseEventArgs e)
        {
            if (duraklatildi || !timer1.Enabled)
                return;

            // Tıklanan pikselin hangi kareye denk geldiğini bul
            int x = e.X / HucreBoyu();
            int y = e.Y / HucreBoyu();
            if (x < 0 || y < 0 || x >= seviye.Boyut || y >= seviye.Boyut)
                return;

            Boru boru = harita.Borular[x, y];
            if (boru.Tip != HucreTipi.Boru)
                return;

            if (e.Button == MouseButtons.Left)
            {
                boru.Dondur();
            }
            else if (e.Button == MouseButtons.Right)
            {
                // 3 kere sağa dönmek 1 kere sola dönmekle aynı
                boru.Dondur();
                boru.Dondur();
                boru.Dondur();
            }
            else
            {
                return;
            }

            Hamle++;
            harita.SuyuYay();
            EkraniYenile();

            if (harita.BittiMi())
            {
                timer1.Stop();
                Puan = kalanSu * seviye.No;
                MessageBox.Show("Bütün evlere su ulaştı!\nKalan su: " + kalanSu + " litre\nPuan: " + Puan, "Kazandın");
                this.DialogResult = DialogResult.OK;
            }
        }

        private void picHarita_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (duraklatildi)
            {
                // Duraklatınca harita gizleniyor, yoksa süre dururken çözüm düşünülebilir
                g.DrawString("DURAKLATILDI", new Font("Segoe UI", 24), Brushes.Gray, 20, 20);
                return;
            }

            int boy = HucreBoyu();
            for (int x = 0; x < seviye.Boyut; x++)
            {
                for (int y = 0; y < seviye.Boyut; y++)
                {
                    g.DrawRectangle(Pens.LightGray, x * boy, y * boy, boy, boy);
                    HucreCiz(g, x, y, boy);
                }
            }
        }

        private void HucreCiz(Graphics g, int x, int y, int boy)
        {
            Boru b = harita.Borular[x, y];
            if (b.Tip == HucreTipi.Bos)
                return;

            int ortaX = x * boy + boy / 2;
            int ortaY = y * boy + boy / 2;
            int kalinlik = boy / 5;
            Color renk = b.SuVar ? Color.DodgerBlue : Color.DarkGray;

            // Karenin kenarlarının orta noktaları: yukarı, sağ, aşağı, sol
            Point[] uclar =
            {
                new Point(ortaX, y * boy),
                new Point(x * boy + boy, ortaY),
                new Point(ortaX, y * boy + boy),
                new Point(x * boy, ortaY)
            };

            using (Pen kalem = new Pen(renk, kalinlik))
            using (SolidBrush firca = new SolidBrush(renk))
            {
                for (int i = 0; i < 4; i++)
                {
                    if (b.Yon[i])
                        g.DrawLine(kalem, ortaX, ortaY, uclar[i].X, uclar[i].Y);
                }
                g.FillEllipse(firca, ortaX - kalinlik / 2, ortaY - kalinlik / 2, kalinlik, kalinlik);
            }

            // Su kaçıran uçlara kırmızı nokta koy
            for (int i = 0; i < 4; i++)
            {
                if (harita.KacakVarMi(x, y, i))
                    g.FillEllipse(Brushes.Red, uclar[i].X - 6, uclar[i].Y - 6, 12, 12);
            }

            if (b.Tip == HucreTipi.Depo)
            {
                g.FillRectangle(Brushes.RoyalBlue, ortaX - boy / 4, ortaY - boy / 4, boy / 2, boy / 2);
                g.DrawRectangle(Pens.Navy, ortaX - boy / 4, ortaY - boy / 4, boy / 2, boy / 2);
            }
            else if (b.Tip == HucreTipi.Ev)
            {
                Point[] cati =
                {
                    new Point(ortaX - boy / 3, ortaY),
                    new Point(ortaX, ortaY - boy / 3),
                    new Point(ortaX + boy / 3, ortaY)
                };
                Brush duvar = b.SuVar ? Brushes.LimeGreen : Brushes.BurlyWood;
                g.FillRectangle(duvar, ortaX - boy / 4, ortaY, boy / 2, boy / 4);
                g.FillPolygon(Brushes.Brown, cati);
            }
        }

        private void btnDuraklat_Click(object sender, EventArgs e)
        {
            duraklatildi = !duraklatildi;
            timer1.Enabled = !duraklatildi;
            btnDuraklat.Text = duraklatildi ? "Devam Et" : "Duraklat";
            picHarita.Invalidate();
        }

        private void btnYeniden_Click(object sender, EventArgs e)
        {
            YeniOyun();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void OyunForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
        }
    }
}
