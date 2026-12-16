// using: Sınıflar klasöründeki sınıfları (UygulamaAyarlari, Arayuz, SekmeDugmesi...) kısa isimle kullanmamızı sağlar.
using VoiceGuard.Sınıflar;

// namespace: bu form "Formlar" kutusunda yer alır.
namespace VoiceGuard.Formlar;

// public sealed class AnaForm : Form: Form (pencere) sınıfından miras alır; uygulamanın ana penceresidir. sealed: başka sınıf bundan türetilemez.
public sealed class AnaForm : Form
{
    // private readonly: yalnızca bu sınıf görür, sonradan başka nesneye değiştirilemez. Ayarlar nesnesi, pencere ve sayfalar arasında paylaşılır. AyarlariYukle() alanlar arasında ilk çalışır.
    private readonly UygulamaAyarlari ayarlar = AyarlariYukle();
    // AnalizSayfasi: dosya yükleme / ses kaydı ekranı (kontrol). Yapıcıda oluşturulacağı için burada atama yapılmaz.
    private readonly AnalizSayfasi analizSayfasi;
    // AyarlarSayfasi: ayarlar ekranı.
    private readonly AyarlarSayfasi ayarlarSayfasi;
    // Sekme düğmesi. "new() { Text = ... }": nesneyi oluşturur ve yazısını hemen atar.
    private readonly SekmeDugmesi btnSekmeAnaliz = new() { Text = "Analiz" };
    // Ayarlar sekmesi düğmesi.
    private readonly SekmeDugmesi btnSekmeAyarlar = new() { Text = "Ayarlar" };

    // İlk alan olarak çalışır: kontroller oluşmadan önce kayıtlı tema seçilir.
    // static metot: form nesnesi henüz yokken çalışabilir. Önce ayarlar okunur, sonra tema seçilir; böylece denetimler doğru renkle doğar.
    private static UygulamaAyarlari AyarlariYukle()
    {
        // var: tür derleyici tarafından bulunur. Yukle(): ayar dosyasını okur (yoksa varsayılanlarla yeni ayar verir).
        var a = UygulamaAyarlari.Yukle();
        // Bul: kayıtlı tema kimliğinden paleti bulur; Arayuz.Palet ise tüm arayüzün kullandığı güncel palettir.
        Arayuz.Palet = TemaPaleti.Bul(a.Tema);
        // return: okunan ayarları alana verir.
        return a;
    }

    // Yapıcı metot: pencere oluşturulurken bir kez çalışır; bütün arayüz burada kurulur.
    public AnaForm()
    {
        // AutoScaleDimensions: tasarımın 96 DPI'lik ekran için yapıldığını belirtir.
        AutoScaleDimensions = new SizeF(96F, 96F);
        // AutoScaleMode.Dpi: ekran yoğunluğu (DPI) farklıysa (örn. %150 ölçekleme) denetimler orantılı büyür; yazı taşmaz.
        AutoScaleMode = AutoScaleMode.Dpi;
        // Name: pencerenin kod içindeki adı.
        Name = "AnaForm";
        // Text: başlık çubuğundaki yazı.
        Text = "VoiceGuard";
        // ClientSize: başlık çubuğu hariç iç alan boyutu: 560 x 620 piksel.
        ClientSize = new Size(560, 620);
        // StartPosition: pencere ekranın ortasında açılır.
        StartPosition = FormStartPosition.CenterScreen;
        // FixedSingle: kenardan boyutu değiştirilemeyen, tek çizgili kenarlık (sabit boyutlu pencere).
        FormBorderStyle = FormBorderStyle.FixedSingle;
        // MaximizeBox = false: büyütme düğmesini kaldırır.
        MaximizeBox = false;
        // BackColor: pencere arka planı; Arayuz.Zemin seçili temanın zemin rengi.
        BackColor = Arayuz.Zemin;
        // Font: pencerenin varsayılan yazı tipi (Segoe UI, 10 punto).
        Font = new Font("Segoe UI", 10f);
        // try: Icon.ExtractAssociatedIcon, çalışan .exe dosyasındaki simgeyi (mavi kalkan) alır; "??": alınamazsa mevcut simge korunur. Application.ExecutablePath: çalışan programın dosya yolu.
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? Icon; }
        // catch (Exception): simge okunamazsa program çökmesin, varsayılan simgeyle devam etsin.
        catch (Exception) { /* simge okunamazsa varsayılan simge kalır */ }

        // new AnalizSayfasi(ayarlar): analiz ekranını oluşturur ve ayar nesnesini ona verir.
        analizSayfasi = new AnalizSayfasi(ayarlar);
        // Ayarlar sayfası oluşturulur; Visible = false: açılışta gizli (önce Analiz sayfası görünür).
        ayarlarSayfasi = new AyarlarSayfasi(ayarlar) { Visible = false };

        // Panel: diğer denetimleri içeren kutu. Dock = Fill: kalan boş alanı tamamen doldurur. Name: kod adı.
        var pnlIcerik = new Panel { Name = "pnlIcerik", Dock = DockStyle.Fill };
        // Controls.Add: analiz sayfasını panele yerleştirir.
        pnlIcerik.Controls.Add(analizSayfasi);
        // Ayarlar sayfasını da aynı panele ekler (ikisi üst üste durur, biri gizlidir).
        pnlIcerik.Controls.Add(ayarlarSayfasi);

