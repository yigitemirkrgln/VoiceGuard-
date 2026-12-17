// using System.Diagnostics: Stopwatch (kronometre) sınıfı için gerekir.
using System.Diagnostics;
// using: Sınıflar klasöründeki sınıfları kısa isimle kullanır.
using VoiceGuard.Sınıflar;

// namespace: bu sayfa "Formlar" kutusunda yer alır.
namespace VoiceGuard.Formlar;

/// <summary>Analiz sekmesi: dosya yükleme veya mikrofonla ses kaydı.</summary>
// UserControl: pencerenin içine yerleştirilebilen, kendi içinde denetimler barındıran hazır bir "sayfa" sınıfıdır. Burada Analiz sekmesinin içeriğidir.
public sealed class AnalizSayfasi : UserControl
{
    // enum Mod: iki çalışma biçimi: Dosya (dosya yükleme) ve Kayit (mikrofonla kayıt). private: sadece bu sınıfta kullanılır.
    private enum Mod { Dosya, Kayit }

    // Ayar nesnesi; ana formdan gelir ve tüm sayfalarda paylaşılır.
    private readonly UygulamaAyarlari ayarlar;
    // Oturum: üye mi misafir mi? Misafirin test hakkı ve geçmiş davranışı buna bağlıdır.
    private readonly Oturum oturum;
    // Kayıt merkezi: geçmişe ekleme ve misafir kotasını sayma burada yapılır.
    private readonly KayitMerkezi merkez;
    // Analiz motoru: IAnalizMotoru arayüzü sayesinde simülasyon yerine gerçek model takılabilir.
    private readonly IAnalizMotoru motor;

    /// <summary>Kullanıcının giriş ya da kayıt ekranına yönlendirilmesi gerektiğinde tetiklenir (misafirin 5. testi sonrası).</summary>
    public event EventHandler<GirisHedefi>? YonlendirmeIstendi;

    /// <summary>Bir test tamamlandığında tetiklenir; üstteki kalan hak yazısı güncellensin diye.</summary>
    public event EventHandler? TestYapildi;
    // Panel: başka denetimleri içeren kutu. "new()": alan tanımlanırken nesne hemen oluşturulur. pnlSegment: üstteki "Dosya Yükle / Ses Kaydet" geçiş çubuğu.
    private readonly Panel pnlSegment = new();
    // Button: düğme. "Dosya Yükle" geçiş düğmesi.
    private readonly Button btnDosyaYukle = new();
    // "Ses Kaydet" geçiş düğmesi.
    private readonly Button btnSesKaydet = new();
    // Dosya sürükle-bırak alanının paneli.
    private readonly Panel pnlSurukleBirak = new();
    // Ses kaydı alanının paneli.
    private readonly Panel pnlKayit = new();
    // Ses seviyesi çubuğunun gri arka şeridi.
    private readonly Panel pnlSeviyeCubugu = new();
    // Ses seviyesi çubuğunun renkli dolu kısmı.
    private readonly Panel pnlSeviyeDolgu = new();
    // Label: yazı etiketi. "Hazır / Kaydediliyor" durumunu gösterir.
    private readonly Label lblKayitDurumu = new();
    // Kayıt süresini gösteren büyük sayaç yazısı.
    private readonly Label lblSayac = new();
    // Bilgi kartının başlığı ("Dosya bilgileri" gibi).
    private readonly Label lblBilgiBasligi = new();
    // Label[]: etiket dizisi. Kartın satır başlıkları (Ad, Tür, Boyut ya da Mikrofon, Süre, Biçim). "{ new(), new(), new() }": 3 etiket.
    private readonly Label[] lblBasliklar = { new(), new(), new() };
    // Kartın değer etiketleri (dosya adı, boyutu...).
    private readonly Label[] lblDegerler = { new(), new(), new() };
    // Altta duran durum mesajı etiketi.
    private readonly Label lblDurum = new();
    // Soldaki ana düğme: dosya modunda "Dosya Seç", kayıt modunda "Kaydı Başlat/Durdur".
    private readonly Button btnAnaIslem = new();
    // "Temizle" düğmesi.
    private readonly Button btnTemizle = new();
    // "Analiz Et" düğmesi.
    private readonly Button btnAnalizEt = new();
    // System.Windows.Forms.Timer: belirli aralıklarla (200 ms) olay üreten zamanlayıcı; kayıt süresini ekranda güncellemek için kullanılır.
    private readonly System.Windows.Forms.Timer tmrSayac = new() { Interval = 200 };
    // Stopwatch: gerçek geçen süreyi ölçen kronometre.
    private readonly Stopwatch kronometre = new();

    // Şu anki mod; ilk değeri Dosya.
    private Mod mod = Mod.Dosya;
    // SesKaydedici?: mikrofon kaydedici nesnesi; kayıt yokken null olabilir ("?").
    private SesKaydedici? kaydedici;
    // bool: kayıt şu an sürüyor mu?
    private bool kayitSuruyor;
    // Seçilen ses dosyasının yolu; seçili dosya yoksa null.
    private string? dosyaYolu;
    // Alınan mikrofon kaydının geçici dosya yolu.
    private string? kayitYolu;

