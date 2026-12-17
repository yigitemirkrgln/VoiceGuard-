namespace VoiceGuard.Sınıflar;

/// <summary>Misafirlerin yapabileceği test sayısını sayar; sayı misafir.json dosyasında saklanır (uygulama kapansa da sıfırlanmaz).</summary>
public sealed class MisafirKotasi
{
    // Misafirin toplam test hakkı.
    public const int Limit = 5;

    // JSON'a yazılan veri biçimi.
    private sealed class KotaVerisi { public int KullanilanTest { get; set; } }

    private readonly string dosyaYolu;

    // Şimdiye kadar yapılan test sayısı.
    public int Kullanilan { get; private set; }
    // Kalan hak (negatif olmaz).
    public int Kalan => Math.Max(0, Limit - Kullanilan);
    // Hak bittiyse true.
    public bool Doldu => Kalan == 0;

    public MisafirKotasi(string kokKlasor)
    {
        dosyaYolu = Path.Combine(kokKlasor, "misafir.json");
        // Kayıtlı sayıyı oku; dosya yoksa ya da bozuksa 0 kabul edilir.
        var veri = JsonDeposu.Oku<KotaVerisi>(dosyaYolu);
        Kullanilan = Math.Clamp(veri?.KullanilanTest ?? 0, 0, Limit);
    }

    /// <summary>Bir test yapıldığında sayacı artırır ve diske yazar.</summary>
    public void TestYapildi()
    {
        // Sayaç Limit'i geçmesin.
        Kullanilan = Math.Min(Limit, Kullanilan + 1);
        try
        {
            JsonDeposu.Yaz(dosyaYolu, new KotaVerisi { KullanilanTest = Kullanilan });
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Yazılamazsa sayaç bu oturumda bellekte geçerli kalır.
        }
    }
}
