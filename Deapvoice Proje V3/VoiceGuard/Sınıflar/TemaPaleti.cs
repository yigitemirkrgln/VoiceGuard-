// namespace: bu sınıf "Sınıflar" kutusunda yer alır.
namespace VoiceGuard.Sınıflar;

/// <summary>
/// Bir temanın renk takımı. Tema değişirken eski paletteki her renk yeni paletteki karşılığıyla
/// değiştirildiği için, bir palet içindeki roller birbirinden farklı renkte olmalıdır
/// (aynı renk iki role denk gelirse otomatik olarak çok az kaydırılır).
/// </summary>
// internal sealed class: sadece bu projede görünür, türetilemez. Bir temanın bütün renklerini tek yerde tutar.
internal sealed class TemaPaleti
{
    // Color[]: renk dizisi. readonly: yalnızca yapıcı metotta atanabilir, sonradan değiştirilemez.
    private readonly Color[] renkler;

    // Kimlik: ayar dosyasında saklanan kısa isim (örn. "Koyu"). "{ get; }": sadece okunur özellik.
    public string Kimlik { get; }
    // Ad: kullanıcıya gösterilen isim (örn. "Gün Batımı").
    public string Ad { get; }
    // IReadOnlyList<Color>: renk listesini dışarıya yalnızca okunabilir verir; dışarıdan değiştirilmesini önler.
    public IReadOnlyList<Color> Renkler => renkler;

    // Zemin: sayfa arka planı. Aşağıdaki her özellik, dizideki belirli sıradaki rengi anlamlı bir isimle verir (renkler[0] gibi).
    public Color Zemin => renkler[0];
    // Kart: kartların, kutuların ve sekme çubuğunun rengi.
    public Color Kart => renkler[1];
    // Birincil: başlık bandı ve ana düğmelerin arka planı.
    public Color Birincil => renkler[2];
    // OnRenk: koyu zeminler üzerindeki yazı rengi (genelde beyaz).
    public Color OnRenk => renkler[3];
    // BaslikAlt: başlık bandındaki alt başlığın rengi.
    public Color BaslikAlt => renkler[4];
    // Yazi: ana yazı rengi.
    public Color Yazi => renkler[5];
    // Soluk: ikincil, açıklama niteliğindeki yazı rengi.
    public Color Soluk => renkler[6];
    // Vurgu: seçili sekme çizgisi ve seviye çubuğu gibi vurgu rengi.
    public Color Vurgu => renkler[7];
    // Kenarlik: ince ayırıcı çizgi rengi.
    public Color Kenarlik => renkler[8];
    // Basari: "başarılı" mesaj rengi (yeşil).
    public Color Basari => renkler[9];
    // Tehlike: hata mesajlarının yazı rengi (kırmızı).
    public Color Tehlike => renkler[10];
    // Uyari: uyarı mesajı rengi (turuncu/sarı).
    public Color Uyari => renkler[11];
    // SegmentZemin: "Dosya Yükle / Ses Kaydet" geçiş çubuğunun zemini.
    public Color SegmentZemin => renkler[12];
    // SegmentPasif: seçili olmayan segmentin yazı rengi.
    public Color SegmentPasif => renkler[13];
    // PasifZemin: devre dışı düğmenin arka planı.
    public Color PasifZemin => renkler[14];
    // PasifYazi: devre dışı düğmenin yazı rengi.
    public Color PasifYazi => renkler[15];
    // Giris: açılır liste (ComboBox) arka planı.
    public Color Giris => renkler[16];
    // DugmeKenar: ikincil düğmelerin kenarlık rengi.
    public Color DugmeKenar => renkler[17];
    // TehlikeDugme: kırmızı düğmenin arka planı; yazı için ayrı Tehlike rengi olduğundan iki rol ayrı tutuldu (koyu temada okunabilirlik için).
    public Color TehlikeDugme => renkler[18];

    // Sıra: Zemin, Kart, Birincil, OnRenk, BaslikAlt, Yazi, Soluk, Vurgu, Kenarlik, Basari, Tehlike,
    //       Uyari, SegmentZemin, SegmentPasif, PasifZemin, PasifYazi, Giris, DugmeKenar, TehlikeDugme
    // private static readonly: sınıf yüklenirken bir kez oluşturulan, sabit tema nesnesi. new(...): sınıfın yapıcısını çağırır; renkler sırayla verilir ("#RRGGBB" 16'lık renk kodu).
    private static readonly TemaPaleti Acik = new("Acik", "Açık",
        "#F5F7FA", "#FFFFFF", "#182642", "#FFFFFF", "#C3CCE0", "#182642", "#5A6478", "#3B6FE0", "#D6DCE8",
        "#1E823C", "#B3261E", "#965A00", "#E4E8F0", "#3A4A68", "#C9D1E0", "#5A6882", "#FFFFFF", "#9AA8C4", "#B3261E");

    // Koyu tema: koyu gri zemin, mavi vurgu.
    private static readonly TemaPaleti Koyu = new("Koyu", "Koyu",
        "#12151C", "#1C212B", "#2F4A8A", "#FFFFFF", "#B8C4E0", "#E8ECF4", "#9AA5BC", "#6B9BFF", "#333B4B",
        "#4CC27A", "#FF7A6E", "#F0B24A", "#262C38", "#B0BAD0", "#2A303C", "#6E788C", "#242A36", "#465066", "#C8372D");

