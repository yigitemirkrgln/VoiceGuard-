// using System.Reflection: "yansıma" (reflection) sınıflarını getirir; programın kendi alanlarını çalışırken incelememizi sağlar.
using System.Reflection;

// namespace: bu sınıf "Sınıflar" kutusunda yer alır.
namespace VoiceGuard.Sınıflar;

// enum: sınırlı seçenekler listesi. Düğme türleri: İkincil (beyaz), Birincil (koyu mavi), Tehlike (kırmızı). Rakamla/metinle karışıklık yerine anlamlı isim kullanılır.
internal enum DugmeTuru { Ikincil, Birincil, Tehlike }

// static class: nesne üretilmez; renk ve düğme biçimlendirme gibi ortak yardımcıları barındırır. Tüm ekranlar aynı görünümü buradan alır.
internal static class Arayuz
{
    /// <summary>Şu an kullanılan tema paleti.</summary>
    // Palet: şu an seçili tema. "{ get; set; } = ...": okunur/yazılır özellik, ilk değeri Açık tema. Tema değişince bu değer değişir.
    public static TemaPaleti Palet { get; set; } = TemaPaleti.Hepsi[0];

    // Zemin: seçili temadaki zemin rengini kısa yoldan verir (Arayuz.Zemin). Böylece her yerde Palet.Zemin yazmak gerekmez. Aşağıdaki satırlar aynı mantıktadır.
    public static Color Zemin => Palet.Zemin;
    // Kart rengi.
    public static Color Kart => Palet.Kart;
    // Birincil renk.
    public static Color Birincil => Palet.Birincil;
    // Koyu zemin üzerindeki yazı rengi.
    public static Color OnRenk => Palet.OnRenk;
    // Başlık alt yazısı rengi.
    public static Color BaslikAlt => Palet.BaslikAlt;
    // Ana yazı rengi.
    public static Color Yazi => Palet.Yazi;
    // Soluk (ikincil) yazı rengi.
    public static Color Soluk => Palet.Soluk;
    // Vurgu rengi.
    public static Color Vurgu => Palet.Vurgu;
    // Kenarlık rengi.
    public static Color Kenarlik => Palet.Kenarlik;
    // Başarı mesajı rengi.
    public static Color Basari => Palet.Basari;
    // Hata yazı rengi.
    public static Color Tehlike => Palet.Tehlike;
    // Uyarı rengi.
    public static Color Uyari => Palet.Uyari;
    // Segment zemini rengi.
    public static Color SegmentZemin => Palet.SegmentZemin;
    // Pasif segment yazı rengi.
    public static Color SegmentPasif => Palet.SegmentPasif;
    // Açılır liste arka planı.
    public static Color Giris => Palet.Giris;

    // EtiketOlustur: tek satırda yazı etiketi (Label) üretir; aynı ayarları tekrar tekrar yazmamak için kullanılır. "Color? renk = null": renk verilmezse boş kalır (varsayılan yazı rengi kullanılır).
    public static Label EtiketOlustur(string metin, int x, int y, int w, int h,
        Color? renk = null, float boyut = 9.5f, FontStyle stil = FontStyle.Regular)
    {
        // new Label { ... }: etiket oluşturur ve özelliklerini süslü parantez içinde atar (nesne başlatıcı). return: oluşan etiketi çağırana verir.
        return new Label
        {
            // Text: etikette görünen yazı.
            Text = metin,
            // Location: sol-üst köşenin konumu (piksel); new Point(x, y) iki sayıdan konum üretir.
            Location = new Point(x, y),
            // Size: genişlik ve yükseklik.
            Size = new Size(w, h),
            // AutoSize = false: etiket yazıya göre büyümesin, verdiğimiz boyutta kalsın.
            AutoSize = false,
            // "??": renk verilmediyse (null) ana yazı rengini (Yazi) kullan.
            ForeColor = renk ?? Yazi,
            // Font: yazı tipi, punto ve stil (kalın/normal).
            Font = new Font("Segoe UI", boyut, stil),
            // Transparent: etiketin arkası şeffaf olur, üzerinde durduğu panelin rengi görünür.
            BackColor = Color.Transparent
        };
    }

