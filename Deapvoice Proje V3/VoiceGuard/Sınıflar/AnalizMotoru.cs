using System.Security.Cryptography;

namespace VoiceGuard.Sınıflar;

/// <summary>Ses analizi yapan her motorun uyması gereken sözleşme. Gerçek model bağlanınca bu arayüz uygulanır.</summary>
public interface IAnalizMotoru
{
    // Motorun kullanıcıya gösterilecek adı.
    string Ad { get; }
    // true ise sonuç gerçek bir modelden gelir; false ise demo/simülasyondur.
    bool GercekModelMi { get; }
    // Dosyayı analiz eder; hassasiyet 0-100 arasıdır (eşiği belirler).
    AnalizSonucu Analiz(string dosyaYolu, int hassasiyet);
}

/// <summary>
/// GERÇEK MODEL DEĞİLDİR. Dosya içeriğinden deterministik (aynı dosya = aynı sonuç) bir sayı üretir.
/// Kayıt merkezini ve arayüzü denemek içindir; sahte ses tespiti yapmaz.
/// </summary>
public sealed class SimulasyonMotoru : IAnalizMotoru
{
    public string Ad => "Simülasyon (gerçek model değil)";
    public bool GercekModelMi => false;

    public AnalizSonucu Analiz(string dosyaYolu, int hassasiyet)
    {
        // Dosyayı salt okunur açar; başka program kullanıyorsa da okunabilsin diye ReadWrite paylaşımı verilir.
        using var akis = new FileStream(dosyaYolu, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        // En fazla ilk 1 MB okunur (büyük dosyalarda hızlı kalmak için).
        byte[] tampon = new byte[1024 * 1024];
        int okunan = akis.Read(tampon, 0, tampon.Length);
        // SHA-256: içerikten sabit uzunlukta bir "parmak izi" üretir; aynı içerik her zaman aynı izi verir.
        byte[] iz = SHA256.HashData(tampon.AsSpan(0, okunan));
        // İzin ilk 4 baytı 0-1 arası bir orana çevrilir.
        double oran = BitConverter.ToUInt32(iz, 0) / (double)uint.MaxValue;
        // Hassasiyet yükseldikçe eşik düşer: daha fazla ses "yapay olabilir" diye işaretlenir.
        double esik = (100 - Math.Clamp(hassasiyet, 0, 100)) / 100.0;
        // Oran eşiğe eşit ya da büyükse yapay olabilir.
        string karar = oran >= esik ? "Yapay olabilir" : "Doğal görünüyor";
        return new AnalizSonucu(oran, esik, karar, Ad);
    }
}
