// using: Sınıflar klasöründeki sınıfları kısa isimle kullanmamızı sağlar.
using VoiceGuard.Sınıflar;

// namespace: bu sayfa "Formlar" kutusunda yer alır.
namespace VoiceGuard.Formlar;

/// <summary>Ayarlar sekmesi: mikrofon, kayıt, hassasiyet ve gizlilik seçenekleri.</summary>
// UserControl: pencerenin içine konan, kendi denetimlerini barındıran sayfa sınıfı; burada Ayarlar sekmesinin içeriği.
public sealed class AyarlarSayfasi : UserControl
{
    // static readonly string[]: değişmeyen metin dizisi; açılır listedeki seçeneklerin yazıları.
    private static readonly string[] KaliteSecenekleri = { "16 kHz mono (önerilen)", "44,1 kHz stereo" };
    // Maksimum kayıt süresi listesinin yazıları.
    private static readonly string[] SureSecenekleri = { "30 saniye", "1 dakika", "2 dakika" };
    // int[]: tam sayı dizisi; yukarıdaki yazılara karşılık gelen saniye değerleri (sıra aynı).
    private static readonly int[] SureDegerleri = { 30, 60, 120 };
    // Analiz yöntemi listesi.
    private static readonly string[] YontemSecenekleri = { "Yerel model (çevrim dışı)", "Bulut API (internet gerekir)" };
    // Dil listesi.
    private static readonly string[] DilSecenekleri = { "Türkçe", "English" };
    // Tema listesi: TemaPaleti.Hepsi içindeki her temanın Ad bilgisini alır. Select (LINQ): her elemandan bir değer üretir; ToArray: diziye çevirir. Yeni tema eklenince liste kendiliğinden büyür.
    private static readonly string[] TemaSecenekleri = TemaPaleti.Hepsi.Select(t => t.Ad).ToArray();

    // Ayar nesnesi; ana formdan gelir, tüm sayfalarda paylaşılır.
    private readonly UygulamaAyarlari ayarlar;
    // Oturum: misafirler için geçmiş seçenekleri kapalı olur.
    private readonly Oturum oturum;
    // Kayıt merkezi: "Geçmişi Temizle" düğmesi buradan siler.
    private readonly KayitMerkezi merkez;
    // ComboBox: açılır liste. YeniComboOlustur: ortak görünümle liste üretir. Array.Empty<string>(): boş bir dizi (seçenekler sonradan eklenir).
    private readonly ComboBox cmbMikrofon = YeniComboOlustur(Array.Empty<string>());
    // Kayıt kalitesi listesi.
    private readonly ComboBox cmbKalite = YeniComboOlustur(KaliteSecenekleri);
    // Maksimum süre listesi.
    private readonly ComboBox cmbSure = YeniComboOlustur(SureSecenekleri);
    // Analiz yöntemi listesi.
    private readonly ComboBox cmbYontem = YeniComboOlustur(YontemSecenekleri);
    // Dil listesi.
    private readonly ComboBox cmbDil = YeniComboOlustur(DilSecenekleri);
    // Tema listesi.
    private readonly ComboBox cmbTema = YeniComboOlustur(TemaSecenekleri);
    // CheckBox: işaret kutusu. Gürültü azaltma.
    private readonly CheckBox chkGurultuAzaltma = new();
    // Kısa seslerde uyar kutusu.
    private readonly CheckBox chkKisaSesUyarisi = new();
    // Analizden sonra kaydı sil kutusu.
    private readonly CheckBox chkKaydiSil = new();
    // Buluta göndermeden önce onay iste kutusu.
    private readonly CheckBox chkOnayIste = new();
    // Geçmişi sakla kutusu.
    private readonly CheckBox chkGecmisiSakla = new();
    // TrackBar: kaydırıcı (0-100). Başlatıcı { ... } ile alt-üst değer, çentik aralığı ve adım büyüklüğü verilir; BackColor kart renginde olur ki tema ile uyumlu görünsün.
    private readonly TrackBar trkHassasiyet = new() { BackColor = Arayuz.Kart, Minimum = 0, Maximum = 100, TickFrequency = 10, LargeChange = 10, SmallChange = 1 };
    // Eşik değerini yüzde olarak gösteren etiket.
    private readonly Label lblHassasiyet = new();
    // Kaydet / varsayılan sonrası geri bildirim mesajı etiketi.
    private readonly Label lblKaydedildi = new();
    // Mikrofon seviye çubuğunun gri şeridi.
    private readonly Panel pnlMikrofonSeviyesi = new();
    // Mikrofon seviye çubuğunun renkli dolu kısmı.
    private readonly Panel pnlMikrofonDolgu = new();
    // Mikrofonu test eden düğme.
    private readonly Button btnMikrofonTest = new();
    // Geçmişi temizleyen düğme (henüz kullanılamaz).
    private readonly Button btnGecmisiTemizle = new();
    // Ayarları varsayılana döndüren düğme.
    private readonly Button btnVarsayilan = new();
    // Ayarları kaydeden düğme.
    private readonly Button btnKaydet = new();
    // Zamanlayıcı: mikrofon testini 5000 ms (5 saniye) sonra otomatik durdurur.
    private readonly System.Windows.Forms.Timer tmrTest = new() { Interval = 5000 };

