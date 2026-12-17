using System.Text.Json;

namespace VoiceGuard.Sınıflar;

/// <summary>JSON dosyalarını güvenli biçimde okuyup yazan ortak yardımcı (kayıt merkezinin temeli).</summary>
internal static class JsonDeposu
{
    // Çıktı JSON'u okunabilir (girintili) olsun diye seçenek bir kez oluşturulur.
    private static readonly JsonSerializerOptions Secenekler = new() { WriteIndented = true };

    /// <summary>Dosyayı okuyup T türüne çevirir; dosya yoksa ya da bozuksa null döner.</summary>
    public static T? Oku<T>(string yol) where T : class
    {
        try
        {
            // Dosya yoksa okunacak bir şey yoktur.
            if (!File.Exists(yol)) return null;
            // ReadAllText metni okur, Deserialize JSON'u nesneye çevirir.
            return JsonSerializer.Deserialize<T>(File.ReadAllText(yol));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            // Okunamayan ya da bozuk dosya: çağıran taraf boş veriyle devam eder.
            return null;
        }
    }

    /// <summary>Veriyi JSON olarak yazar. Önce geçici dosyaya yazılır, sonra yer değiştirilir (yarım dosya kalmasın diye).</summary>
    public static void Yaz<T>(string yol, T veri)
    {
        // Klasör yoksa oluşturulur.
        Directory.CreateDirectory(Path.GetDirectoryName(yol)!);
        // Geçici dosya adı: asıl ad + ".tmp".
        string gecici = yol + ".tmp";
        // Önce geçici dosyaya yazılır; elektrik kesilse bile asıl dosya bozulmaz.
        File.WriteAllText(gecici, JsonSerializer.Serialize(veri, Secenekler));
        // Move (üzerine yazarak): geçici dosya asıl dosyanın yerine geçer.
        File.Move(gecici, yol, true);
    }
}
