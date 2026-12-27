namespace SuYolu
{
    public partial class AnaForm : Form
    {
        public bool OturumKapatildi = false;

        private Kullanici kullanici;
        private List<Seviye> seviyeler;

        public AnaForm(Kullanici k)
        {
            InitializeComponent();
            kullanici = k;
            seviyeler = SeviyeleriYukle();
            BilgileriYenile();
        }

        private List<Seviye> SeviyeleriYukle()
        {
            try
            {
                return Seviye.DosyadanOku();
            }
            catch (Exception ex)
            {
                MessageBox.Show("seviyeler.txt okunamadı: " + ex.Message);
                return new List<Seviye>();
            }
        }

        // Puanı ve seviye butonlarını veritabanındaki son duruma göre yeniler
        private void BilgileriYenile()
        {
            lblHosgeldin.Text = "Hoş geldin " + kullanici.Ad;
            lblPuan.Text = "Toplam puan: " + Veritabani.ToplamPuan(kullanici.Id);

            int sonBiten = Veritabani.SonBitenSeviye(kullanici.Id);

            pnlSeviyeler.Controls.Clear();
            menuSeviyeler.DropDownItems.Clear();

            foreach (Seviye s in seviyeler)
            {
                // Bir seviyenin açılması için önceki seviyenin bitmiş olması lazım
                bool acik = s.No <= sonBiten + 1;

                Button btn = new Button();
                btn.Size = new Size(pnlSeviyeler.Width / 3 - 8, pnlSeviyeler.Height - 10);
                btn.Text = "Seviye " + s.No + "\n" + s.Boyut + "x" + s.Boyut + "\n" + (acik ? s.EvSayisi + " ev" : "Kilitli");
                btn.Enabled = acik;
                btn.Tag = s;
                btn.Click += SeviyeSecildi;
                pnlSeviyeler.Controls.Add(btn);

                ToolStripMenuItem menu = new ToolStripMenuItem("Seviye " + s.No);
                menu.Enabled = acik;
                menu.Tag = s;
                menu.Click += SeviyeSecildi;
                menuSeviyeler.DropDownItems.Add(menu);
            }
        }

        private void SeviyeSecildi(object sender, EventArgs e)
        {
            Seviye secilen;
            if (sender is Button)
                secilen = (Seviye)((Button)sender).Tag;
            else
                secilen = (Seviye)((ToolStripMenuItem)sender).Tag;

            OyunuAc(secilen);
        }

        private void OyunuAc(Seviye s)
        {
            OyunForm oyun = new OyunForm(kullanici, s);
            this.Hide();
            DialogResult sonuc = oyun.ShowDialog();
            this.Show();

            if (sonuc != DialogResult.OK)
                return;

            // Oyun formundan gelen sonucu kaydet
            Veritabani.SkorEkle(kullanici.Id, s.No, oyun.Puan, oyun.Hamle);
            BilgileriYenile();

            Seviye sonraki = seviyeler.Find(x => x.No == s.No + 1);
            if (sonraki == null)
            {
                MessageBox.Show("Son seviyeyi de bitirdin, tebrikler!");
                return;
            }

            if (MessageBox.Show("Sonraki seviyeye geçmek ister misin?", "Su Yolu", MessageBoxButtons.YesNo) == DialogResult.Yes)
                OyunuAc(sonraki);
        }

        private void SkorlariAc()
        {
            SkorForm skor = new SkorForm(kullanici);
            skor.ShowDialog();
        }

        private void btnSkorlar_Click(object sender, EventArgs e)
        {
            SkorlariAc();
        }

        private void menuSkorTablosu_Click(object sender, EventArgs e)
        {
            SkorlariAc();
        }

        private void menuNasilOynanir_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Amaç, depodaki su bitmeden bütün evlere su ulaştırmak.\n\n" +
                "- Boruya sol tıklarsan sağa, sağ tıklarsan sola döner.\n" +
                "- Su her saniye azalır. Ucu açıkta kalan her boru fazladan 1 litre su kaçırır.\n" +
                "- Depo ve evler döndürülemez.\n" +
                "- Puan = kalan su x seviye", "Nasıl Oynanır?");
        }

        private void menuOturumKapat_Click(object sender, EventArgs e)
        {
            OturumKapatildi = true;
            this.Close();
        }

        private void menuCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
