namespace SuYolu
{
    public partial class GirisForm : Form
    {
        public GirisForm()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            Kullanici kullanici = Veritabani.GirisYap(txtAd.Text.Trim(), txtSifre.Text);
            if (kullanici == null)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSifre.Clear();
                txtSifre.Focus();
                return;
            }

            // Giriş yapan kullanıcıyı ana forma gönderiyoruz
            AnaForm ana = new AnaForm(kullanici);
            this.Hide();
            ana.ShowDialog();

            if (ana.OturumKapatildi)
            {
                txtSifre.Clear();
                this.Show();
                txtSifre.Focus();
            }
            else
            {
                this.Close();
            }
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            KayitForm kayit = new KayitForm();
            if (kayit.ShowDialog() == DialogResult.OK)
            {
                // Kayıt formundan gelen kullanıcı adını hazır yaz
                txtAd.Text = kayit.KayitliAd;
                txtSifre.Clear();
                txtSifre.Focus();
            }
        }
    }
}
