# Su Yolu

C# Windows Forms ile yapılmış boru döndürme bulmacası. Amaç, depodaki su bitmeden
boruları çevirip bütün evlere su ulaştırmak ve su kaçaklarını önlemek.

- Kayıt / giriş (SQLite)
- 3 seviye (5x5, 7x7, 9x9), seviyeler sırayla açılır
- Puan = kalan su x seviye
- Skor tablosu, puan grafiği (Chart), skorları dosyaya kaydetme
- Seviye ayarları `seviyeler.txt` dosyasından okunur

## Çalıştırma

.NET 8 SDK gerekir. `SuYolu.sln` Visual Studio 2022 ile açılabilir ya da:

    dotnet run --project SuYolu
