namespace SuYolu
{
    public class Harita
    {
        public int Boyut;
        public Boru[,] Borular;
        public int EvSayisi;
        public int SuluEvSayisi;
        public int KacakSayisi;

        private Random rnd = new Random();
        private Point depo;

        // 0 yukarı, 1 sağ, 2 aşağı, 3 sol
        private int[] dx = { 0, 1, 0, -1 };
        private int[] dy = { -1, 0, 1, 0 };

        public Harita(int boyut, int evSayisi)
        {
            Boyut = boyut;
            EvSayisi = evSayisi;

            // Uygun bir harita çıkana kadar yeniden dene
            while (!HaritaOlustur())
            {
            }

            do
            {
                Karistir();
                SuyuYay();
            }
            while (BittiMi());
        }

        private bool IcindeMi(int x, int y)
        {
            return x >= 0 && y >= 0 && x < Boyut && y < Boyut;
        }

        // Önce çözülmüş haritayı kurar, bu yüzden her bulmacanın mutlaka bir çözümü vardır.
        private bool HaritaOlustur()
        {
            Borular = new Boru[Boyut, Boyut];
            for (int x = 0; x < Boyut; x++)
                for (int y = 0; y < Boyut; y++)
                    Borular[x, y] = new Boru();

            depo = new Point(0, rnd.Next(Boyut));

            // 1) Depodan başlayıp rastgele komşulara yayılarak bütün kareleri birbirine bağla.
            // gelinenYon: o kareye hangi yönden gelindiğini tutar (-1 ise henüz gelinmedi)
            int[,] gelinenYon = new int[Boyut, Boyut];
            int[,] cocukSayisi = new int[Boyut, Boyut];
            for (int x = 0; x < Boyut; x++)
                for (int y = 0; y < Boyut; y++)
                    gelinenYon[x, y] = -1;

            List<Point> liste = new List<Point>();
            liste.Add(depo);

            while (liste.Count > 0)
            {
                Point p = liste[rnd.Next(liste.Count)];

                List<int> uygunYonler = new List<int>();
                for (int i = 0; i < 4; i++)
                {
                    int nx = p.X + dx[i];
                    int ny = p.Y + dy[i];
                    if (IcindeMi(nx, ny) && gelinenYon[nx, ny] == -1 && new Point(nx, ny) != depo)
                        uygunYonler.Add(i);
                }

                if (uygunYonler.Count == 0)
                {
                    liste.Remove(p);
                    continue;
                }

                int yon = uygunYonler[rnd.Next(uygunYonler.Count)];
                Point yeni = new Point(p.X + dx[yon], p.Y + dy[yon]);
                gelinenYon[yeni.X, yeni.Y] = yon;
                cocukSayisi[p.X, p.Y]++;
                liste.Add(yeni);
            }

            // 2) Yolun bittiği kareler ev olabilir (deponun hemen yanındakiler hariç)
            List<Point> adaylar = new List<Point>();
            for (int x = 0; x < Boyut; x++)
            {
                for (int y = 0; y < Boyut; y++)
                {
                    int uzaklik = Math.Abs(x - depo.X) + Math.Abs(y - depo.Y);
                    if (cocukSayisi[x, y] == 0 && uzaklik > 2)
                        adaylar.Add(new Point(x, y));
                }
            }

            if (adaylar.Count < EvSayisi)
                return false;

            // 3) Evleri seç ve her evden depoya kadar geri giderek boruları döşe
            Borular[depo.X, depo.Y].Tip = HucreTipi.Depo;

            for (int i = 0; i < EvSayisi; i++)
            {
                int sira = rnd.Next(adaylar.Count);
                Point p = adaylar[sira];
                adaylar.RemoveAt(sira);
                Borular[p.X, p.Y].Tip = HucreTipi.Ev;

                while (p != depo)
                {
                    int yon = gelinenYon[p.X, p.Y];
                    int tersYon = (yon + 2) % 4;
                    Point onceki = new Point(p.X - dx[yon], p.Y - dy[yon]);

                    Borular[p.X, p.Y].Yon[tersYon] = true;
                    Borular[onceki.X, onceki.Y].Yon[yon] = true;
                    if (Borular[onceki.X, onceki.Y].Tip == HucreTipi.Bos)
                        Borular[onceki.X, onceki.Y].Tip = HucreTipi.Boru;

                    p = onceki;
                }
            }

            // 4) Boş kalan karelerin yarısına şaşırtmaca boru koy
            for (int x = 0; x < Boyut; x++)
            {
                for (int y = 0; y < Boyut; y++)
                {
                    if (Borular[x, y].Tip == HucreTipi.Bos && rnd.Next(2) == 0)
                    {
                        Borular[x, y].Tip = HucreTipi.Boru;
                        Borular[x, y].Yon[0] = true;
                        Borular[x, y].Yon[rnd.Next(1, 3)] = true; // köşe ya da düz boru
                    }
                }
            }

            return true;
        }

        private void Karistir()
        {
            foreach (Boru b in Borular)
            {
                if (b.Tip != HucreTipi.Boru)
                    continue;

                int kac = rnd.Next(4);
                for (int i = 0; i < kac; i++)
                    b.Dondur();
            }
        }

        // Suyun depodan nerelere ulaştığını bulur (BFS - genişlik öncelikli arama)
        public void SuyuYay()
        {
            foreach (Boru b in Borular)
                b.SuVar = false;

            KacakSayisi = 0;
            SuluEvSayisi = 0;

            Queue<Point> kuyruk = new Queue<Point>();
            kuyruk.Enqueue(depo);
            Borular[depo.X, depo.Y].SuVar = true;

            while (kuyruk.Count > 0)
            {
                Point p = kuyruk.Dequeue();
                Boru boru = Borular[p.X, p.Y];

                if (boru.Tip == HucreTipi.Ev)
                    SuluEvSayisi++;

                for (int i = 0; i < 4; i++)
                {
                    if (!boru.Yon[i])
                        continue;

                    int nx = p.X + dx[i];
                    int ny = p.Y + dy[i];

                    if (!BagliMi(p.X, p.Y, i))
                    {
                        KacakSayisi++;
                        continue;
                    }

                    if (!Borular[nx, ny].SuVar)
                    {
                        Borular[nx, ny].SuVar = true;
                        kuyruk.Enqueue(new Point(nx, ny));
                    }
                }
            }
        }

        // (x, y) karesindeki boru, verilen yöndeki komşusuyla birleşiyor mu?
        private bool BagliMi(int x, int y, int yon)
        {
            int nx = x + dx[yon];
            int ny = y + dy[yon];
            int tersYon = (yon + 2) % 4;
            return IcindeMi(nx, ny) && Borular[nx, ny].Yon[tersYon];
        }

        // İçinde su olan borunun ucu boşa bakıyorsa su kaçıyor demektir
        public bool KacakVarMi(int x, int y, int yon)
        {
            Boru b = Borular[x, y];
            return b.SuVar && b.Yon[yon] && !BagliMi(x, y, yon);
        }

        public bool BittiMi()
        {
            return SuluEvSayisi == EvSayisi;
        }
    }
}