    // Yapıcı metot: sayfa oluşturulurken çalışır; ayarlar parametresi ana formdan gelir.
    public AnalizSayfasi(UygulamaAyarlari ayarlar, Oturum oturum, KayitMerkezi merkez, IAnalizMotoru motor)
    {
        // this.ayarlar = ayarlar: aynı isimli alan ile parametreyi ayırmak için "this" kullanılır; parametre alana kaydedilir.
        this.ayarlar = ayarlar;
        // Yeni parametreler de alanlara kaydedilir.
        this.oturum = oturum;
        this.merkez = merkez;
        this.motor = motor;
        // Dock = Fill: sayfa üst panelin tüm alanını kaplar.
        Dock = DockStyle.Fill;
        // Arka plan rengi temanın zemin rengidir.
        BackColor = Arayuz.Zemin;

        // Geçiş çubuğunu oluşturan metot çağrılır.
        SegmentOlustur();
        // Dosya sürükle-bırak alanını kurar.
        SurukleAlaniOlustur();
        // Ses kayıt alanını kurar.
        KayitAlaniOlustur();
        // Bilgi kartını kurar.
        BilgiKartiOlustur();
        // Alt bölümü (durum, düğmeler, bilgiNotu) kurar.
        AltBolumOlustur();

        // Tick: zamanlayıcı her tıkladığında (200 ms) çalışan olay; sayaç yazısını günceller.
        tmrSayac.Tick += (_, _) => SayacTikladiginda();
        // Başlangıçta dosya modu seçilir.
        ModuAyarla(Mod.Dosya);
        // Tüm denetim alanlarının Name özelliğini alan adıyla eşler.
        Arayuz.AlanAdlariniAta(this);
    }

    // ---------- Arayüz ----------

    // SegmentOlustur: üstteki iki geçiş düğmesini kuran metot.
    private void SegmentOlustur()
    {
        // SetBounds(x, y, genişlik, yükseklik): konum ve boyutu tek satırda verir.
        pnlSegment.SetBounds(20, 20, 520, 36);
        // Çubuğun zemin rengi.
        pnlSegment.BackColor = Arayuz.SegmentZemin;
        // Dosya Yükle düğmesinin konumu (çubuğun içinde 3 piksel boşlukla).
        btnDosyaYukle.SetBounds(3, 3, 255, 30);
        // Ses Kaydet düğmesinin konumu.
        btnSesKaydet.SetBounds(262, 3, 255, 30);
        // Düğme yazısı.
        btnDosyaYukle.Text = "Dosya Yükle";
        // Düğme yazısı.
        btnSesKaydet.Text = "Ses Kaydet";
        // Click: tıklama olayı. "(_, _) =>": parametreleri kullanmayan küçük metot. Tıklanınca dosya moduna geçilir.
        btnDosyaYukle.Click += (_, _) => ModuAyarla(Mod.Dosya);
        // Tıklanınca kayıt moduna geçilir.
        btnSesKaydet.Click += (_, _) => ModuAyarla(Mod.Kayit);
        // Controls.Add: düğmeyi panelin içine yerleştirir.
        pnlSegment.Controls.Add(btnDosyaYukle);
        // İkinci düğme de panele eklenir.
        pnlSegment.Controls.Add(btnSesKaydet);
        // Panel sayfaya eklenir; ekle edilmeyen denetim görünmez.
        Controls.Add(pnlSegment);
    }

    private void SurukleAlaniOlustur()
    {
        // Sürükle-bırak alanının konumu ve boyutu.
        pnlSurukleBirak.SetBounds(20, 68, 520, 140);
        // Arka planı kart rengi.
        pnlSurukleBirak.BackColor = Arayuz.Kart;
        // BorderStyle.FixedSingle: ince tek çizgili kenarlık.
        pnlSurukleBirak.BorderStyle = BorderStyle.FixedSingle;
        // AllowDrop = true: bu panele dosya bırakılabilir.
        pnlSurukleBirak.AllowDrop = true;

        // Panel içindeki yönlendirici yazıyı gösteren etiket (kod içinde yerel değişken).
        var lblSurukleBirak = new Label
        {
            // Name: kod adı.
            Name = "lblSurukleBirak",
            // Dock = Fill: etiket panelin tamamını kaplar.
            Dock = DockStyle.Fill,
            // Yazı hem yatay hem dikey ortalanır.
            TextAlign = ContentAlignment.MiddleCenter,
            // Soluk yazı rengi.
            ForeColor = Arayuz.Soluk,
            // El imleci: tıklanabilir olduğunu belli eder.
            Cursor = Cursors.Hand,
            // Etiket üzerine de dosya bırakılabilsin diye AllowDrop açılır.
            AllowDrop = true,
            // Yazı tipi: Segoe UI, 10 punto.
            Font = new Font("Segoe UI", 10f),
            // Text: gösterilen yönlendirme yazısı. \r\n satır sonu demektir.
            Text = "Ses dosyasını buraya sürükleyin\r\nveya tıklayarak seçin\r\n\r\nWAV · MP3 · FLAC · OGG · M4A"
        };

        // foreach: iki denetim (panel ve etiket) için aynı işlemi yapar. "new Control[] { ... }": denetim dizisi.
        foreach (Control c in new Control[] { pnlSurukleBirak, lblSurukleBirak })
        {
            // DragEnter: dosya alanın üzerine gelince; SurukleGirdi çağrılır (bırakmaya izin verilir mi karar verir).
            c.DragEnter += SurukleGirdi;
            // DragDrop: dosya bırakılınca; SurukleBirakildi çağrılır.
            c.DragDrop += SurukleBirakildi;
        }
        // Etikete tıklanınca dosya seçme penceresi açılır.
        lblSurukleBirak.Click += (_, _) => DosyaSec();

        // Etiket panelin içine konur.
        pnlSurukleBirak.Controls.Add(lblSurukleBirak);
        // Panel sayfaya eklenir.
        Controls.Add(pnlSurukleBirak);
    }