    // List<string>: bilgisayardaki mikrofon adları; boş liste ile başlar ("new()").
    private List<string> cihazlar = new();
    // Mikrofon testi için geçici kaydedici; test yokken null.
    private SesKaydedici? testKaydedici;

    // Yapıcı metot: sayfa oluşturulurken çalışır.
    public AyarlarSayfasi(UygulamaAyarlari ayarlar, Oturum oturum, KayitMerkezi merkez)
    {
        // this.ayarlar = ayarlar: parametreyi sınıf alanına kaydeder ("this" alanı gösterir).
        this.ayarlar = ayarlar;
        // Yeni parametreler alanlara kaydedilir.
        this.oturum = oturum;
        this.merkez = merkez;
        // Dock = Fill: sayfa tüm alanı kaplar.
        Dock = DockStyle.Fill;
        // AutoScroll = true: içerik sayfadan uzunsa kaydırma çubuğu çıkar (ayarlar uzun olduğu için gerekli).
        AutoScroll = true;
        // AutoScrollMargin: kaydırılabilir alanın altına/yanına ek boşluk.
        AutoScrollMargin = new Size(20, 20);
        // Arka plan teması.
        BackColor = Arayuz.Zemin;

        // Mikrofon kartını kurar.
        MikrofonKartiOlustur();
        // Hassasiyet kartını kurar.
        HassasiyetKartiOlustur();
        // Görünüm (tema/dil) kartını kurar.
        GorunumKartiOlustur();
        // Gizlilik kartını kurar.
        GizlilikKartiOlustur();
        // Alt düğmeleri kurar.
        AltBolumOlustur();

        // ValueChanged: kaydırıcı her hareket ettiğinde çalışır; yüzde yazısı güncellenir. "=>" küçük satır içi metottur (lambda).
        trkHassasiyet.ValueChanged += (_, _) => lblHassasiyet.Text = $"%{trkHassasiyet.Value}";
        // SelectedIndexChanged: listeden başka tema seçilince çalışır; temayı anında önizler.
        cmbTema.SelectedIndexChanged += (_, _) => TemayiOnizle();
        // Test düğmesine tıklanınca mikrofon testi başlar/durur.
        btnMikrofonTest.Click += (_, _) => TestiDegistir();
        // Tick: zamanlayıcı süresi dolunca testi durdurur.
        tmrTest.Tick += (_, _) => TestiDurdur();
        // Varsayılana Dön düğmesine tıklanınca çalışacak kod bloğu.
        btnVarsayilan.Click += (_, _) =>
        {
            // new UygulamaAyarlari(): fabrika değerleriyle yeni ayar nesnesi. Paylaşılan ayarlar değiştirilmez; sadece ekrandaki kutulara yüklenecek.
            var varsayilanlar = new UygulamaAyarlari();
            // Varsayılanlar kutulara yüklenir; kullanıcı Kaydet'e basmadıkça kalıcı olmaz.
            KontrolleriYukle(varsayilanlar);
            // Mesaj rengi soluk.
            lblKaydedildi.ForeColor = Arayuz.Soluk;
            // Kullanıcıya ne yapması gerektiği söylenir.
            lblKaydedildi.Text = "Varsayılanlar yüklendi. Kaydet'e basın.";
        };
        // Kaydet düğmesine tıklanınca ayarlar kaydedilir.
        btnKaydet.Click += (_, _) => Kaydet();
        // VisibleChanged: sayfa görünür/gizli olunca çalışır.
        VisibleChanged += (_, _) =>
        {
            // Görünür olunca mikrofon listesi yenilenir (yeni takılan mikrofonlar görünsün); gizlenince kaydedilmemiş tema önizlemesi geri alınır.
            if (Visible) CihazlariYenile(); else OnizlemeyiGeriAl();
        };

        // Kutular ayarlardaki değerlerle doldurulur.
        KontrolleriYukle(ayarlar);
        // Tüm denetim alanlarının Name özelliği alan adıyla eşlenir.
        Arayuz.AlanAdlariniAta(this);
    }

