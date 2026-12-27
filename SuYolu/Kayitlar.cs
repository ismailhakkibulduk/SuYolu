namespace SuYolu
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string Ad { get; set; }
    }

    public class Skor
    {
        public string Oyuncu { get; set; }
        public int Seviye { get; set; }
        public int Puan { get; set; }
        public int Hamle { get; set; }
        public string Tarih { get; set; }
    }
}
