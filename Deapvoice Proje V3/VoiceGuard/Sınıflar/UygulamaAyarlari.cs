// using System.Text.Json: nesneleri JSON metnine çevirmek (serileştirme) ve geri okumak için gereken sınıfları getirir.
using System.Text.Json;

// namespace: bu sınıf "Sınıflar" kutusunda yer alır.
namespace VoiceGuard.Sınıflar;

/// <summary>Kullanıcı ayarları. %AppData%\VoiceGuard\ayarlar.json dosyasında saklanır.</summary>
// public class: her yerden erişilebilir sınıf. Kullanıcının tüm tercihlerini tek nesnede toplar.
public class UygulamaAyarlari
{
    // string?: boş (null) olabilen metin; kullanıcı henüz mikrofon seçmediyse boş kalır. { get; set; }: otomatik özellik, okunabilir ve yazılabilir.
    public string? MikrofonAdi { get; set; }
    // int: tam sayı. "= 16000": başlangıç (varsayılan) değer; konuşma analizi için yaygın örnekleme hızı.
    public int OrneklemeHizi { get; set; } = 16000;
    // KanalSayisi: 1 = mono, 2 = stereo.
    public int KanalSayisi { get; set; } = 1;
    // Kayıt en fazla kaç saniye sürsün (varsayılan 60).
    public int MaksKayitSuresi { get; set; } = 60;
    // Hassasiyet: yapay sesi yakalama eşiği, 0-100 arası.
    public int Hassasiyet { get; set; } = 70;
    // bool: doğru/yanlış değeri. Kısa kayıtlarda uyarı gösterilsin mi?
    public bool KisaSesUyarisi { get; set; } = true;
    // Kayıt dosyası temizlenirken veya uygulama kapanırken silinsin mi?
    public bool KaydiAnalizdenSonraSil { get; set; } = true;

    // Henüz uygulanmayan ayarlar (arayüzde "yakında" olarak işaretli).
    // bool GurultuAzaltma: varsayılanı belirtilmediği için false (kapalı) başlar.
    public bool GurultuAzaltma { get; set; }
    // Analiz yöntemi kodu: "Local" yerel model demektir.
    public string AnalizYontemi { get; set; } = "Local";
    // Dil kodu: "tr" Türkçe.
    public string Dil { get; set; } = "tr";
    // Tema kimliği: "Acik" varsayılan temadır (TemaPaleti içindeki Kimlik ile eşleşir).
    public string Tema { get; set; } = "Acik";
    // Bulut analizinde göndermeden önce kullanıcıya sorulsun mu?
    public bool BulutOncesiOnayIste { get; set; } = true;
    // Analiz geçmişi saklansın mı?
    public bool GecmisiSakla { get; set; }

    // static: nesne gerektirmeden kullanılır. "=>": salt okunur özellik; Path.Combine klasör ve dosya adını doğru ayraçla (\) birleştirir.
    private static string DosyaYolu => Path.Combine(
        // Environment.GetFolderPath(ApplicationData): kullanıcıya özel AppData klasörünün yolunu verir; ayarlar buraya yazılır çünkü program klasörüne yazma izni olmayabilir.
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "VoiceGuard", "ayarlar.json");

