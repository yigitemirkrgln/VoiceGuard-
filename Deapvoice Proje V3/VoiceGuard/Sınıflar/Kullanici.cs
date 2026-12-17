namespace VoiceGuard.Sınıflar;

/// <summary>Kayıtlı bir kullanıcı. Parola düz metin saklanmaz; tuzlu PBKDF2 özeti saklanır.</summary>
public class Kullanici
{
    // Benzersiz kimlik: geçmiş dosyasının adında kullanılır ("N" biçimi tire içermez).
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    // Kullanıcının seçtiği ad.
    public string KullaniciAdi { get; set; } = "";
    // Her kullanıcıya özel rastgele tuz (Base64 metin); aynı parolalar farklı özet üretir.
    public string ParolaTuzu { get; set; } = "";
    // Parolanın tek yönlü özeti (Base64); parola bundan geri elde edilemez.
    public string ParolaOzeti { get; set; } = "";
    // PBKDF2 tekrar sayısı; yüksek olması kaba kuvvet denemelerini yavaşlatır.
    public int Iterasyon { get; set; } = 100_000;
    // Hesabın oluşturulma zamanı.
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
}