        // Sekme çubuğu paneli: Dock = Top yukarıya yapışır, Height = 40 piksel, arka plan kart rengi.
        var pnlSekmeCubugu = new Panel { Name = "pnlSekmeCubugu", Dock = DockStyle.Top, Height = 40, BackColor = Arayuz.Kart };
        // SetBounds(x, y, genişlik, yükseklik): konum ve boyutu tek seferde verir.
        btnSekmeAnaliz.SetBounds(20, 0, 90, 40);
        // Ayarlar sekmesinin konumu (Analiz'in yanında).
        btnSekmeAyarlar.SetBounds(114, 0, 100, 40);
        // Analiz düğmesini çubuğa ekler.
        pnlSekmeCubugu.Controls.Add(btnSekmeAnaliz);
        // Ayarlar düğmesini çubuğa ekler.
        pnlSekmeCubugu.Controls.Add(btnSekmeAyarlar);
        // Paint: panel çizilirken çalışan olay. "(_, e) =>": parametre e çizim bilgisini taşır (lambda).
        pnlSekmeCubugu.Paint += (_, e) =>
        {
            // Pen: çizgi kalemi (kenarlık renginde). using var: iş bitince otomatik silinir.
            using var kalem = new Pen(Arayuz.Kenarlik);
            // DrawLine: sekme çubuğunun en altına ince ayırıcı çizgi çizer.
            e.Graphics.DrawLine(kalem, 0, pnlSekmeCubugu.Height - 1, pnlSekmeCubugu.Width, pnlSekmeCubugu.Height - 1);
        };

        // Başlık paneli: yukarıya yapışır, 80 piksel yüksek, birincil (koyu mavi) renkte.
        var pnlBaslik = new Panel { Name = "pnlBaslik", Dock = DockStyle.Top, Height = 80, BackColor = Arayuz.Birincil };
        // KalkanLogo: mavi kalkan logosu; başlığın soluna 46x52 boyutunda yerleştirilir.
        pnlBaslik.Controls.Add(new KalkanLogo { Name = "kalkanLogo", Location = new Point(20, 14), Size = new Size(46, 52) });
        // EtiketOlustur: büyük (18 punto) kalın "VoiceGuard" yazısı; logonun yanında (x=76).
        pnlBaslik.Controls.Add(Arayuz.EtiketOlustur("VoiceGuard", 76, 10, 400, 34, Arayuz.OnRenk, 18f, FontStyle.Bold));
        // Alt başlık: küçük, açık renkli açıklama yazısı.
        pnlBaslik.Controls.Add(Arayuz.EtiketOlustur("Sentetik ve klonlanmış ses analiz aracı", 78, 48, 460, 22,
            Arayuz.BaslikAlt, 9.5f));

        // Dock sıralaması: Fill (dolduran) denetim önce, Top (üste yapışan) denetimler sonra eklenmelidir; yoksa üst bantlar kaybolur.
        // Sıra önemli: önce Fill, sonra Top denetimleri eklenir.
        // İçerik paneli forma eklenir.
        Controls.Add(pnlIcerik);
        // Sekme çubuğu forma eklenir.
        Controls.Add(pnlSekmeCubugu);
        // Başlık bandı forma eklenir (en üstte görünür).
        Controls.Add(pnlBaslik);

        // Click: tıklama olayı. "=>" ile tıklanınca SayfaGoster(false) çağrılır (analiz sayfası).
        btnSekmeAnaliz.Click += (_, _) => SayfaGoster(false);
        // Ayarlar sekmesine tıklanınca ayarlar sayfası gösterilir.
        btnSekmeAyarlar.Click += (_, _) => SayfaGoster(true);
        // FormClosing: pencere kapanırken çalışır; kaynakları temizleme fırsatıdır.
        FormClosing += (_, _) =>
        {
            // Analiz sayfasında devam eden kaydı durdurur ve geçici dosyaları siler.
            analizSayfasi.Kapat();
            // Ayarlar sayfasında devam eden mikrofon testini durdurur.
            ayarlarSayfasi.Kapat();
        };

        // Açılışta analiz sayfası görünsün.
        SayfaGoster(false);
        // AlanAdlariniAta(this): formdaki tüm denetim alanlarının Name özelliğini alan adıyla eşler (btnSekmeAnaliz gibi).
        Arayuz.AlanAdlariniAta(this);
    }

    // SayfaGoster: iki sayfadan hangisinin görüneceğini ayarlar. bool ayarlarGoster: true ise ayarlar sayfası.
    private void SayfaGoster(bool ayarlarGoster)
    {
        // Analiz sayfası ancak ayarlar gösterilmiyorsa görünür ("!" tersini alır).
        analizSayfasi.Visible = !ayarlarGoster;
        // Ayarlar sayfası ancak istenirse görünür.
        ayarlarSayfasi.Visible = ayarlarGoster;
        // Analiz sekmesinin alt çizgisi (seçili görünümü) buna göre yanar.
        btnSekmeAnaliz.Aktif = !ayarlarGoster;
        // Ayarlar sekmesi için aynı işlem.
        btnSekmeAyarlar.Aktif = ayarlarGoster;
    }
}