    /// <summary>Nesnedeki Control türündeki alanların Name özelliğini alan adıyla (btnKaydet, lblDurum vb.) eşler.</summary>
    // AlanAdlariniAta: bir sınıfın içindeki tüm denetim alanlarının Name (ad) özelliğini alan adıyla eşler. Böylece btnKaydet gibi isimler hata ayıklamada ve arayüz araçlarında görünür.
    public static void AlanAdlariniAta(object nesne)
    {
        // BindingFlags: yansımada hangi alanlara bakılacağını belirler: Instance (nesneye ait), Public (açık) ve NonPublic (private) alanlar; "|" seçenekleri birleştirir.
        var bayraklar = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        // GetType().GetFields(...): nesnenin tüm alanlarını (btnKaydet, lblDurum...) listeler; foreach her biri için döner.
        foreach (var alan in nesne.GetType().GetFields(bayraklar))
            // alan.GetValue(nesne): alanın değerini okur. "is Control denetim": değer bir Control ise denetim adıyla yakalanır (Timer, int gibi diğer alanlar atlanır).
            if (alan.GetValue(nesne) is Control denetim)
                // Name: alanın adı denetimin Name özelliğine yazılır.
                denetim.Name = alan.Name;
    }

    // DugmeBicimle: bir düğmeye türüne göre ortak görünümü uygular (renk, yazı tipi, imleç).
    public static void DugmeBicimle(Button b, DugmeTuru tur)
    {
        // FlatStyle.Flat: düz modern görünüm.
        b.FlatStyle = FlatStyle.Flat;
        // UseVisualStyleBackColor = false: Windows'un standart rengini bırakıp bizim verdiğimiz arka plan rengini kullan.
        b.UseVisualStyleBackColor = false;
        // Düğme yazısı kalın 10 punto.
        b.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        // El imleci: tıklanabilir olduğu hissedilir.
        b.Cursor = Cursors.Hand;
        // Tag: denetime ek bilgi iliştirmek için boş bir alan; burada düğmenin türünü saklarız (tema değişince görünümü yeniden hesaplamak için).
        b.Tag = tur;
        // EnabledChanged: düğme açılıp kapandığında (Enabled) çalışır. "(_, _) =>": parametreleri kullanmayan küçük metot (lambda). Pasif/aktif görünüm otomatik güncellenir.
        b.EnabledChanged += (_, _) => DugmeGorunumuUygula(b);
        // İlk görünümü hemen uygular.
        DugmeGorunumuUygula(b);
    }

    // TuruAyarla: düğmenin türünü sonradan değiştirir (örn. "Kaydı Başlat" ikincilken "Kaydı Durdur" kırmızı olur).
    public static void TuruAyarla(Button b, DugmeTuru tur)
    {
        // Yeni tür Tag içine kaydedilir.
        b.Tag = tur;
        // Görünüm yeni türe göre yenilenir.
        DugmeGorunumuUygula(b);
    }

    // private static: sadece bu sınıf kullanır. Düğmenin güncel durumuna (tür, aktif/pasif, tema) göre renklerini belirler.
    private static void DugmeGorunumuUygula(Button b)
    {
        // "is DugmeTuru k ? k : ...": Tag bir DugmeTuru ise k olarak al, değilse İkincil kabul et (üçlü operatör).
        var tur = b.Tag is DugmeTuru k ? k : DugmeTuru.Ikincil;
        // BorderColor: kenarlık rengi (temadan).
        b.FlatAppearance.BorderColor = Palet.DugmeKenar;
        // BorderSize: kenarlık kalınlığı; sadece aktif ikincil düğmede 1 piksel, diğerlerinde yok.
        b.FlatAppearance.BorderSize = tur == DugmeTuru.Ikincil && b.Enabled ? 1 : 0;

        // Düğme pasifse...
        if (!b.Enabled)
        {
            // ...soluk arka plan...
            b.BackColor = Palet.PasifZemin;
            // ...ve soluk yazı rengi kullanılır.
            b.ForeColor = Palet.PasifYazi;
            // return: pasif düğme için başka renk hesaplamaya gerek yok, metottan çık.
            return;
        }

        // switch: düğme türüne göre renk seçer.
        switch (tur)
        {
            // case Birincil: ana işlem düğmesi (koyu zemin).
            case DugmeTuru.Birincil:
                // Zemin: temanın birincil rengi.
                b.BackColor = Birincil;
                // Yazı: koyu zemin üzerinde okunur renk.
                b.ForeColor = OnRenk;
                // break: bu seçeneğin sonu; diğerlerine geçme.
                break;
            // case Tehlike: kırmızı düğme.
            case DugmeTuru.Tehlike:
                // Kırmızı düğme zemini; yazı için ayrı bir "Tehlike" rengi olduğundan iki rol ayrı tutulur.
                b.BackColor = Palet.TehlikeDugme;
                // Beyaz yazı.
                b.ForeColor = OnRenk;
                break;
            // default: ikincil (diğer tüm) düğmeler.
            default:
                // Kart rengi zemin.
                b.BackColor = Kart;
                // Ana yazı rengi.
                b.ForeColor = Yazi;
                break;
        }
    }

