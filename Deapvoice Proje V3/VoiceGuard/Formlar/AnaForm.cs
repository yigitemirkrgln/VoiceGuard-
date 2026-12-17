using VoiceGuard.Sınıflar;

namespace VoiceGuard.Formlar;

/// <summary>Ana pencere: üstte logo ve kullanıcı bilgisi, altında Analiz / Geçmiş / Ayarlar sekmeleri.</summary>
public sealed class AnaForm : Form
{
    // Sayfa seçenekleri.
    private enum Sayfa { Analiz, Gecmis, Ayarlar }

    // İlk alan olarak çalışır: kontroller oluşmadan önce kayıtlı tema seçilir.
    private readonly UygulamaAyarlari ayarlar = AyarlariYukle();
    private readonly Oturum oturum;
    private readonly KayitMerkezi merkez;
    private readonly AnalizSayfasi analizSayfasi;
    private readonly GecmisSayfasi gecmisSayfasi;
    private readonly AyarlarSayfasi ayarlarSayfasi;
    private readonly SekmeDugmesi btnSekmeAnaliz = new() { Text = "Analiz" };
    private readonly SekmeDugmesi btnSekmeGecmis = new() { Text = "Geçmiş" };
    private readonly SekmeDugmesi btnSekmeAyarlar = new() { Text = "Ayarlar" };
    // Üstte sağda görünen kullanıcı yazısı ve oturum düğmesi.
    private readonly Label lblKullanici;
    private readonly Button btnOturum = new();

    /// <summary>Pencere kapandıktan sonra giriş ekranına dönülecek mi? Yok ise uygulama kapanır.</summary>
    public GirisHedefi YenidenGirisHedefi { get; private set; } = GirisHedefi.Yok;

    private static UygulamaAyarlari AyarlariYukle()
    {
        var a = UygulamaAyarlari.Yukle();
        Arayuz.Palet = TemaPaleti.Bul(a.Tema);
        return a;
    }

    public AnaForm(Oturum oturum, KayitMerkezi merkez)
    {
        this.oturum = oturum;
        this.merkez = merkez;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Name = "AnaForm";
        Text = "VoiceGuard";
        ClientSize = new Size(560, 620);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Arayuz.Zemin;
        Font = new Font("Segoe UI", 10f);
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? Icon; }
        catch (Exception) { /* simge okunamazsa varsayılan simge kalır */ }

        // Sayfalar: üçü de aynı panelde üst üste durur, biri görünür.
        analizSayfasi = new AnalizSayfasi(ayarlar, oturum, merkez, new SimulasyonMotoru());
        gecmisSayfasi = new GecmisSayfasi(ayarlar, oturum, merkez) { Visible = false };
        ayarlarSayfasi = new AyarlarSayfasi(ayarlar, oturum, merkez) { Visible = false };

        var pnlIcerik = new Panel { Name = "pnlIcerik", Dock = DockStyle.Fill };
        pnlIcerik.Controls.Add(analizSayfasi);
        pnlIcerik.Controls.Add(gecmisSayfasi);
        pnlIcerik.Controls.Add(ayarlarSayfasi);

        var pnlSekmeCubugu = new Panel { Name = "pnlSekmeCubugu", Dock = DockStyle.Top, Height = 40, BackColor = Arayuz.Kart };
        btnSekmeAnaliz.SetBounds(20, 0, 90, 40);
        btnSekmeGecmis.SetBounds(114, 0, 90, 40);
        btnSekmeAyarlar.SetBounds(208, 0, 100, 40);
        pnlSekmeCubugu.Controls.Add(btnSekmeAnaliz);
        pnlSekmeCubugu.Controls.Add(btnSekmeGecmis);
        pnlSekmeCubugu.Controls.Add(btnSekmeAyarlar);
        pnlSekmeCubugu.Paint += (_, e) =>
        {
            using var kalem = new Pen(Arayuz.Kenarlik);
            e.Graphics.DrawLine(kalem, 0, pnlSekmeCubugu.Height - 1, pnlSekmeCubugu.Width, pnlSekmeCubugu.Height - 1);
        };