    private void KayitAlaniOlustur()
    {
        // Kayıt alanının konumu ve boyutu (dosya alanıyla aynı yerde durur; sadece biri görünür).
        pnlKayit.SetBounds(20, 68, 520, 140);
        // Arka plan rengi.
        pnlKayit.BackColor = Arayuz.Kart;
        // İnce kenarlık.
        pnlKayit.BorderStyle = BorderStyle.FixedSingle;
        // Paint: panel çizildiğinde çalışan olay; kayıt simgesini kendimiz çizeriz. "e" çizim araçlarını taşır.
        pnlKayit.Paint += (_, e) =>
        {
            // SmoothingMode.AntiAlias: daire kenarları yumuşak çizilir.
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            // SolidBrush: tek renkli fırça. Kayıt sürüyorsa kırmızı (Tehlike), değilse koyu (Birincil). "? :" üçlü operatör: koşula göre seçim yapar. using var: iş bitince otomatik silinir.
            using var dolguFircasi = new SolidBrush(kayitSuruyor ? Arayuz.Tehlike : Arayuz.Birincil);
            // İç şekil için OnRenk (genelde beyaz) fırça.
            using var beyazFircasi = new SolidBrush(Arayuz.OnRenk);
            // FillEllipse: dolu daire çizer (x, y, genişlik, yükseklik).
            e.Graphics.FillEllipse(dolguFircasi, 24, 38, 64, 64);
            // if: kayıt sürüyorsa...
            if (kayitSuruyor)
                // ...durdur simgesi olarak beyaz kare çizilir.
                e.Graphics.FillRectangle(beyazFircasi, 44, 58, 24, 24);
            // değilse...
            else
                // ...kayıt simgesi olarak beyaz nokta (küçük daire) çizilir.
                e.Graphics.FillEllipse(beyazFircasi, 46, 60, 20, 20);
        };

        // Durum yazısının (Hazır / Kaydediliyor) konumu.
        lblKayitDurumu.SetBounds(108, 22, 380, 22);
        // Kalın 10 punto yazı.
        lblKayitDurumu.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        // Başlangıç yazısı.
        lblKayitDurumu.Text = "Hazır";
        // Soluk renk.
        lblKayitDurumu.ForeColor = Arayuz.Soluk;

        // Sayaç yazısının konumu.
        lblSayac.SetBounds(108, 46, 380, 46);
        // Büyük (26 punto) kalın yazı.
        lblSayac.Font = new Font("Segoe UI", 26f, FontStyle.Bold);
        // Ana yazı rengi.
        lblSayac.ForeColor = Arayuz.Yazi;
        // Başlangıç değeri 00:00.
        lblSayac.Text = "00:00";

        // Seviye çubuğu arka şeridi: 380x10 piksel.
        pnlSeviyeCubugu.SetBounds(108, 104, 380, 10);
        // Şerit rengi.
        pnlSeviyeCubugu.BackColor = Arayuz.SegmentZemin;
        // Dock = Left: dolu kısım soldan başlayıp sağa doğru uzar.
        pnlSeviyeDolgu.Dock = DockStyle.Left;
        // Width = 0: başlangıçta boş.
        pnlSeviyeDolgu.Width = 0;
        // Vurgu rengi.
        pnlSeviyeDolgu.BackColor = Arayuz.Vurgu;
        // Dolu kısım şeridin içine eklenir.
        pnlSeviyeCubugu.Controls.Add(pnlSeviyeDolgu);

        // Durum etiketi kayıt paneline eklenir.
        pnlKayit.Controls.Add(lblKayitDurumu);
        // Sayaç eklenir.
        pnlKayit.Controls.Add(lblSayac);
        // Seviye çubuğu eklenir.
        pnlKayit.Controls.Add(pnlSeviyeCubugu);
        // Kayıt paneli sayfaya eklenir.
        Controls.Add(pnlKayit);
    }

    private void BilgiKartiOlustur()
    {
        // Bilgi kartı paneli (yerel değişken). Ad, konum, boyut ve renk atanır.
        var pnlKart = new Panel
        {
            // Kodda görünecek ad.
            Name = "pnlBilgiKarti",
            // Location: sol-üst köşe.
            Location = new Point(20, 222),
            // Size: 520x116 piksel.
            Size = new Size(520, 116),
            // Kart rengi.
            BackColor = Arayuz.Kart,
            // Kenarlık.
            BorderStyle = BorderStyle.FixedSingle
        };

        // Kart başlığının konumu.
        lblBilgiBasligi.SetBounds(16, 10, 480, 20);
        // Küçük kalın yazı.
        lblBilgiBasligi.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        // Soluk renk.
        lblBilgiBasligi.ForeColor = Arayuz.Soluk;
        // Başlık karta eklenir.
        pnlKart.Controls.Add(lblBilgiBasligi);

        // for: 3 satırı (başlık + değer çifti) aynı kodla üretir; i satır numarasıdır.
        for (int i = 0; i < 3; i++)
        {
            // Başlık etiketinin konumu; "36 + i * 24" her satırı 24 piksel aşağı kaydırır.
            lblBasliklar[i].SetBounds(16, 36 + i * 24, 80, 22);
            // Soluk başlık rengi.
            lblBasliklar[i].ForeColor = Arayuz.Soluk;
            // Yazı tipi.
            lblBasliklar[i].Font = new Font("Segoe UI", 9.5f);
            // Değer etiketinin konumu (başlığın sağında).
            lblDegerler[i].SetBounds(100, 36 + i * 24, 400, 22);
            // Değer yazı rengi.
            lblDegerler[i].ForeColor = Arayuz.Yazi;
            // Yazı tipi.
            lblDegerler[i].Font = new Font("Segoe UI", 9.5f);
            // AutoEllipsis: yazı sığmazsa sonuna "..." koyar (uzun dosya adları için).
            lblDegerler[i].AutoEllipsis = true;
            // Başlık etiketi karta eklenir.
            pnlKart.Controls.Add(lblBasliklar[i]);
            // Değer etiketi karta eklenir.
            pnlKart.Controls.Add(lblDegerler[i]);
        }
        // Kart sayfaya eklenir.
        Controls.Add(pnlKart);
    }