    // SegmentBicimle: "Dosya Yükle / Ses Kaydet" gibi geçiş düğmelerini seçili ya da seçili değil durumuna göre boyar.
    public static void SegmentBicimle(Button b, bool aktif)
    {
        // Düz görünüm.
        b.FlatStyle = FlatStyle.Flat;
        // Kenarlık yok.
        b.FlatAppearance.BorderSize = 0;
        // Windows'un standart rengini kapatır.
        b.UseVisualStyleBackColor = false;
        // Kalın 10 punto yazı.
        b.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        // El imleci.
        b.Cursor = Cursors.Hand;
        // Seçiliyse kart rengi (öne çıkar), değilse segment zemin rengi (geride durur).
        b.BackColor = aktif ? Kart : SegmentZemin;
        // Seçiliyse ana yazı rengi, değilse soluk yazı rengi.
        b.ForeColor = aktif ? Yazi : SegmentPasif;
    }

    /// <summary>Temayı değiştirir ve kök denetimin altındaki tüm denetimleri yeni renklere boyar.</summary>
    // TemaDegistir: temayı değiştirir ve ekrandaki tüm denetimleri yeni renklere boyar. Yöntem: eski paletteki her rengi yeni paletteki karşılığıyla değiştirir.
    public static void TemaDegistir(TemaPaleti yeni, Control kok)
    {
        // Değişiklikten önceki palet saklanır; eşleştirme için gerekir.
        var eski = Palet;
        // ReferenceEquals: iki değişken aynı nesneyi mi gösteriyor? Zaten aynı temaysa yapacak iş yoktur, çıkılır.
        if (ReferenceEquals(eski, yeni)) return;
        // Yeni palet kalıcı olarak "şu anki palet" olur.
        Palet = yeni;

        // Dictionary<int, Color>: anahtar-değer sözlüğü. Anahtar eski rengin sayısal değeri, değer ise yeni renktir.
        var harita = new Dictionary<int, Color>();
        // for: paletteki her rol için tekrar eder; Count rol sayısıdır.
        for (int i = 0; i < eski.Renkler.Count; i++)
            // Eski rolün rengini (anahtar) yeni rolün rengine (değer) eşler.
            harita[eski.Renkler[i].ToArgb()] = yeni.Renkler[i];

        // SuspendLayout: boyama sırasında yerleşim hesaplamalarını geçici durdurur; ekran daha az titrer.
        kok.SuspendLayout();
        // Boya: tüm denetimleri özyinelemeli (kendini çağırarak) gezip boyar.
        Boya(kok, harita);
        // ResumeLayout(true): yerleşimi yeniden başlatır.
        kok.ResumeLayout(true);
        // Invalidate(true): kök ve tüm alt denetimleri yeniden çizdirir (özel çizimli alanlar için gerekli).
        kok.Invalidate(true);
    }

    // Boya: bir denetimi ve altındaki tüm denetimleri boyar (özyineleme).
    private static void Boya(Control c, Dictionary<int, Color> harita)
    {
        // "c is Button b && b.Tag is DugmeTuru": denetim düğme ve türü kayıtlıysa b olarak yakalanır.
        if (c is Button b && b.Tag is DugmeTuru)
        {
            // Bu düğmeler renklerini kendi kuralıyla (tür, aktif/pasif) belirlediği için hazır metot çağrılır.
            DugmeGorunumuUygula(b);
        }
        else
        {
            // Diğer denetimlerde arka plan rengi eski palettekiyse yeni palettekiyle değiştirilir.
            c.BackColor = Esle(c.BackColor, harita);
            // Yazı rengi için de aynı değişim yapılır.
            c.ForeColor = Esle(c.ForeColor, harita);
        }

        // foreach: denetimin içindeki her alt denetim için Boya yeniden çağrılır (panelin içindeki etiketler gibi).
        foreach (Control alt in c.Controls)
            Boya(alt, harita);
    }

    // Esle: bir rengi sözlükte arar. Paletteki bir renk değilse (örneğin şeffaf) olduğu gibi bırakılır.
    private static Color Esle(Color renk, Dictionary<int, Color> harita) =>
        // TryGetValue: sözlükte anahtar var mı diye bakar, varsa değeri "out" ile verir; yoksa renk değişmeden döner.
        harita.TryGetValue(renk.ToArgb(), out var yeni) ? yeni : renk;
}
