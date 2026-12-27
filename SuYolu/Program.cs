namespace SuYolu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Veritabani.TablolariOlustur();
            Application.Run(new GirisForm());
        }
    }
}