    // Yukle: ayar dosyasını okuyup nesne döndürür. static olduğu için UygulamaAyarlari.Yukle() diye çağrılır.
    public static UygulamaAyarlari Yukle()
    {
        // try: içindeki kodda hata (istisna) olursa program çökmesin diye catch bloğuna geçilir.
        try
        {
            // File.Exists: dosya gerçekten var mı diye bakar; yoksa okumaya çalışmak hata verirdi.
            if (File.Exists(DosyaYolu))
            {
                // File.ReadAllText: dosyanın tüm metnini okur. JsonSerializer.Deserialize: JSON metnini UygulamaAyarlari nesnesine çevirir. var: tür derleyici tarafından bulunur.
                var yuklenen = JsonSerializer.Deserialize<UygulamaAyarlari>(File.ReadAllText(DosyaYolu));
                // null kontrolü: Deserialize bozuk/boş içerikte null döndürebilir.
                if (yuklenen != null)
                {
                    // Duzenle(): dosyadan gelen değerlerde geçersiz bir şey varsa düzeltir (elle bozulmuş dosyalara karşı koruma).
                    yuklenen.Duzenle();
                    // return: düzeltilmiş ayar nesnesini çağırana verir.
                    return yuklenen;
                }
            }
        }
        // catch ... when: yalnızca belirtilen hata türlerinde çalışır: IOException (dosya okuma sorunu), UnauthorizedAccessException (izin yok), JsonException (bozuk JSON).
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            // Bozuk veya okunamayan dosya: varsayılanlarla devam edilir.
        }
        // Dosya yoksa ya da okunamadıysa varsayılan değerli yeni ayar nesnesi döndürülür.
        return new UygulamaAyarlari();
    }

    // Kaydet: ayarları diske yazar; başarılıysa true, değilse false döner.
    public bool Kaydet()
    {
        try
        {
            // Directory.CreateDirectory: klasör yoksa oluşturur, varsa dokunmaz. GetDirectoryName: yoldan klasör kısmını ayıklar. "!": bu değerin null olmayacağını derleyiciye bildirir.
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);
            // JsonSerializer.Serialize(this): bu nesneyi JSON metnine çevirir. WriteIndented: okunabilir girintili yazar. File.WriteAllText: metni dosyaya yazar.
            File.WriteAllText(DosyaYolu, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
            // Yazma hatasız bittiyse true döner.
            return true;
        }
        // Diske yazma sırasında izin/dosya hatası olursa program çökmez.
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Başarısız olduğunu çağırana false ile bildirir (arayüz kullanıcıya mesaj gösterir).
            return false;
        }
    }

    // VarsayilanaDon: tüm ayarları fabrika değerlerine döndürür.
    public void VarsayilanaDon()
    {
        // new UygulamaAyarlari(): sınıfın varsayılan değerlerle yeni bir kopyası; karşılaştırma kaynağı olarak kullanılır.
        var varsayilanlar = new UygulamaAyarlari();
        // typeof(...).GetProperties(): yansıma (reflection) ile sınıfın tüm özelliklerini listeler; foreach her biri için döner. Böylece yeni ayar eklense bile bu kod değişmez.
        foreach (var p in typeof(UygulamaAyarlari).GetProperties())
            // CanWrite: özellik yazılabilir mi? Salt okunur olanlar atlanır.
            if (p.CanWrite)
                // SetValue/GetValue: özelliğin değerini okur ve bu nesneye yazar (varsayılan kopyadan).
                p.SetValue(this, p.GetValue(varsayilanlar));
    }

    // Duzenle: geçersiz ayar değerlerini güvenli aralığa çeker.
    public void Duzenle()
    {
        // Any (LINQ): listede koşula uyan en az bir tema var mı? Yoksa (!) tema "Acik" yapılır. "=>" burada bir ad-vermeyen küçük metottur (lambda).
        if (!TemaPaleti.Hepsi.Any(t => t.Kimlik == Tema)) Tema = "Acik";
        // Math.Clamp(değer, 0, 100): değeri 0 ile 100 arasına sıkıştırır; 150 gelirse 100 olur.
        Hassasiyet = Math.Clamp(Hassasiyet, 0, 100);
        // Örnekleme hızı yalnızca 16000 veya 44100 olabilir; başka değer gelirse 16000 yapılır.
        if (OrneklemeHizi != 16000 && OrneklemeHizi != 44100) OrneklemeHizi = 16000;
        // Üçlü operatör (koşul ? a : b): hız 44100 ise 2 kanal (stereo), değilse 1 kanal (mono).
        KanalSayisi = OrneklemeHizi == 44100 ? 2 : 1;
        // "is not (30 or 60 or 120)": değer bu üç seçenekten biri değilse varsayılan 60 yapılır.
        if (MaksKayitSuresi is not (30 or 60 or 120)) MaksKayitSuresi = 60;
    }
}
