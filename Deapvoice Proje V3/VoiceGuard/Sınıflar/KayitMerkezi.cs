using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace VoiceGuard.Sınıflar;

/// <summary>
/// JSON tabanlı kayıt merkezi: kullanıcı hesapları ve her kullanıcının analiz geçmişi (ses kopyalarıyla) burada tutulur.
/// Klasör: %AppData%\VoiceGuard\KayitMerkezi
/// </summary>
public sealed class KayitMerkezi
{
    // kullanicilar.json dosyasının içeriği.
    private sealed class KullaniciListesi { public List<Kullanici> Kullanicilar { get; set; } = new(); }
    // gecmis_{id}.json dosyasının içeriği.
    private sealed class GecmisListesi { public List<AnalizKaydi> Kayitlar { get; set; } = new(); }

    private const int ParolaTekrarSayisi = 100_000;
    private readonly string kok;

    /// <summary>Misafir test hakkını yöneten nesne.</summary>
    public MisafirKotasi MisafirKotasi { get; }

    // Varsayılan konum: kullanıcının AppData klasörü.
    public KayitMerkezi() : this(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "VoiceGuard", "KayitMerkezi"))
    {
    }

    public KayitMerkezi(string kokKlasor)
    {
        kok = kokKlasor;
        // Klasör yoksa oluşturulur.
        Directory.CreateDirectory(kok);
        MisafirKotasi = new MisafirKotasi(kok);
    }

    private string KullanicilarYolu => Path.Combine(kok, "kullanicilar.json");
    private string GecmisYolu(string kullaniciId) => Path.Combine(kok, $"gecmis_{kullaniciId}.json");
    private string SesKlasoru(string kullaniciId) => Path.Combine(kok, "Sesler", kullaniciId);

    // ---------- Hesaplar ----------

    /// <summary>Yeni hesap açar. Başarılıysa kullanıcıyı, değilse kullanıcıya gösterilecek hata metnini döndürür.</summary>
    public (Kullanici? Kullanici, string? Hata) KayitOl(string kullaniciAdi, string parola, string parolaTekrar)
    {
        // Baştaki ve sondaki boşlukları at.
        kullaniciAdi = kullaniciAdi.Trim();
        if (kullaniciAdi.Length < 3 || kullaniciAdi.Length > 20)
            return (null, "Kullanıcı adı 3-20 karakter olmalıdır.");
        // Regex: yalnızca harf (\p{L}), rakam (\p{N}), nokta, alt çizgi ve tireye izin verir (Türkçe harfler dahil).
        if (!Regex.IsMatch(kullaniciAdi, @"^[\p{L}\p{N}._-]+$"))
            return (null, "Kullanıcı adında yalnızca harf, rakam, nokta, alt çizgi ve tire kullanılabilir.");
        if (parola.Length < 6)
            return (null, "Parola en az 6 karakter olmalıdır.");
        if (parola != parolaTekrar)
            return (null, "Parolalar eşleşmiyor.");

        var liste = JsonDeposu.Oku<KullaniciListesi>(KullanicilarYolu) ?? new KullaniciListesi();
        // Aynı ad (büyük/küçük harf fark etmeksizin) varsa reddet.
        if (liste.Kullanicilar.Any(k => string.Equals(k.KullaniciAdi, kullaniciAdi, StringComparison.OrdinalIgnoreCase)))
            return (null, "Bu kullanıcı adı zaten alınmış.");

        // 16 baytlık rastgele tuz üret; parola tuzla birlikte özetlenir.
        byte[] tuz = RandomNumberGenerator.GetBytes(16);
        var kullanici = new Kullanici
        {
            KullaniciAdi = kullaniciAdi,
            ParolaTuzu = Convert.ToBase64String(tuz),
            ParolaOzeti = Convert.ToBase64String(Ozetle(parola, tuz, ParolaTekrarSayisi)),
            Iterasyon = ParolaTekrarSayisi
        };
        liste.Kullanicilar.Add(kullanici);

        try
        {
            JsonDeposu.Yaz(KullanicilarYolu, liste);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return (null, "Kayıt dosyasına yazılamadı. Disk izinlerini kontrol edin.");
        }
        return (kullanici, null);
    }

    /// <summary>Kullanıcı adı ve parolayı doğrular.</summary>
    public (Kullanici? Kullanici, string? Hata) GirisYap(string kullaniciAdi, string parola)
    {
        // Hangisinin yanlış olduğu söylenmez; kötü niyetli kişiye ipucu verilmez.
        const string genelHata = "Kullanıcı adı veya parola hatalı.";
        kullaniciAdi = kullaniciAdi.Trim();

        var liste = JsonDeposu.Oku<KullaniciListesi>(KullanicilarYolu) ?? new KullaniciListesi();
        var kullanici = liste.Kullanicilar.FirstOrDefault(
            k => string.Equals(k.KullaniciAdi, kullaniciAdi, StringComparison.OrdinalIgnoreCase));
        if (kullanici == null) return (null, genelHata);

        try
        {
            byte[] beklenen = Convert.FromBase64String(kullanici.ParolaOzeti);
            byte[] hesaplanan = Ozetle(parola, Convert.FromBase64String(kullanici.ParolaTuzu), kullanici.Iterasyon);
            // FixedTimeEquals: karşılaştırma süresi içeriğe bağlı değildir (zamanlama saldırılarına karşı).
            return CryptographicOperations.FixedTimeEquals(beklenen, hesaplanan)
                ? (kullanici, null)
                : (null, genelHata);
        }
        catch (FormatException)
        {
            // Dosya elle bozulduysa Base64 okunamaz.
            return (null, genelHata);
        }
    }

    // PBKDF2: parolayı tuz ve binlerce tekrarla özetleyen, parola saklamak için önerilen yöntem.
    private static byte[] Ozetle(string parola, byte[] tuz, int tekrar) =>
        Rfc2898DeriveBytes.Pbkdf2(parola, tuz, tekrar, HashAlgorithmName.SHA256, 32);

    // ---------- Geçmiş ----------

    /// <summary>Kullanıcının kayıtlarını (en yeni üstte) döndürür.</summary>
    public List<AnalizKaydi> GecmisiOku(string kullaniciId) =>
        (JsonDeposu.Oku<GecmisListesi>(GecmisYolu(kullaniciId)) ?? new GecmisListesi()).Kayitlar;

    /// <summary>Sesin bir kopyasını saklar ve sonucu geçmiş JSON dosyasına ekler.</summary>
    public AnalizKaydi GecmiseEkle(string kullaniciId, string kaynakDosya, string kaynakAdi, string kaynakTuru, AnalizSonucu sonuc)
    {
        string klasor = SesKlasoru(kullaniciId);
        Directory.CreateDirectory(klasor);
        // Kopya adı rastgele olur; orijinal ad çakışmaz ve yol bilgisi sızmaz.
        string kopyaAdi = Guid.NewGuid().ToString("N") + Path.GetExtension(kaynakDosya).ToLowerInvariant();
        string kopyaYolu = Path.Combine(klasor, kopyaAdi);
        File.Copy(kaynakDosya, kopyaYolu);

        try
        {
            var kayit = new AnalizKaydi
            {
                KaynakAdi = kaynakAdi,
                KaynakTuru = kaynakTuru,
                SesDosyasi = kopyaAdi,
                YapayOran = sonuc.YapayOran,
                Esik = sonuc.Esik,
                Karar = sonuc.Karar,
                Motor = sonuc.Motor
            };
            var liste = JsonDeposu.Oku<GecmisListesi>(GecmisYolu(kullaniciId)) ?? new GecmisListesi();
            // En yeni kayıt listenin başına eklenir.
            liste.Kayitlar.Insert(0, kayit);
            JsonDeposu.Yaz(GecmisYolu(kullaniciId), liste);
            return kayit;
        }
        catch
        {
            // JSON yazılamazsa sahipsiz kalan ses kopyası silinir.
            SilmeyiDene(kopyaYolu);
            throw;
        }
    }

    /// <summary>Kaydın ses kopyasının tam yolu.</summary>
    public string SesYolu(string kullaniciId, AnalizKaydi kayit) => Path.Combine(SesKlasoru(kullaniciId), kayit.SesDosyasi);

    /// <summary>Tek bir kaydı ve ses kopyasını siler.</summary>
    public void KaydiSil(string kullaniciId, string kayitId)
    {
        var liste = JsonDeposu.Oku<GecmisListesi>(GecmisYolu(kullaniciId));
        var kayit = liste?.Kayitlar.FirstOrDefault(k => k.Id == kayitId);
        if (liste == null || kayit == null) return;

        liste.Kayitlar.Remove(kayit);
        JsonDeposu.Yaz(GecmisYolu(kullaniciId), liste);
        SilmeyiDene(SesYolu(kullaniciId, kayit));
    }

    /// <summary>Kullanıcının tüm geçmişini ve ses kopyalarını siler.</summary>
    public void GecmisiTemizle(string kullaniciId)
    {
        SilmeyiDene(GecmisYolu(kullaniciId));
        try
        {
            string klasor = SesKlasoru(kullaniciId);
            if (Directory.Exists(klasor)) Directory.Delete(klasor, true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Bir ses dosyası kullanımdaysa silinemeyebilir; JSON zaten silindiği için liste boş görünür.
        }
    }

    private static void SilmeyiDene(string yol)
    {
        try { File.Delete(yol); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }
}
