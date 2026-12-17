namespace VoiceGuard.Sınıflar;

/// <summary>Analiz motorunun verdiği sonuç (kayıt merkezine yazılmadan önceki hâli).</summary>
/// <param name="YapayOran">0 ile 1 arası; 1'e yakınsa ses yapay olabilir.</param>
/// <param name="Esik">Karar eşiği (0-1); oran bu değere eşit ya da büyükse "yapay olabilir" denir.</param>
/// <param name="Karar">Kullanıcıya gösterilen kısa karar metni.</param>
/// <param name="Motor">Sonucu üreten motorun adı (simülasyon mu, gerçek model mi).</param>
public sealed record AnalizSonucu(double YapayOran, double Esik, string Karar, string Motor);

/// <summary>Geçmişte saklanan tek bir analiz kaydı; JSON dosyasına bu biçimde yazılır.</summary>
public class AnalizKaydi
{
    // Kaydın benzersiz kimliği.
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    // Analizin yapıldığı an.
    public DateTime Tarih { get; set; } = DateTime.Now;
    // Listede görünen ad (dosya adı ya da "Mikrofon kaydı ...").
    public string KaynakAdi { get; set; } = "";
    // "Dosya" ya da "Kayıt".
    public string KaynakTuru { get; set; } = "";
    // Kayıt merkezindeki ses kopyasının dosya adı (dinlemek için).
    public string SesDosyasi { get; set; } = "";
    // Yapay olma oranı (0-1).
    public double YapayOran { get; set; }
    // O analizde kullanılan karar eşiği (0-1).
    public double Esik { get; set; }
    // Karar metni.
    public string Karar { get; set; } = "";
    // Sonucu üreten motor.
    public string Motor { get; set; } = "";
}