    // ---------- Arayüz ----------

    // YeniComboOlustur: aynı görünümde açılır liste üretir. static: nesne gerektirmez (alan başlatıcıdan çağrılabilsin diye).
    private static ComboBox YeniComboOlustur(string[] ogeler)
    {
        // var c = new ComboBox { ... }: açılır liste nesnesi ve özellikleri.
        var c = new ComboBox
        {
            // DropDownList: kullanıcı sadece listeden seçer, kendi yazı yazamaz.
            DropDownStyle = ComboBoxStyle.DropDownList,
            // FlatStyle.Flat: düz görünüm; renkler temaya uyar.
            FlatStyle = FlatStyle.Flat,
            // Arka plan rengi (tema).
            BackColor = Arayuz.Giris,
            // Yazı rengi (tema).
            ForeColor = Arayuz.Yazi,
            // Yazı tipi.
            Font = new Font("Segoe UI", 10f)
        };
        // Items.AddRange: seçenekleri listeye ekler.
        c.Items.AddRange(ogeler);
        // Hazır listeyi döndürür.
        return c;
    }

    // KartEkle: başlıklı beyaz bir kart (grup kutusu) oluşturur; ayar bölümleri bu kartlarda durur.
    private Panel KartEkle(int y, int yukseklik, string baslik)
    {
        // Kart paneli: konum, boyut, renk, kenarlık.
        var pnlKart = new Panel
        {
            // Location: kartın üst-sol köşesi (soldan 20, yukarıdan y piksel).
            Location = new Point(20, y),
            // Size: genişlik 520, yükseklik parametreden gelir.
            Size = new Size(520, yukseklik),
            // Arka plan kart rengi.
            BackColor = Arayuz.Kart,
            // İnce kenarlık.
            BorderStyle = BorderStyle.FixedSingle
        };
        // Kart başlığı etiketi karta eklenir.
        pnlKart.Controls.Add(Arayuz.EtiketOlustur(baslik, 16, 12, 480, 22, Arayuz.Yazi, 10.5f, FontStyle.Bold));
        // Kart sayfaya eklenir.
        Controls.Add(pnlKart);
        // Kart döndürülür; çağıran bunun içine denetim ekler.
        return pnlKart;
    }

    // BaslikEtiketi: küçük soluk "alan adı" etiketi üretir. "int w = 240": genişlik verilmezse 240 kullanılır (isteğe bağlı parametre).
    private static Label BaslikEtiketi(string metin, int x, int y, int w = 240) =>
        Arayuz.EtiketOlustur(metin, x, y, w, 18, Arayuz.Soluk, 8.5f);

    // OnayKutusuEkle: kutuyu ve altına açıklamasını karta ekler.
    private static void OnayKutusuEkle(Panel pnlKart, CheckBox kutu, string metin, string aciklama, int y)
    {
        // Kutunun yazısı.
        kutu.Text = metin;
        // AutoSize = false: boyut elle verilsin.
        kutu.AutoSize = false;
        // Konum ve boyut.
        kutu.SetBounds(16, y, 486, 24);
        // Kalın yazı tipi.
        kutu.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        // Yazı rengi.
        kutu.ForeColor = Arayuz.Yazi;
        // Kutu karta eklenir.
        pnlKart.Controls.Add(kutu);
        // Açıklama etiketi kutunun hemen altına (y + 24) eklenir.
        pnlKart.Controls.Add(Arayuz.EtiketOlustur(aciklama, 36, y + 24, 466, 34, Arayuz.Soluk, 8.5f));
    }