    private void AltBolumOlustur()
    {
        // Durum mesajı etiketinin konumu.
        lblDurum.SetBounds(20, 350, 520, 22);
        // Uzun mesaj sığmazsa "..." ile kısaltılır.
        lblDurum.AutoEllipsis = true;
        // Yazı tipi.
        lblDurum.Font = new Font("Segoe UI", 9.5f);

        // Ana düğmenin konumu.
        btnAnaIslem.SetBounds(20, 384, 150, 42);
        // Temizle düğmesinin konumu.
        btnTemizle.SetBounds(180, 384, 110, 42);
        // Analiz Et düğmesinin konumu.
        btnAnalizEt.SetBounds(390, 384, 150, 42);
        // Temizle düğmesinin yazısı.
        btnTemizle.Text = "Temizle";
        // Analiz Et düğmesinin yazısı.
        btnAnalizEt.Text = "Analiz Et";
        // DugmeBicimle: düğmeye türüne uygun renk ve yazı tipini uygular. İkincil = beyaz.
        Arayuz.DugmeBicimle(btnAnaIslem, DugmeTuru.Ikincil);
        // Temizle de ikincil düğme.
        Arayuz.DugmeBicimle(btnTemizle, DugmeTuru.Ikincil);
        // Analiz Et birincil (koyu) düğmedir.
        Arayuz.DugmeBicimle(btnAnalizEt, DugmeTuru.Birincil);

        // Ana düğmeye tıklanınca çalışacak kod bloğu.
        btnAnaIslem.Click += (_, _) =>
        {
            // if: dosya modundaysa dosya seçme penceresini açar...
            if (mod == Mod.Dosya) DosyaSec();
            // ...değilse kaydı başlatır ya da durdurur.
            else KaydiDegistir();
        };
        // Temizle tıklanınca seçim sıfırlanır.
        btnTemizle.Click += (_, _) => SecimiTemizle();
        // Analiz Et tıklanınca AnalizEt çalışır.
        btnAnalizEt.Click += (_, _) => AnalizEt();

        // Alttaki bilgilendirme notu için etiket (konum ve boyut dahil).
        var lblUyari = Arayuz.EtiketOlustur("Not: Sonuçlar kesin doğrulama veya kanıt niteliği taşımaz.",
            20, 436, 520, 20, Arayuz.Soluk, 8.5f);

        // Durum etiketi sayfaya eklenir.
        Controls.Add(lblDurum);
        // Ana düğme eklenir.
        Controls.Add(btnAnaIslem);
        // Temizle düğmesi eklenir.
        Controls.Add(btnTemizle);
        // Analiz Et düğmesi eklenir.
        Controls.Add(btnAnalizEt);
        // Not etiketi eklenir.
        Controls.Add(lblUyari);
    }

    // ---------- Mod ve durum ----------

    // ModuAyarla: Dosya ya da Kayıt moduna geçer. Parametre m istenen moddur.
    private void ModuAyarla(Mod m)
    {
        // Kayıt sürüyorsa mod değiştirilemez; metottan çıkılır (return).
        if (kayitSuruyor) return;

        // Seçilen mod alana kaydedilir.
        mod = m;
        // Visible: sürükle-bırak alanı sadece dosya modunda görünür ("==" eşit mi diye karşılaştırır).
        pnlSurukleBirak.Visible = m == Mod.Dosya;
        // Kayıt alanı sadece kayıt modunda görünür.
        pnlKayit.Visible = m == Mod.Kayit;
        // Geçiş düğmelerini seçili/seçili değil görünümüne boyar.
        Arayuz.SegmentBicimle(btnDosyaYukle, m == Mod.Dosya);
        // Aynı işlem Ses Kaydet düğmesi için.
        Arayuz.SegmentBicimle(btnSesKaydet, m == Mod.Kayit);

        // Üçlü operatör: koşul ? A : B. Moda göre kart başlığı seçilir.
        lblBilgiBasligi.Text = m == Mod.Dosya ? "Dosya bilgileri" : "Kayıt bilgileri";
        // 1. satır başlığı moda göre "Ad" ya da "Mikrofon".
        lblBasliklar[0].Text = m == Mod.Dosya ? "Ad" : "Mikrofon";
        // 2. satır başlığı: "Tür" ya da "Süre".
        lblBasliklar[1].Text = m == Mod.Dosya ? "Tür" : "Süre";
        // 3. satır başlığı: "Boyut" ya da "Biçim".
        lblBasliklar[2].Text = m == Mod.Dosya ? "Boyut" : "Biçim";
        // Ana düğmenin yazısı moda göre değişir.
        btnAnaIslem.Text = m == Mod.Dosya ? "Dosya Seç" : "Kaydı Başlat";
        // Mod değişince eski seçim temizlenir.
        SecimiTemizle();
    }

    // SecimiTemizle: seçili dosyayı/kaydı ve ekrandaki bilgileri sıfırlar.
    private void SecimiTemizle()
    {
        // null: "hiçbir şey seçili değil" demektir.
        dosyaYolu = null;
        // Varsa önceki kayıt dosyası silinir.
        KayitDosyasiniSil();
        // foreach: tüm değer etiketlerini gezip "—" yazar.
        foreach (var v in lblDegerler) v.Text = "—";
        // Sayaç sıfırlanır.
        lblSayac.Text = "00:00";
        // Seviye çubuğu boşaltılır.
        SeviyeAyarla(0);
        // Enabled = false: Analiz Et düğmesi pasif olur (analiz edilecek bir şey yok).
        btnAnalizEt.Enabled = false;
        // Durum mesajı moda göre yazılır.
        DurumYaz(mod == Mod.Dosya ? "Henüz dosya seçilmedi." : "Henüz kayıt yapılmadı.", Arayuz.Soluk);
    }

