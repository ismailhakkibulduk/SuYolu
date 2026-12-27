namespace SuYolu
{
    public partial class KayitForm : Form
    {
        // Giriş formu bu bilgiyi okuyor
        public string KayitliAd = "";

        public KayitForm()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();

            if (ad.Length < 3)
            {
                MessageBox.Show("Kullanıcı adı en az 3 karakter olmalı.");
                return;
            }
            if (txtSifre.Text.Length < 4)
            {
                MessageBox.Show("Şifre en az 4 karakter olmalı.");
                return;
            }
            if (txtSifre.Text != txtSifre2.Text)
            {
                MessageBox.Show("Şifreler aynı değil.");
                return;
            }
            if (!Veritabani.KullaniciEkle(ad, txtSifre.Text))
            {
                MessageBox.Show("Bu kullanıcı adı alınmış, başka bir tane dene.");
                return;
            }

            MessageBox.Show("Kayıt tamam, şimdi giriş yapabilirsin.");
            KayitliAd = ad;
            this.DialogResult = DialogResult.OK;
        }
    }
}