    // Okyanus teması: açık mavi zemin, turkuaz vurgu.
    private static readonly TemaPaleti Okyanus = new("Okyanus", "Okyanus",
        "#EAF4F8", "#FFFFFF", "#0B5C7A", "#FFFFFF", "#BFE3EF", "#0A2F40", "#4F6B78", "#0E9AB8", "#C5DDE6",
        "#187A4B", "#B3261E", "#8A5600", "#D5E8F0", "#24586B", "#BCD4DE", "#476874", "#FFFFFF", "#7FA9BA", "#B3261E");

    // Orman teması: açık yeşil zemin, yeşil vurgu.
    private static readonly TemaPaleti Orman = new("Orman", "Orman",
        "#F1F6F0", "#FFFFFF", "#2D5A3D", "#FFFFFF", "#CFE5D3", "#15301F", "#56695C", "#3E9B5F", "#D1DFD3",
        "#1F7A3A", "#B3261E", "#8F5A00", "#DDE9DE", "#31533D", "#C6D6C8", "#52685A", "#FFFFFF", "#8FAE97", "#B3261E");

    // Gün Batımı teması: koyu mor zemin, turuncu vurgu.
    private static readonly TemaPaleti GunBatimi = new("GunBatimi", "Gün Batımı",
        "#1F1730", "#2A2040", "#7A3FA0", "#FFFFFF", "#E3CDF2", "#F4EAFB", "#B8A6CC", "#FF8A4C", "#41345C",
        "#5FD08A", "#FF7A8C", "#FFC15E", "#352A4F", "#CDBBE0", "#3A2E55", "#8B7BA3", "#32274A", "#5C4C7C", "#C73350");

    // Hepsi: tüm temaların listesi; ayarlar ekranındaki liste ve tema arama buradan beslenir. new[] { ... }: dizi oluşturur.
    public static readonly IReadOnlyList<TemaPaleti> Hepsi = new[] { Acik, Koyu, Okyanus, Orman, GunBatimi };

    // Yapıcı metot: private olduğu için temalar yalnızca bu dosyada tanımlanabilir. "params string[]": renkleri tek tek virgülle verebilmemizi sağlar.
    private TemaPaleti(string kimlik, string ad, params string[] renkKodlari)
    {
        // Gelen kimliği özelliğe kaydeder.
        Kimlik = kimlik;
        // Gelen adı özelliğe kaydeder.
        Ad = ad;
        // Renk dizisini, verilen renk kodu sayısı kadar yer ayırarak oluşturur.
        renkler = new Color[renkKodlari.Length];
        // for döngüsü: her renk koduyla sırayla çalışır.
        for (int i = 0; i < renkKodlari.Length; i++)
        {
            // ColorTranslator.FromHtml: "#RRGGBB" metnini Color nesnesine çevirir.
            Color renk = ColorTranslator.FromHtml(renkKodlari[i]);
            // while: bu renk daha önce başka bir rolde kullanıldıysa döngü sürer. Tema değişiminde renkleri eşleştirmek için her rolün rengi benzersiz olmalıdır.
            while (Mevcut(i, renk))
                // Çakışırsa mavi bileşeni 1 azaltır (insan gözü farkı görmez). "? :" üçlü operatör: mavi 0 ise azaltamayacağı için 1 artırır.
                renk = Color.FromArgb(renk.R, renk.G, renk.B > 0 ? renk.B - 1 : renk.B + 1);
            // Benzersiz hale gelen renk diziye yazılır.
            renkler[i] = renk;
        }
    }

    // Mevcut: ilk "adet" sayıda renk arasında bu renk var mı diye bakar.
    private bool Mevcut(int adet, Color renk)
    {
        // for: önceki renkleri tek tek gezer.
        for (int i = 0; i < adet; i++)
            // ToArgb(): rengi tek bir tam sayıya çevirir; iki rengi karşılaştırmanın güvenilir yolu budur.
            if (renkler[i].ToArgb() == renk.ToArgb())
                // Eşleşme bulundu: true döner.
                return true;
        // Hiç eşleşme yoksa false döner.
        return false;
    }

    // Bul: kimliğe göre temayı bulur. FirstOrDefault (LINQ): ilk eşleşeni verir, yoksa null. "??": null ise ilk tema (Açık) kullanılır, böylece bozuk ayar uygulamayı çökertmez.
    public static TemaPaleti Bul(string? kimlik) =>
        Hepsi.FirstOrDefault(t => t.Kimlik == kimlik) ?? Hepsi[0];

    // IndisBul: kimliğin listedeki sırasını (indeksini) döndürür; ayarlar ekranındaki liste seçimi için gerekir.
    public static int IndisBul(string? kimlik)
    {
        // for: listeyi baştan sona gezer. Count: eleman sayısı.
        for (int i = 0; i < Hepsi.Count; i++)
            // Kimlik eşleşirse...
            if (Hepsi[i].Kimlik == kimlik)
                // ...sırasını döndürür.
                return i;
        // Bulunamazsa 0 (Açık tema) döner.
        return 0;
    }
}
