using System.Text;
using System.Windows.Forms.DataVisualization.Charting;

namespace SuYolu
{
    public partial class SkorForm : Form
    {
        private Kullanici kullanici;
        private List<Skor> skorlarim;

        public SkorForm(Kullanici k)
        {
            InitializeComponent();
            kullanici = k;
            dgvSkorlar.DataSource = Veritabani.EnIyiSkorlar();
            skorlarim = Veritabani.OyuncununSkorlari(k.Id);
            GrafikCiz();
        }

        // Her seviye için ayrı renkte, oyuncunun oynadığı oyunların puanları
        private void GrafikCiz()
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.Legends.Clear();

            ChartArea alan = new ChartArea("alan");
            alan.AxisX.Title = "Oyun";
            alan.AxisY.Title = "Puan";
            alan.AxisX.Interval = 1;
            alan.AxisX.MajorGrid.Enabled = false;
            alan.AxisY.MajorGrid.LineColor = Color.LightGray;
            chart1.ChartAreas.Add(alan);
            chart1.Legends.Add(new Legend("seviyeler"));

            for (int i = 0; i < skorlarim.Count; i++)
            {
                string ad = "Seviye " + skorlarim[i].Seviye;
                if (chart1.Series.IndexOf(ad) == -1)
                {
                    Series seri = new Series(ad);
                    seri.ChartType = SeriesChartType.Column;
                    seri.IsValueShownAsLabel = true;
                    seri["DrawSideBySide"] = "False";
                    chart1.Series.Add(seri);
                }
                chart1.Series[ad].Points.AddXY(i + 1, skorlarim[i].Puan);
            }
        }

        private void btnDosya_Click(object sender, EventArgs e)
        {
            if (skorlarim.Count == 0)
            {
                MessageBox.Show("Henüz kayıtlı skorun yok.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Metin dosyası (*.txt)|*.txt|CSV dosyası (*.csv)|*.csv";
            sfd.FileName = kullanici.Ad + "_skorlar";
            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                {
                    sw.WriteLine("Tarih;Seviye;Puan;Hamle");
                    foreach (Skor s in skorlarim)
                        sw.WriteLine(s.Tarih + ";" + s.Seviye + ";" + s.Puan + ";" + s.Hamle);
                }
                MessageBox.Show("Skorlar kaydedildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya yazılamadı: " + ex.Message);
            }
        }
    }
}
