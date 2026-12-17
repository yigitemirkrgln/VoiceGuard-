using VoiceGuard.Formlar;
using VoiceGuard.Sınıflar;

namespace VoiceGuard;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // Yüksek DPI, görsel stil ve varsayılan yazı tipi ayarları.
        ApplicationConfiguration.Initialize();

        // Kayıt merkezi: kullanıcılar, geçmiş ve misafir kotası burada.
        var merkez = new KayitMerkezi();
        var hedef = GirisHedefi.Giris;
        // Misafir hakkı önceki oturumda bittiyse giriş ekranı bunu en başta söyler.
        string? bilgi = merkez.MisafirKotasi.Doldu
            ? "Misafir test hakkınız doldu. Devam etmek için kayıt olun veya giriş yapın."
            : null;

        // Döngü: ana pencere "çıkış" ya da "misafir hakkı bitti" ile kapanırsa giriş ekranı yeniden açılır.
        while (true)
        {
            // Giriş ekranı da kayıtlı temayla açılsın.
            Arayuz.Palet = TemaPaleti.Bul(UygulamaAyarlari.Yukle().Tema);

            Oturum? oturum;
            using (var giris = new GirisFormu(merkez, hedef, bilgi))
            {
                // Giriş penceresi iptal edilirse (X) uygulama kapanır.
                if (giris.ShowDialog() != DialogResult.OK) break;
                oturum = giris.Oturum;
            }
            if (oturum == null) break;

            var ana = new AnaForm(oturum, merkez);
            // Run: ana pencere kapanana kadar uygulamayı çalıştırır.
            Application.Run(ana);

            // Normal kapanış ise döngü biter; yönlendirme varsa giriş ekranı o sekmeyle açılır.
            hedef = ana.YenidenGirisHedefi;
            if (hedef == GirisHedefi.Yok) break;
            bilgi = oturum.MisafirMi && merkez.MisafirKotasi.Doldu
                ? "Misafir test hakkınız doldu. Devam etmek için kayıt olun veya giriş yapın."
                : null;
        }
    }
}
