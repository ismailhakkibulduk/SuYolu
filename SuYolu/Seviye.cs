namespace SuYolu
{
    public class Seviye
    {
        public int No;
        public int Boyut;
        public int EvSayisi;
        public int Su;

        // seviyeler.txt dosyasını okur. Satır düzeni: no;boyut;ev sayısı;depodaki su
        public static List<Seviye> DosyadanOku()
        {
            string yol = Path.Combine(Application.StartupPath, "seviyeler.txt");

            // Dosya silinmişse varsayılan seviyelerle yeniden oluştur
            if (!File.Exists(yol))
            {
                using (StreamWriter sw = new StreamWriter(yol))
                {
                    sw.WriteLine("1;5;3;200");
                    sw.WriteLine("2;7;5;450");
                    sw.WriteLine("3;9;7;800");
                }
            }

            List<Seviye> seviyeler = new List<Seviye>();
            using (StreamReader sr = new StreamReader(yol))
            {
                string satir;
                while ((satir = sr.ReadLine()) != null)
                {
                    if (satir.Trim() == "")
                        continue;

                    string[] parca = satir.Split(';');
                    Seviye s = new Seviye();
                    s.No = int.Parse(parca[0]);
                    s.Boyut = int.Parse(parca[1]);
                    s.EvSayisi = int.Parse(parca[2]);
                    s.Su = int.Parse(parca[3]);
                    seviyeler.Add(s);
                }
            }
            return seviyeler;
        }
    }
}