    // MikrofonKartiOlustur: mikrofon ve kayıt ayarlarının kartı.
    private void MikrofonKartiOlustur()
    {
        // Kart oluşturulur (c değişkeni).
        var c = KartEkle(20, 272, "Mikrofon ve kayıt");

        // "Giriş cihazı" alan adı etiketi.
        c.Controls.Add(BaslikEtiketi("Giriş cihazı", 16, 40));
        // Mikrofon listesinin konumu.
        cmbMikrofon.SetBounds(16, 60, 486, 28);
        // Liste karta eklenir.
        c.Controls.Add(cmbMikrofon);

        // "Giriş seviyesi" etiketi.
        c.Controls.Add(Arayuz.EtiketOlustur("Giriş seviyesi", 16, 104, 92, 20, Arayuz.Soluk, 9.5f));
        // Seviye şeridinin konumu.
        pnlMikrofonSeviyesi.SetBounds(112, 109, 240, 10);
        // Şerit rengi.
        pnlMikrofonSeviyesi.BackColor = Arayuz.SegmentZemin;
        // Dolu kısım soldan başlar.
        pnlMikrofonDolgu.Dock = DockStyle.Left;
        // Başlangıçta boş (0 genişlik).
        pnlMikrofonDolgu.Width = 0;
        // Dolgu rengi vurgu.
        pnlMikrofonDolgu.BackColor = Arayuz.Vurgu;
        // Dolu kısım şeride eklenir.
        pnlMikrofonSeviyesi.Controls.Add(pnlMikrofonDolgu);
        // Şerit karta eklenir.
        c.Controls.Add(pnlMikrofonSeviyesi);

        // Test düğmesinin konumu.
        btnMikrofonTest.SetBounds(366, 98, 136, 30);
        // Test düğmesinin yazısı.
        btnMikrofonTest.Text = "Mikrofonu Test Et";
        // Düğme ikincil (beyaz) biçimiyle boyanır.
        Arayuz.DugmeBicimle(btnMikrofonTest, DugmeTuru.Ikincil);
        // Küçük, kalın yazı tipi.
        btnMikrofonTest.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        // Düğme karta eklenir.
        c.Controls.Add(btnMikrofonTest);

        // "Kayıt kalitesi" etiketi.
        c.Controls.Add(BaslikEtiketi("Kayıt kalitesi", 16, 140));
        // Kalite listesinin konumu.
        cmbKalite.SetBounds(16, 160, 236, 28);
        // Liste karta eklenir.
        c.Controls.Add(cmbKalite);
        // "Maksimum kayıt süresi" etiketi.
        c.Controls.Add(BaslikEtiketi("Maksimum kayıt süresi", 268, 140));
        // Süre listesinin konumu.
        cmbSure.SetBounds(268, 160, 234, 28);
        // Liste karta eklenir.
        c.Controls.Add(cmbSure);

        // Gürültü azaltma kutusu açıklamasıyla eklenir.
        OnayKutusuEkle(c, chkGurultuAzaltma, "Gürültü azaltma (yakında)",
            "Kapalı önerilir: gürültü temizleme sahte ses izlerini silebilir.", 204);
        // Enabled = false: henüz çalışmadığı için kutu pasiftir.
        chkGurultuAzaltma.Enabled = false;
    }

    // HassasiyetKartiOlustur: yapay sesi yakalama eşiğinin kartı.
    private void HassasiyetKartiOlustur()
    {
        // Kart oluşturulur.
        var c = KartEkle(306, 328, "AI yakalama hassasiyeti");

        // "Eşik değeri" etiketi.
        c.Controls.Add(BaslikEtiketi("Eşik değeri", 16, 42, 200));
        // Yüzde etiketinin konumu.
        lblHassasiyet.SetBounds(388, 36, 114, 26);
        // Yazı sağa hizalanır.
        lblHassasiyet.TextAlign = ContentAlignment.MiddleRight;
        // Büyük kalın yazı.
        lblHassasiyet.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        // Yazı rengi.
        lblHassasiyet.ForeColor = Arayuz.Yazi;
        // Etiket karta eklenir.
        c.Controls.Add(lblHassasiyet);

        // Kaydırıcının konumu ve boyutu.
        trkHassasiyet.SetBounds(12, 64, 494, 45);
        // Kaydırıcı karta eklenir.
        c.Controls.Add(trkHassasiyet);

        // "Düşük hassasiyet" uç etiketi.
        c.Controls.Add(BaslikEtiketi("Düşük hassasiyet", 16, 112, 200));
        // "Yüksek hassasiyet" uç etiketi (yerel değişken).
        var lblYuksek = BaslikEtiketi("Yüksek hassasiyet", 286, 112, 216);
        // Sağa hizalanır.
        lblYuksek.TextAlign = ContentAlignment.TopRight;
        // Karta eklenir.
        c.Controls.Add(lblYuksek);

        // Açıklama yazısı: "+" ile iki metin parçası birleştirilir.
        c.Controls.Add(Arayuz.EtiketOlustur(
            "Yüksek hassasiyet daha fazla sesi yapay olarak işaretler; yanlış alarm artabilir. " +
            "Düşük hassasiyet yalnızca emin olunan durumları işaretler; bazı sahte sesler kaçabilir.",
            // Konum, boyut, renk ve yazı boyutu.
            16, 136, 486, 56, Arayuz.Soluk, 8.5f));

        // "Analiz yöntemi" etiketi.
        c.Controls.Add(BaslikEtiketi("Analiz yöntemi (yakında)", 16, 200));
        // Yöntem listesinin konumu.
        cmbYontem.SetBounds(16, 220, 486, 28);
        // Henüz kullanılamaz, pasif.
        cmbYontem.Enabled = false;
        // Liste karta eklenir.
        c.Controls.Add(cmbYontem);

        // Kısa seslerde uyar kutusu açıklamasıyla eklenir.
        OnayKutusuEkle(c, chkKisaSesUyarisi, "Kısa seslerde uyar",
            "3 saniyeden kısa kayıtlarda sonuç güvenilir olmayabilir.", 262);
    }