        var pnlBaslik = new Panel { Name = "pnlBaslik", Dock = DockStyle.Top, Height = 80, BackColor = Arayuz.Birincil };
        pnlBaslik.Controls.Add(new KalkanLogo { Name = "kalkanLogo", Location = new Point(20, 14), Size = new Size(46, 52) });
        pnlBaslik.Controls.Add(Arayuz.EtiketOlustur("VoiceGuard", 76, 10, 230, 34, Arayuz.OnRenk, 18f, FontStyle.Bold));
        pnlBaslik.Controls.Add(Arayuz.EtiketOlustur("Sentetik ve klonlanmış ses analiz aracı", 78, 48, 250, 22, Arayuz.BaslikAlt, 9.5f));

        // Sağ üst köşe: kimin kullandığı ve oturum düğmesi.
        lblKullanici = Arayuz.EtiketOlustur("", 330, 14, 210, 22, Arayuz.OnRenk, 9.5f, FontStyle.Bold);
        lblKullanici.TextAlign = ContentAlignment.MiddleRight;
        pnlBaslik.Controls.Add(lblKullanici);
        btnOturum.SetBounds(420, 42, 120, 28);
        btnOturum.Text = oturum.MisafirMi ? "Giriş / Kayıt" : "Çıkış Yap";
        Arayuz.DugmeBicimle(btnOturum, DugmeTuru.Ikincil);
        btnOturum.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        pnlBaslik.Controls.Add(btnOturum);

        // Dock sıralaması: önce Fill, sonra Top denetimleri eklenmelidir.
        Controls.Add(pnlIcerik);
        Controls.Add(pnlSekmeCubugu);
        Controls.Add(pnlBaslik);

        btnSekmeAnaliz.Click += (_, _) => SayfaGoster(Sayfa.Analiz);
        btnSekmeGecmis.Click += (_, _) => SayfaGoster(Sayfa.Gecmis);
        btnSekmeAyarlar.Click += (_, _) => SayfaGoster(Sayfa.Ayarlar);
        // Oturum düğmesi: giriş ekranına döner.
        btnOturum.Click += (_, _) => Yonlendir(GirisHedefi.Giris);
        // Sayfalardan gelen yönlendirme istekleri (misafir hakkı bitti, kilitli geçmiş düğmesi).
        analizSayfasi.YonlendirmeIstendi += (_, hedef) => Yonlendir(hedef);
        gecmisSayfasi.YonlendirmeIstendi += (_, hedef) => Yonlendir(hedef);
        // Her test sonrası kalan hak yazısı güncellenir.
        analizSayfasi.TestYapildi += (_, _) => KullaniciYazisiniGuncelle();
        FormClosing += (_, _) =>
        {
            analizSayfasi.Kapat();
            gecmisSayfasi.Kapat();
            ayarlarSayfasi.Kapat();
        };

        KullaniciYazisiniGuncelle();
        SayfaGoster(Sayfa.Analiz);
        Arayuz.AlanAdlariniAta(this);
    }

    // Giriş ekranına dönmek üzere pencereyi kapatır.
    private void Yonlendir(GirisHedefi hedef)
    {
        YenidenGirisHedefi = hedef;
        Close();
    }

    // Üyeyse adını, misafirse kalan test hakkını gösterir.
    private void KullaniciYazisiniGuncelle()
    {
        lblKullanici.Text = oturum.MisafirMi
            ? $"Misafir · kalan test: {merkez.MisafirKotasi.Kalan}/{MisafirKotasi.Limit}"
            : $"Hoş geldin, {oturum.GorunenAd}";
    }

    private void SayfaGoster(Sayfa sayfa)
    {
        analizSayfasi.Visible = sayfa == Sayfa.Analiz;
        gecmisSayfasi.Visible = sayfa == Sayfa.Gecmis;
        ayarlarSayfasi.Visible = sayfa == Sayfa.Ayarlar;
        btnSekmeAnaliz.Aktif = sayfa == Sayfa.Analiz;
        btnSekmeGecmis.Aktif = sayfa == Sayfa.Gecmis;
        btnSekmeAyarlar.Aktif = sayfa == Sayfa.Ayarlar;
        // Geçmiş sekmesi her açıldığında liste yenilenir (yeni analizler görünsün).
        if (sayfa == Sayfa.Gecmis) gecmisSayfasi.Yenile();
    }
}