    // DurumYaz: alttaki durum etiketine verilen renkte mesaj yazar.
    private void DurumYaz(string metin, Color renk)
    {
        // Mesaj rengi.
        lblDurum.ForeColor = renk;
        // Mesaj metni.
        lblDurum.Text = metin;
    }

    // Hata: seçimi temizler ve kırmızı hata mesajı gösterir.
    private void Hata(string mesaj)
    {
        // Önce temizlik yapılır.
        SecimiTemizle();
        // "✖ " işaretiyle birlikte kırmızı hata yazılır.
        DurumYaz("✖ " + mesaj, Arayuz.Tehlike);
    }

    // ---------- Dosya yükleme ----------

    // DosyaSec: dosya seçme penceresini açar.
    private void DosyaSec()
    {
        // OpenFileDialog: Windows'un standart "Aç" penceresi. using var: iş bitince otomatik kapanır/silinir.
        using var diyalog = new OpenFileDialog
        {
            // Pencere başlığı.
            Title = "Ses dosyası seçin",
            // Filter: dosya türü filtresi; "|" ile ad ve desen çiftleri ayrılır.
            Filter = "Ses dosyaları|*.wav;*.mp3;*.flac;*.ogg;*.m4a|Tüm dosyalar|*.*"
        };
        // ShowDialog: pencereyi gösterir ve kullanıcı Tamam derse DialogResult.OK döner.
        if (diyalog.ShowDialog() == DialogResult.OK)
            // FileName: seçilen dosyanın tam yolu; DosyaYukle ile kontrol edilir.
            DosyaYukle(diyalog.FileName);
    }

    // SurukleGirdi: dosya sürüklenip alana girdiğinde çağrılır. DragEventArgs sürüklenen veriyi taşır.
    private void SurukleGirdi(object? sender, DragEventArgs e)
    {
        // e.Data?.GetDataPresent(FileDrop): sürüklenen şey dosya mı? "?." null ise hata vermez.
        e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true
            // Dosyaysa Copy imleci (bırakılabilir)...
            ? DragDropEffects.Copy
            // ...değilse bırakma yasağı imleci gösterilir.
            : DragDropEffects.None;
    }