    private void GorunumKartiOlustur()
    {
        // GorunumKartiOlustur: dil ve tema kartı.
        var c = KartEkle(648, 104, "Görünüm");
        // Dil etiketi.
        c.Controls.Add(BaslikEtiketi("Dil (yakında)", 16, 40));
        // Dil listesinin konumu.
        cmbDil.SetBounds(16, 60, 236, 28);
        // Henüz kullanılamaz, pasif.
        cmbDil.Enabled = false;
        // Liste karta eklenir.
        c.Controls.Add(cmbDil);
        // Tema etiketi.
        c.Controls.Add(BaslikEtiketi("Tema", 268, 40));
        // Tema listesinin konumu.
        cmbTema.SetBounds(268, 60, 234, 28);
        // Tema listesi karta eklenir (aktif).
        c.Controls.Add(cmbTema);
    }

    // GizlilikKartiOlustur: gizlilik seçeneklerinin kartı.
    private void GizlilikKartiOlustur()
    {
        // Kart oluşturulur.
        var c = KartEkle(766, 274, "Gizlilik ve veri");
        // Kaydı sil kutusu (aktif).
        OnayKutusuEkle(c, chkKaydiSil, "Analizden sonra kaydı sil",
            "Mikrofon kayıtları temizlenince veya uygulama kapanınca cihazdan silinir.", 40);
        // Onay iste kutusu (yakında).
        OnayKutusuEkle(c, chkOnayIste, "Bulutta analizden önce onay iste (yakında)",
            "Ses sunucuya gönderilmeden önce sorulur.", 104);
        // Geçmişi sakla kutusu: açıksa her analiz sonucu ve ses kopyası kayıt merkezine eklenir (misafirlerde kapalıdır).
        OnayKutusuEkle(c, chkGecmisiSakla,
            oturum.MisafirMi ? "Analiz geçmişini sakla (misafir için kapalı)" : "Analiz geçmişini sakla",
            "Sonuçlar ve ses kayıtları yalnızca bu cihazda saklanır.", 168);
        // Henüz çalışmayan kutu pasif yapılır.
        chkOnayIste.Enabled = false;
        // Geçmiş kutusu yalnızca üyeler için açıktır.
        chkGecmisiSakla.Enabled = !oturum.MisafirMi;

        // Geçmişi temizle düğmesinin konumu.
        btnGecmisiTemizle.SetBounds(16, 232, 150, 30);
        // Yazısı.
        btnGecmisiTemizle.Text = "Geçmişi Temizle";
        // İkincil biçim.
        Arayuz.DugmeBicimle(btnGecmisiTemizle, DugmeTuru.Ikincil);
        // Küçük kalın yazı.
        btnGecmisiTemizle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        // Geçmiş özelliği henüz yok; düğme pasif.
        btnGecmisiTemizle.Enabled = !oturum.MisafirMi;
        // Tıklanınca onay istenir ve üyenin tüm geçmişi (JSON + ses kopyaları) silinir.
        btnGecmisiTemizle.Click += (_, _) => GecmisiTemizle();
        // Düğme karta eklenir.
        c.Controls.Add(btnGecmisiTemizle);
    }

    // AltBolumOlustur: Varsayılana Dön ve Kaydet düğmeleri.
    private void AltBolumOlustur()
    {
        // Varsayılana Dön düğmesinin konumu.
        btnVarsayilan.SetBounds(20, 1054, 150, 42);
        // Yazısı.
        btnVarsayilan.Text = "Varsayılana Dön";
        // İkincil biçim.
        Arayuz.DugmeBicimle(btnVarsayilan, DugmeTuru.Ikincil);

        // Kaydet düğmesinin konumu.
        btnKaydet.SetBounds(390, 1054, 150, 42);
        // Yazısı.
        btnKaydet.Text = "Kaydet";
        // Birincil (koyu) biçim.
        Arayuz.DugmeBicimle(btnKaydet, DugmeTuru.Birincil);

        // Mesaj etiketi düğmelerin ortasında.
        lblKaydedildi.SetBounds(176, 1054, 208, 42);
        // Yazı ortalanır.
        lblKaydedildi.TextAlign = ContentAlignment.MiddleCenter;
        // Küçük yazı tipi.
        lblKaydedildi.Font = new Font("Segoe UI", 8.5f);

        // Düğme sayfaya eklenir.
        Controls.Add(btnVarsayilan);
        // Mesaj etiketi eklenir.
        Controls.Add(lblKaydedildi);
        // Kaydet düğmesi eklenir.
        Controls.Add(btnKaydet);
    }

