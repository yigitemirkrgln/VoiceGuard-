namespace VoiceGuard.Sınıflar;

/// <summary>Giriş / kayıt ekranından sonra nereye yönlendirileceğini belirtir.</summary>
public enum GirisHedefi { Yok, Giris, Kayit }

/// <summary>Şu an uygulamayı kullanan kişi: kayıtlı üye ya da misafir.</summary>
public sealed class Oturum
{
    // Üye ise kullanıcı bilgisi; misafirse null.
    public Kullanici? Kullanici { get; }
    // Kullanıcı yoksa misafirdir.
    public bool MisafirMi => Kullanici == null;
    // Üstte gösterilecek ad.
    public string GorunenAd => Kullanici?.KullaniciAdi ?? "Misafir";

    // Dışarıdan doğrudan oluşturulmasın diye yapıcı özel; aşağıdaki iki hazır metot kullanılır.
    private Oturum(Kullanici? kullanici) => Kullanici = kullanici;

    public static Oturum Misafir() => new(null);
    public static Oturum Uye(Kullanici kullanici) => new(kullanici);
}