    // SurukleBirakildi: dosya bırakıldığında çağrılır.
    private void SurukleBirakildi(object? sender, DragEventArgs e)
    {
        // GetData(FileDrop): bırakılan dosya yollarını alır; "is string[] dosyalar" dosya yolu dizisi olarak yakalar; en az bir dosya olmalıdır.
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] dosyalar && dosyalar.Length > 0)
        {
            // İlk dosya yüklenir.
            DosyaYukle(dosyalar[0]);
            // Birden fazla dosya bırakıldıysa ve ilki geçerliyse...
            if (dosyalar.Length > 1 && dosyaYolu != null)
                // ...kullanıcıya yalnızca ilkinin alındığı söylenir ("+=" metne ekler).
                lblDurum.Text += " Yalnızca ilk dosya alındı.";
        }
    }

    // DosyaYukle: verilen yolu doğrular ve ekranda gösterir.
    private void DosyaYukle(string yol)
    {
        // Dogrula: dosya geçerliyse null, değilse hata mesajı döner.
        string? hataMesaji = SesDosyasiDogrulayici.Dogrula(yol);
        // Hata varsa...
        if (hataMesaji != null)
        {
            // ...mesaj gösterilir...
            Hata(hataMesaji);
            // ...ve metottan çıkılır.
            return;
        }

        // FileInfo: dosya bilgisi (ad, boyut, uzantı).
        var bilgi = new FileInfo(yol);
        // FullName: dosyanın tam yolu saklanır.
        dosyaYolu = bilgi.FullName;
        // Name: sadece dosya adı ekrana yazılır.
        lblDegerler[0].Text = bilgi.Name;
        // Uzantı: TrimStart('.') baştaki noktayı siler, ToUpperInvariant büyük harfe çevirir ("wav" -> "WAV").
        lblDegerler[1].Text = bilgi.Extension.TrimStart('.').ToUpperInvariant();
        // Boyut okunabilir biçime (KB/MB) çevrilir.
        lblDegerler[2].Text = BoyutBicimle(bilgi.Length);
        // Dosya geçerli olduğu için Analiz Et açılır.
        btnAnalizEt.Enabled = true;
        // Yeşil başarı mesajı.
        DurumYaz("✔ Dosya hazır.", Arayuz.Basari);
    }

    // ---------- Ses kaydı ----------

    // KaydiDegistir: kayıt sürüyorsa durdurur, sürmüyorsa başlatır (tek düğmeyle aç/kapa).
    private void KaydiDegistir()
    {
        // Kayıt sürüyorsa durdur.
        if (kayitSuruyor) KaydiDurdur();
        // Değilse başlat.
        else KaydiBaslat();
    }

    // KaydiBaslat: mikrofonu seçip kaydı başlatır.
    private void KaydiBaslat()
    {
        // Bilgisayardaki mikrofon adlarının listesi.
        List<string> cihazlar = SesKaydedici.CihazlariGetir();
        // Count == 0: hiç mikrofon yok.
        if (cihazlar.Count == 0)
        {
            // Kullanıcıya hata gösterilir.
            Hata("Mikrofon bulunamadı. Bir mikrofon bağlayıp tekrar deneyin.");
            // Başlatmadan çıkılır.
            return;
        }

        // Math.Max(0, ...): bulunamazsa IndexOf -1 döner; Max ile 0'a (ilk mikrofon) çekilir. Üçlü operatör: ayarda isim yoksa 0.
        int cihaz = ayarlar.MikrofonAdi == null ? 0 : Math.Max(0, cihazlar.IndexOf(ayarlar.MikrofonAdi));
        // Önceki kayıt ve mesajlar temizlenir.
        SecimiTemizle();

        // Yeni kaydedici nesnesi oluşturulur.
        var yeniKaydedici = new SesKaydedici();
        // "+=": olaya abone olur; ses seviyesi değiştikçe SeviyeDegistiginde çalışır.
        yeniKaydedici.SeviyeDegisti += SeviyeDegistiginde;
        // Kayıt bitince KayitBittiginde çalışır.
        yeniKaydedici.Durdu += KayitBittiginde;
        // try: mikrofon açılamayabilir; hata yakalanır.
        try
        {
            // Baslat: seçilen mikrofon, örnekleme hızı ve kanal sayısıyla kaydı başlatır.
            yeniKaydedici.Baslat(cihaz, ayarlar.OrneklemeHizi, ayarlar.KanalSayisi);
        }
        // catch (Exception ex): her türlü hatayı yakalar; ex hata bilgisini taşır.
        catch (Exception ex)
        {
            // Dispose: yarım kalan kaynaklar serbest bırakılır.
            yeniKaydedici.Dispose();
            // Hata mesajı ex.Message (teknik açıklama) ile gösterilir.
            Hata($"Kayıt başlatılamadı: {ex.Message}");
            // return: kayıt başlamadığı için çıkılır.
            return;
        }

        // Başarılı kaydedici alana kaydedilir.
        kaydedici = yeniKaydedici;
        // Kayıt sürüyor bayrağı true.
        kayitSuruyor = true;
        // Restart: kronometre sıfırlanıp başlar.
        kronometre.Restart();
        // Start: zamanlayıcı başlar; sayaç her 200 ms güncellenir.
        tmrSayac.Start();

        // Hangi mikrofonun kullanıldığı gösterilir.
        lblDegerler[0].Text = cihazlar[cihaz];
        // Süre 00:00.
        lblDegerler[1].Text = "00:00";
        // Biçim ayara göre yazılır.
        lblDegerler[2].Text = ayarlar.OrneklemeHizi == 44100 ? "WAV · 44,1 kHz · stereo" : "WAV · 16 kHz · mono";
        // Durum yazısı "Kaydediliyor".
        lblKayitDurumu.Text = "● Kaydediliyor";
        // Kırmızı renk.
        lblKayitDurumu.ForeColor = Arayuz.Tehlike;
        // Ana düğme yazısı "Kaydı Durdur" olur.
        btnAnaIslem.Text = "Kaydı Durdur";
        // Ana düğme kırmızı (Tehlike) türüne geçer.
        Arayuz.TuruAyarla(btnAnaIslem, DugmeTuru.Tehlike);
        // Kayıt sürerken mod değiştirmeyi engellemek için geçiş düğmeleri pasifleştirilir.
        btnDosyaYukle.Enabled = false;
        // Aynı şekilde Ses Kaydet düğmesi.
        btnSesKaydet.Enabled = false;
        // Temizle de pasif.
        btnTemizle.Enabled = false;
        // Alt mesaj.
        DurumYaz("Kayıt sürüyor. Bitirmek için “Kaydı Durdur”a basın.", Arayuz.Tehlike);
        // Invalidate: kayıt simgesi (daire/kare) yeniden çizilir.
        pnlKayit.Invalidate();
    }

    // KaydiDurdur: kaydı durdurma isteği gönderir.
    private void KaydiDurdur()
    {
        // Kayıt yoksa ya da zaten durdurma işlemi sürüyorsa (düğme pasifse) çık.
        if (!kayitSuruyor || !btnAnaIslem.Enabled) return;
        // Çift tıklamayı engellemek için düğme pasif yapılır.
        btnAnaIslem.Enabled = false;
        // Durdur: kaydediciye durma komutu verir (sonuç KayitBittiginde ile gelir).
        kaydedici?.Durdur();
    }

    // KayitBittiginde: kayıt tamamlandığında çağrılır.
    private void KayitBittiginde(object? sender, Exception? hataMesaji)
    {
        // InvokeRequired: bu kod başka bir iş parçacığından mı çağrıldı? Arayüz sadece ana iş parçacığında değiştirilebilir.
        if (InvokeRequired)
        {
            // BeginInvoke: işi arayüz iş parçacığına sıraya koyar. new Action(...): çalıştırılacak küçük işlem.
            BeginInvoke(new Action(() => KayitBittiginde(sender, hataMesaji)));
            // Bu iş parçacığından çık; asıl iş ana iş parçacığında yapılacak.
            return;
        }

        // Sayaç durdurulur.
        tmrSayac.Stop();
        // Kronometre durdurulur.
        kronometre.Stop();
        // TimeSpan: zaman aralığı; kayıt süresi buraya alınır.
        TimeSpan sure = kronometre.Elapsed;
        // Kaydın dosya yolu kaydedicinin içinden alınır.
        string? yol = kaydedici?.CikisYolu;
        // Kaydedici kaynakları serbest bırakılır.
        kaydedici?.Dispose();
        // null: artık kaydedici yok.
        kaydedici = null;
        // Kayıt bitti.
        kayitSuruyor = false;

        // Durum yazısı "Hazır".
        lblKayitDurumu.Text = "Hazır";
        // Soluk renk.
        lblKayitDurumu.ForeColor = Arayuz.Soluk;
        // Ana düğme yazısı yeniden "Kaydı Başlat".
        btnAnaIslem.Text = "Kaydı Başlat";
        // Düğme türü tekrar ikincil (beyaz).
        Arayuz.TuruAyarla(btnAnaIslem, DugmeTuru.Ikincil);
        // Düğme tekrar aktif.
        btnAnaIslem.Enabled = true;
        // Geçiş düğmeleri tekrar aktif.
        btnDosyaYukle.Enabled = true;
        // Aynı şekilde.
        btnSesKaydet.Enabled = true;
        // Temizle tekrar aktif.
        btnTemizle.Enabled = true;
        // Kayıt simgesi güncellenir.
        pnlKayit.Invalidate();

        // Kayıt sırasında hata varsa...
        if (hataMesaji != null)
        {
            // ...yarım dosya silinir...
            SilmeyiDene(yol);
            // ...hata mesajı gösterilir...
            Hata($"Kayıt sırasında hata oluştu: {hataMesaji.Message}");
            // ...ve çıkılır.
            return;
        }
        // Yol yoksa, dosya yoksa ya da boyutu 44 bayta (sadece WAV başlığı) eşit/küçükse kayıt boştur. "||": veya.
        if (yol == null || !File.Exists(yol) || new FileInfo(yol).Length <= 44)
        {
            // Boş dosya silinir.
            SilmeyiDene(yol);
            // Kullanıcıya mikrofon ayarlarını kontrol etmesi söylenir.
            Hata("Kayıt boş. Mikrofon ayarlarınızı kontrol edin.");
            // Çıkılır.
            return;
        }

        // Sağlam kayıt yolu saklanır; analiz bunu kullanır.
        kayitYolu = yol;
        // Gerçek süre bilgi kartına yazılır.
        lblDegerler[1].Text = SureBicimle(sure);
        // Analiz Et açılır.
        btnAnalizEt.Enabled = true;
        // Kısa ses uyarısı açıksa ve kayıt 3 saniyeden kısaysa...
        if (ayarlar.KisaSesUyarisi && sure.TotalSeconds < 3)
            // ...turuncu uyarı gösterilir.
            DurumYaz("⚠ Kayıt 3 saniyeden kısa; sonuç güvenilir olmayabilir.", Arayuz.Uyari);
        // değilse...
        else
            // ...yeşil başarı mesajı gösterilir.
            DurumYaz("✔ Kayıt hazır.", Arayuz.Basari);
    }

    // SeviyeDegistiginde: mikrofondan seviye bilgisi gelince çağrılır (arka plan iş parçacığında).
    private void SeviyeDegistiginde(object? sender, float seviye)
    {
        // Pencere henüz oluşmadıysa ya da kapandıysa işlem yapma.
        if (!IsHandleCreated || IsDisposed) return;
        // try: pencere tam kapanırken BeginInvoke hata verebilir.
        try
        {
            // Arayüz güncellemesi ana iş parçacığına gönderilir.
            BeginInvoke(new Action(() => SeviyeAyarla(seviye)));
        }
        // InvalidOperationException: pencere kapanırken oluşan beklenen hata.
        catch (InvalidOperationException)
        {
            // Form kapanırken oluşabilir; yok sayılır.
        }
    }

    // SeviyeAyarla: seviye çubuğunun dolu kısmını ayarlar.
    private void SeviyeAyarla(float seviye)
    {
        // Math.Clamp: değeri 0-1'e sıkıştırır. Math.Sqrt: karekök alır, böylece sessiz sesler de çubukta görünür. Sonuç çubuk genişliğiyle çarpılıp tam sayıya (int) çevrilir.
        pnlSeviyeDolgu.Width = (int)(Math.Sqrt(Math.Clamp(seviye, 0f, 1f)) * pnlSeviyeCubugu.Width);
    }

    // SayacTikladiginda: zamanlayıcı her tıkladığında çalışır.
    private void SayacTikladiginda()
    {
        // Kayıt yoksa bir şey yapma.
        if (!kayitSuruyor) return;
        // Geçen süre okunur.
        TimeSpan t = kronometre.Elapsed;
        // Sayaç yazısı güncellenir.
        lblSayac.Text = SureBicimle(t);
        // Bilgi kartındaki süre de güncellenir.
        lblDegerler[1].Text = lblSayac.Text;
        // Maksimum kayıt süresine ulaşıldıysa...
        if (t.TotalSeconds >= ayarlar.MaksKayitSuresi)
            // ...kayıt otomatik durdurulur.
            KaydiDurdur();
    }

    // ---------- Analiz ----------

    // AnalizEt: seçili dosya veya kaydı analiz eder, sonucu gösterir; üyeyse geçmişe ekler, misafirse test hakkını düşer.
    private void AnalizEt()
    {
        // Mod dosya ise seçilen dosya, değilse kayıt yolu alınır.
        string? hedef = mod == Mod.Dosya ? dosyaYolu : kayitYolu;
        // Seçili bir şey yoksa çık.
        if (hedef == null) return;

        // Misafirin hakkı bitmişse test yapılamaz; giriş/kayıt ekranına yönlendirilir.
        if (oturum.MisafirMi && merkez.MisafirKotasi.Doldu)
        {
            YonlendirmeIstendi?.Invoke(this, GirisHedefi.Kayit);
            return;
        }

        // Motor dosyayı okuyup oran üretir; okuma hatası olabileceği için try içinde çağrılır.
        AnalizSonucu sonuc;
        try
        {
            sonuc = motor.Analiz(hedef, ayarlar.Hassasiyet);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Hata("Dosya analiz için okunamadı: " + ex.Message);
            return;
        }

        // Geçmişte görünecek ad ve tür.
        string kaynakAdi = mod == Mod.Dosya
            ? Path.GetFileName(hedef)
            : "Mikrofon kaydı " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        string kaynakTuru = mod == Mod.Dosya ? "Dosya" : "Kayıt";

        // Sonuç penceresinde gösterilecek not ve "misafirin son testi mi?" bilgisi.
        string bilgiNotu;
        bool misafirSon = false;

        if (oturum.MisafirMi)
        {
            // Misafir: sayaç bir artar ve diske yazılır; geçmiş kaydedilmez.
            merkez.MisafirKotasi.TestYapildi();
            misafirSon = merkez.MisafirKotasi.Doldu;
            bilgiNotu = misafirSon
                ? $"Misafir test hakkınızın {MisafirKotasi.Limit}/{MisafirKotasi.Limit} tamamını kullandınız. Devam etmek için kayıt olun veya giriş yapın."
                : $"Kalan misafir test hakkı: {merkez.MisafirKotasi.Kalan}/{MisafirKotasi.Limit}. Misafirler geçmişi göremez.";
        }
        else if (ayarlar.GecmisiSakla)
        {
            // Üye ve geçmiş açık: ses kopyası ve sonuç JSON kayıt merkezine eklenir.
            try
            {
                merkez.GecmiseEkle(oturum.Kullanici!.Id, hedef, kaynakAdi, kaynakTuru, sonuc);
                bilgiNotu = "✔ Sonuç ve ses kaydı geçmişe eklendi (Geçmiş sekmesinden dinleyebilirsiniz).";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                bilgiNotu = "⚠ Geçmişe kaydedilemedi: " + ex.Message;
            }
        }
        else
        {
            bilgiNotu = "Geçmiş saklama kapalı; bu sonuç kaydedilmedi. Ayarlar'dan açabilirsiniz.";
        }

        // Üstteki kalan hak yazısı güncellensin.
        TestYapildi?.Invoke(this, EventArgs.Empty);

        // Sonuç penceresi; using ile iş bitince serbest bırakılır. ShowDialog: pencere kapanana kadar bekler.
        using var sonucFormu = new SonucFormu(sonuc, ayarlar.Hassasiyet, bilgiNotu, motor.GercekModelMi, misafirSon);
        sonucFormu.ShowDialog(FindForm());

        // Misafirin 5. testinden sonra nasıl kapatırsa kapatsın (düğme, X, Alt+F4) giriş/kayıt ekranına gidilir.
        if (misafirSon)
            YonlendirmeIstendi?.Invoke(this, sonucFormu.Hedef == GirisHedefi.Yok ? GirisHedefi.Kayit : sonucFormu.Hedef);
    }

    // ---------- Temizlik ----------

    /// <summary>Uygulama kapanırken çağrılır: kaydı durdurur, geçici dosyaları siler.</summary>
    // Kapat: uygulama kapanırken çağrılır; kaydı durdurur ve geçici dosyaları siler.
    public void Kapat()
    {
        // Zamanlayıcı durdurulur.
        tmrSayac.Stop();
        // Yarım kalan kaydın yolu saklanır.
        string? kismi = kaydedici?.CikisYolu;
        // Kaydedici serbest bırakılır.
        kaydedici?.Dispose();
        // null yapılır.
        kaydedici = null;
        // Kayıt sürerken kapatıldıysa...
        if (kayitSuruyor)
        {
            // ...bayrak sıfırlanır...
            kayitSuruyor = false;
            // ...yarım dosya silinir.
            SilmeyiDene(kismi);
        }
        // Tamamlanmış kayıt dosyası varsa (ayara göre) silinir.
        KayitDosyasiniSil();
    }

    // KayitDosyasiniSil: tamamlanmış kayıt dosyasını siler.
    private void KayitDosyasiniSil()
    {
        // Yol varsa ve ayar "analizden sonra sil" açıksa dosya silinir.
        if (kayitYolu != null && ayarlar.KaydiAnalizdenSonraSil)
            // SilmeyiDene: silmeyi dener, hata olursa yok sayar.
            SilmeyiDene(kayitYolu);
        // Yol bilgisi sıfırlanır.
        kayitYolu = null;
    }

    // SilmeyiDene: dosyayı güvenli biçimde siler. static: nesne durumuna ihtiyaç duymaz.
    private static void SilmeyiDene(string? yol)
    {
        // Yol boşsa yapılacak bir şey yok.
        if (yol == null) return;
        // File.Delete: dosyayı siler.
        try { File.Delete(yol); }
        // Dosya başka program kullanıyorsa/izin yoksa hata yakalanır ve yok sayılır (program çökmez).
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }

    // SureBicimle: süreyi "dd:ss" biçiminde metne çevirir. "=>": tek satırlık metot. ":00" iki haneli yazar (5 -> 05).
    private static string SureBicimle(TimeSpan t) => $"{(int)t.TotalMinutes:00}:{t.Seconds:00}";

    // BoyutBicimle: bayt cinsinden boyutu okunabilir metne çevirir.
    private static string BoyutBicimle(long bayt)
    {
        // 1024'ten küçükse bayt (B) olarak yazar.
        if (bayt < 1024) return $"{bayt} B";
        // 1 MB'tan küçükse KB; ":F1" ondalık 1 basamak gösterir.
        if (bayt < 1024 * 1024) return $"{bayt / 1024.0:F1} KB";
        // Aksi halde MB; ":F2" iki basamak gösterir.
        return $"{bayt / (1024.0 * 1024.0):F2} MB";
    }
}