    // ---------- Ayarları yükle / kaydet ----------

    // KontrolleriYukle: parametredeki ayar nesnesinin değerlerini kutulara yazar. Parametre kaynak olduğu için hem kayıtlı ayarlar hem fabrika değerleri yüklenebilir.
    private void KontrolleriYukle(UygulamaAyarlari kaynak)
    {
        // Üçlü operatör: hız 44100 ise 2. seçenek (indeks 1), değilse 1. seçenek (0).
        cmbKalite.SelectedIndex = kaynak.OrneklemeHizi == 44100 ? 1 : 0;
        // Array.IndexOf: değerin dizideki sırasını bulur; bulunamazsa -1 döner, Math.Max ile 0'a çekilir.
        cmbSure.SelectedIndex = Math.Max(0, Array.IndexOf(SureDegerleri, kaynak.MaksKayitSuresi));
        // Kaydırıcı değeri; Math.Clamp 0-100 aralığına sıkıştırır.
        trkHassasiyet.Value = Math.Clamp(kaynak.Hassasiyet, 0, 100);
        // Yüzde yazısı güncellenir.
        lblHassasiyet.Text = $"%{trkHassasiyet.Value}";
        // Yöntem listesi seçimi.
        cmbYontem.SelectedIndex = kaynak.AnalizYontemi == "Cloud" ? 1 : 0;
        // Dil listesi seçimi.
        cmbDil.SelectedIndex = kaynak.Dil == "en" ? 1 : 0;
        // Tema listesi seçimi; IndisBul kimlikten sıra numarasını bulur.
        cmbTema.SelectedIndex = TemaPaleti.IndisBul(kaynak.Tema);
        // Gürültü azaltma kutusu.
        chkGurultuAzaltma.Checked = kaynak.GurultuAzaltma;
        // Kısa ses uyarısı kutusu.
        chkKisaSesUyarisi.Checked = kaynak.KisaSesUyarisi;
        // Kaydı sil kutusu.
        chkKaydiSil.Checked = kaynak.KaydiAnalizdenSonraSil;
        // Onay iste kutusu.
        chkOnayIste.Checked = kaynak.BulutOncesiOnayIste;
        // Geçmişi sakla kutusu.
        chkGecmisiSakla.Checked = kaynak.GecmisiSakla && !oturum.MisafirMi;
        // Mikrofon listesi yenilenir.
        CihazlariYenile();
    }

    // CihazlariYenile: bilgisayardaki mikrofonları listeye yükler.
    private void CihazlariYenile()
    {
        // Test sürerken liste değişmesin diye çıkılır.
        if (testKaydedici != null) return; // test sürerken liste değişmesin

        // "as string": seçili öğe metinse al, değilse null. "??": null ise ayardaki kayıtlı mikrofona düş. Böylece liste yenilense de seçim korunur.
        string? mevcut = cmbMikrofon.SelectedItem as string ?? ayarlar.MikrofonAdi;
        // Güncel mikrofon adları alınır.
        cihazlar = SesKaydedici.CihazlariGetir();
        // Listedeki eski öğeler silinir.
        cmbMikrofon.Items.Clear();

        // Mikrofon yoksa...
        if (cihazlar.Count == 0)
        {
            // ...bilgilendirme yazısı eklenir...
            cmbMikrofon.Items.Add("Mikrofon bulunamadı");
            // ...seçilir...
            cmbMikrofon.SelectedIndex = 0;
            // ...liste pasif yapılır...
            cmbMikrofon.Enabled = false;
            // ...ve test düğmesi de pasif yapılır.
            btnMikrofonTest.Enabled = false;
            // Çıkılır.
            return;
        }

        // cihazlar.ToArray(): listeyi diziye çevirir; AddRange hepsini ekler.
        cmbMikrofon.Items.AddRange(cihazlar.ToArray());
        // Liste aktif.
        cmbMikrofon.Enabled = true;
        // Test düğmesi aktif.
        btnMikrofonTest.Enabled = true;
        // Önceki seçimin yeni listedeki sırası; yoksa -1.
        int sira = mevcut == null ? -1 : cihazlar.IndexOf(mevcut);
        // Bulunduysa o sıra seçilir, bulunamadıysa ilk mikrofon.
        cmbMikrofon.SelectedIndex = sira >= 0 ? sira : 0;
    }

