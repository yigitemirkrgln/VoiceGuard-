// using: başka bir ad alanındaki sınıfları (burada AnaForm) uzun yazmadan kullanmamızı sağlar.
using VoiceGuard.Formlar;

// namespace (ad alanı): sınıfları gruplayan bir "kutu"dur; aynı isimli sınıfların karışmasını önler.
namespace VoiceGuard;

// internal: sadece bu proje içinde görünür. static: bu sınıftan nesne üretilmez, yalnızca başlangıç metodunu taşır.
internal static class Program
{
    // [STAThread]: pencere (Windows Forms) bileşenleri tek iş parçacığı modeliyle çalıştığı için zorunludur.
    [STAThread]
    // Main: programın giriş noktasıdır, uygulama çalışınca ilk bu metot çağrılır.
    private static void Main()
    {
        // ApplicationConfiguration.Initialize(): yüksek DPI, görsel stil ve varsayılan yazı tipi gibi ayarları tek seferde yapar.
        ApplicationConfiguration.Initialize();
        // Application.Run: ana pencereyi (AnaForm) açar ve pencere kapanana kadar tıklama gibi olayları dinler.
        Application.Run(new AnaForm());
    }
}
