// namespace: bu sınıf "Sınıflar" kutusunda yer alır.
namespace VoiceGuard.Sınıflar;

// public static class: her yerden erişilir ve nesne üretilmez; sadece yardımcı metotlar barındırır (SesDosyasiDogrulayici.Dogrula(...) gibi).
public static class SesDosyasiDogrulayici
{
    // static readonly string[]: değiştirilemeyen metin dizisi. Kabul edilen dosya uzantılarının listesidir.
    public static readonly string[] DesteklenenUzantilar = { ".wav", ".mp3", ".flac", ".ogg", ".m4a" };
    // const long: derleme anında sabit büyük tam sayı. 50L * 1024 * 1024 = 50 megabayt (L harfi sayının long olduğunu belirtir).
    public const long MaksDosyaBayt = 50L * 1024 * 1024;

    /// <summary>Dosya geçerliyse null, değilse kullanıcıya gösterilecek hata mesajını döndürür.</summary>
    // string?: dosya geçerliyse null (hata yok), değilse hata mesajı döner. Böylece tek değerle hem sonuç hem mesaj taşınır.
    public static string? Dogrula(string yol)
    {
        // try: dosya işlemlerinde beklenmedik hata olursa program çökmesin diye korumaya alır.
        try
        {
            // FileInfo: dosya hakkında (boyut, uzantı, var mı) bilgi veren sınıf. Dosyayı açmaz, sadece bilgisini okur.
            var bilgi = new FileInfo(yol);
            // Extension uzantıyı verir (".WAV" gibi); ToLowerInvariant küçük harfe çevirir ki ".WAV" ile ".wav" aynı sayılsın. Invariant: dil ayarından (Türkçe İ/ı sorunu) etkilenmez.
            string uzanti = bilgi.Extension.ToLowerInvariant();

            // Exists: dosya gerçekten var mı? "!" işareti "değilse" anlamına gelir. return: metodu hemen bitirip hata mesajını döndürür.
            if (!bilgi.Exists) return "Dosya bulunamadı.";
            // Contains: listede bu uzantı var mı? Yoksa desteklenmeyen türdür.
            if (!DesteklenenUzantilar.Contains(uzanti))
                // $"...{uzanti}...": metin içine değişken değeri yerleştiren enterpolasyonlu metin.
                return $"Desteklenmeyen dosya türü: {uzanti}. Desteklenenler: WAV, MP3, FLAC, OGG, M4A.";
            // Length: dosya boyutu (bayt). Sıfırsa dosya boştur, analiz edilecek içerik yoktur.
            if (bilgi.Length == 0) return "Dosya boş.";
            // Dosya 50 MB sınırını aşıyorsa reddedilir; çok büyük dosya belleği ve süreyi zorlar.
            if (bilgi.Length > MaksDosyaBayt) return "Dosya çok büyük (en fazla 50 MB).";
            // ImzaGecerliMi: dosyanın içine bakıp gerçekten seçilen formatta mı diye kontrol eder (adı .wav yapılmış başka dosyayı yakalar).
            if (!ImzaGecerliMi(bilgi.FullName, uzanti)) return "Dosya içeriği seçilen ses biçimiyle uyuşmuyor.";
            // Hiçbir sorun bulunmadıysa null döner: "hata yok" demektir.
            return null;
        }
        // catch ... when: yalnızca dosya okuma (IOException) veya izin (UnauthorizedAccessException) hatalarında çalışır.
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Kullanıcıya anlaşılır bir mesaj verilir; teknik hata metni gösterilmez.
            return "Dosya okunamadı. Başka bir program kullanıyor veya erişim izni yok.";
        }
        // Genel catch: yukarıda öngörülmeyen diğer tüm hatalar için son güvenlik ağıdır.
        catch (Exception)
        {
            // Genel hata mesajı döner.
            return "Dosya okunamadı.";
        }
    }

    // Uzantıya güvenmeden dosyanın ilk baytlarına bakar.
    // private static: sadece bu sınıf içinde, nesnesiz kullanılır. bool: doğru/yanlış döner.
    private static bool ImzaGecerliMi(string yol, string uzanti)
    {
        // Span<byte>: bellekte bir bayt aralığına güvenli erişim sağlar. stackalloc: 12 baytlık geçici alanı hızlıca ayırır (çöp toplayıcıyı yormaz). h: dosyanın ilk baytları.
        Span<byte> h = stackalloc byte[12];
        // FileStream: dosyayı bayt bayt okumak için açar. FileAccess.Read: sadece okuma. FileShare.ReadWrite: başka program dosyayı kullanırken de okunabilsin. using var: iş bitince dosya otomatik kapatılır.
        using var akis = new FileStream(yol, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        // Read(h): dosyanın ilk baytlarını h içine okur ve gerçekten okunan bayt sayısını (n) döndürür.
        int n = akis.Read(h);
        // 4 bayttan azı okunduysa imza kontrolü yapılamaz; geçersiz sayılır.
        if (n < 4) return false;

        // switch ifadesi: uzantıya göre uygun kontrolü seçer. Bütün formatlar kendi "imza" baytlarıyla başlar.
        return uzanti switch
        {
            // WAV dosyaları "RIFF" harfleriyle başlar. Harf ('R') aslında sayı olarak karşılaştırılır; && "ve" demektir.
            ".wav" => n >= 12 && h[0] == 'R' && h[1] == 'I' && h[2] == 'F' && h[3] == 'F'
                      // WAV'ın 8-11. baytları "WAVE" yazar; ikisi birden doğruysa dosya gerçek WAV'dır.
                      && h[8] == 'W' && h[9] == 'A' && h[10] == 'V' && h[11] == 'E',
            // MP3 genellikle "ID3" etiketiyle başlar...
            ".mp3" => (h[0] == 'I' && h[1] == 'D' && h[2] == '3')
                      // ...ya da ses karesi eşleşme (sync) baytıyla: ilk bayt 0xFF, ikinci baytın üst 3 biti 1 olmalıdır (& bit maskesi bunu ölçer). "||" "veya" demektir.
                      || (h[0] == 0xFF && (h[1] & 0xE0) == 0xE0),
            // FLAC dosyaları "fLaC" ile başlar.
            ".flac" => h[0] == 'f' && h[1] == 'L' && h[2] == 'a' && h[3] == 'C',
            // OGG dosyaları "OggS" ile başlar.
            ".ogg" => h[0] == 'O' && h[1] == 'g' && h[2] == 'g' && h[3] == 'S',
            // M4A dosyalarında 4. baytından itibaren "ftyp" yazar (MP4 kap yapısı).
            ".m4a" => n >= 8 && h[4] == 'f' && h[5] == 't' && h[6] == 'y' && h[7] == 'p',
            // _ => false: yukarıdaki hiçbir uzantı değilse geçersiz say (varsayılan durum).
            _ => false
        };
    }
}