    // Seçilen temayı hemen gösterir; kalıcı olması için Kaydet'e basılmalıdır.
    // TemayiOnizle: seçili temayı hemen uygular (kalıcı değil).
    private void TemayiOnizle()
    {
        // FindForm(): bu sayfanın bağlı olduğu pencereyi bulur.
        var form = FindForm();
        // Pencere henüz yoksa ya da seçim yoksa çık.
        if (form == null || cmbTema.SelectedIndex < 0) return;
        // TemaDegistir: tüm pencereyi yeni renklere boyar.
        Arayuz.TemaDegistir(TemaPaleti.Hepsi[cmbTema.SelectedIndex], form);
    }

    // Kaydet: kutulardaki değerleri ayar nesnesine yazar ve diske kaydeder.
    private void Kaydet()
    {
        // "is string mikrofon": seçili öğe metinse mikrofon adı olarak alınır; mikrofon varsa devam.
        if (cihazlar.Count > 0 && cmbMikrofon.SelectedItem is string mikrofon)
            // Mikrofon adı ayara yazılır.
            ayarlar.MikrofonAdi = mikrofon;

        // Seçili kalite ikinci seçenek mi (44,1 kHz)?
        bool yuksekKalite = cmbKalite.SelectedIndex == 1;
        // Örnekleme hızı seçime göre.
        ayarlar.OrneklemeHizi = yuksekKalite ? 44100 : 16000;
        // Kanal sayısı: stereo ya da mono.
        ayarlar.KanalSayisi = yuksekKalite ? 2 : 1;
        // Seçili süre sırasına karşılık gelen saniye değeri.
        ayarlar.MaksKayitSuresi = SureDegerleri[Math.Max(0, cmbSure.SelectedIndex)];
        // Kaydırıcıdaki hassasiyet.
        ayarlar.Hassasiyet = trkHassasiyet.Value;
        // Seçili temanın kimliği ayara yazılır.
        ayarlar.Tema = TemaPaleti.Hepsi[Math.Max(0, cmbTema.SelectedIndex)].Kimlik;
        // Kısa ses uyarısı kutusunun durumu.
        ayarlar.KisaSesUyarisi = chkKisaSesUyarisi.Checked;
        // Kaydı sil kutusunun durumu.
        ayarlar.KaydiAnalizdenSonraSil = chkKaydiSil.Checked;
        // Geçmiş seçeneği yalnızca üyeler için kaydedilir.
        if (!oturum.MisafirMi) ayarlar.GecmisiSakla = chkGecmisiSakla.Checked;
        // Duzenle(): geçersiz değer varsa düzeltir.
        ayarlar.Duzenle();

        // Kaydet(): ayarlar dosyaya yazılır; başarılıysa true.
        bool basarili = ayarlar.Kaydet();
        // Başarı yeşil, hata kırmızı yazılır.
        lblKaydedildi.ForeColor = basarili ? Arayuz.Basari : Arayuz.Tehlike;
        // Kullanıcıya sonuç mesajı gösterilir.
        lblKaydedildi.Text = basarili ? "✔ Ayarlar kaydedildi." : "✖ Ayarlar kaydedilemedi.";
    }

    // ---------- Mikrofon testi ----------

