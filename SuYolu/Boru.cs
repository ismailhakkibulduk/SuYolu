namespace SuYolu
{
    public enum HucreTipi
    {
        Bos,
        Boru,
        Depo,
        Ev
    }

    // Haritadaki tek bir kare
    public class Boru
    {
        public HucreTipi Tip = HucreTipi.Bos;

        // Borunun hangi yönlere açık olduğu: 0 yukarı, 1 sağ, 2 aşağı, 3 sol
        public bool[] Yon = new bool[4];

        public bool SuVar = false;

        // Saat yönünde 90 derece döndürür (yukarı -> sağ -> aşağı -> sol)
        public void Dondur()
        {
            bool sol = Yon[3];
            Yon[3] = Yon[2];
            Yon[2] = Yon[1];
            Yon[1] = Yon[0];
            Yon[0] = sol;
        }
    }
}