    // TestiDegistir: test çalışıyorsa durdurur, çalışmıyorsa başlatır.
    private void TestiDegistir()
    {
        // Test sürüyorsa...
        if (testKaydedici != null)
        {
            // ...durdur...
            TestiDurdur();
            // ...ve çık.
            return;
        }
        // Mikrofon yoksa ya da seçim yoksa çık.
        if (cihazlar.Count == 0 || cmbMikrofon.SelectedIndex < 0) return;

        // Test için geçici kaydedici oluşturulur.
        var yeniKaydedici = new SesKaydedici();
        // Seviye değiştikçe çubuk güncellensin.
        yeniKaydedici.SeviyeDegisti += TestSeviyesiDegistiginde;
        // Test bitince TestBittiginde çalışsın.
        yeniKaydedici.Durdu += (_, _) => TestBittiginde();
        // try: mikrofon açılamayabilir.
        try
        {
            // Baslat: dosyayaKaydet: false (adlandırılmış parametre) ile sadece seviye ölçülür, hiçbir dosya yazılmaz. 16000 Hz, 1 kanal.
            yeniKaydedici.Baslat(cmbMikrofon.SelectedIndex, 16000, 1, dosyayaKaydet: false);
        }
        // Hata olursa...
        catch (Exception ex)
        {
            // ...kaynaklar serbest bırakılır...
            yeniKaydedici.Dispose();
            // ...kullanıcıya uyarı penceresi gösterilir (Warning simgesi)...
            MessageBox.Show($"Mikrofon açılamadı: {ex.Message}", "VoiceGuard",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            // ...ve çıkılır.
            return;
        }

        // Test kaydedici alana kaydedilir.
        testKaydedici = yeniKaydedici;
        // Düğme yazısı "Testi Durdur" olur.
        btnMikrofonTest.Text = "Testi Durdur";
        // Zamanlayıcı başlar: 5 saniye sonra test kendiliğinden biter.
        tmrTest.Start(); // 5 saniye sonra kendiliğinden durur
    }

    // TestiDurdur: testi bitirir.
    private void TestiDurdur()
    {
        // Zamanlayıcı durdurulur.
        tmrTest.Stop();
        // Kaydediciye durma komutu verilir.
        testKaydedici?.Durdur();
    }

    // TestBittiginde: test bittiğinde (kullanıcı ya da süre) çalışır.
    private void TestBittiginde()
    {
        // Başka iş parçacığından çağrıldıysa...
        if (InvokeRequired)
        {
            // ...işi ana iş parçacığına yönlendirir (arayüz sadece orada güncellenebilir)...
            BeginInvoke(new Action(TestBittiginde));
            // ...ve çıkar.
            return;
        }
        // Zamanlayıcı durdurulur.
        tmrTest.Stop();
        // Kaydedici serbest bırakılır.
        testKaydedici?.Dispose();
        // Test yok (null).
        testKaydedici = null;
        // Düğme yazısı eski haline döner.
        btnMikrofonTest.Text = "Mikrofonu Test Et";
        // Seviye çubuğu sıfırlanır.
        pnlMikrofonDolgu.Width = 0;
    }

    // TestSeviyesiDegistiginde: ses seviyesi geldiğinde çağrılır (arka plan iş parçacığı).
    private void TestSeviyesiDegistiginde(object? sender, float seviye)
    {
        // Pencere hazır değilse çık.
        if (!IsHandleCreated || IsDisposed) return;
        // try: kapanırken hata verebilir.
        try
        {
            // BeginInvoke: güncellemeyi ana iş parçacığına gönderir.
            BeginInvoke(new Action(() =>
                // Karekökle ölçeklenen seviye, şerit genişliğiyle çarpılıp çubuk genişliği yapılır.
                pnlMikrofonDolgu.Width = (int)(Math.Sqrt(Math.Clamp(seviye, 0f, 1f)) * pnlMikrofonSeviyesi.Width)));
        }
        // Pencere kapanırken oluşan hata...
        catch (InvalidOperationException)
        {
            // Form kapanırken oluşabilir; yok sayılır.
        }
    }

    /// <summary>Uygulama kapanırken çağrılır.</summary>
    // Kapat: uygulama kapanırken çağrılır.
    public void Kapat()
    {
        // Test zamanlayıcısı durdurulur.
        tmrTest.Stop();
        // Test kaydedicisi serbest bırakılır.
        testKaydedici?.Dispose();
        // null yapılır.
        testKaydedici = null;
    }

    // Ayarlar sayfasından çıkılınca, kaydedilmemiş tema önizlemesi geri alınır.
    // OnizlemeyiGeriAl: kaydedilmemiş tema önizlemesini geri alır.
    private void OnizlemeyiGeriAl()
    {
        // Pencere yoksa çık.
        if (FindForm() == null) return;
        // Liste seçimi kayıtlı temaya döner; bu da SelectedIndexChanged olayını tetikleyip temayı geri yükler.
        cmbTema.SelectedIndex = TemaPaleti.IndisBul(ayarlar.Tema);
    }

    // Üyenin tüm geçmişini onay aldıktan sonra siler.
    private void GecmisiTemizle()
    {
        // Misafirin geçmişi olmadığı için yapılacak bir şey yok.
        if (oturum.MisafirMi) return;
        var cevap = MessageBox.Show("Tüm analiz geçmişi ve kayıtlı ses kopyaları kalıcı olarak silinsin mi?",
            "VoiceGuard", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes) return;

        merkez.GecmisiTemizle(oturum.Kullanici!.Id);
        lblKaydedildi.ForeColor = Arayuz.Basari;
        lblKaydedildi.Text = "✔ Geçmiş temizlendi.";
    }
}
