using VoiceGuard.Sınıflar;

namespace VoiceGuard.Formlar;

/// <summary>Uygulama açılışındaki ekran: Giriş Yap, Kayıt Ol ve Misafir olarak devam et.</summary>
public sealed class GirisFormu : Form
{
    private readonly KayitMerkezi merkez;
    private readonly Panel pnlSegment = new();
    private readonly Button btnSegGiris = new();
    private readonly Button btnSegKayit = new();
    private readonly Label lblBilgi;
    private readonly Label lblKullaniciAdi;
    private readonly Label lblParola;
    private readonly Label lblParolaTekrar;
    private readonly Label lblHata;
    private readonly TextBox txtKullaniciAdi = YeniMetinKutusu(false);
    private readonly TextBox txtParola = YeniMetinKutusu(true);
    private readonly TextBox txtParolaTekrar = YeniMetinKutusu(true);
    private readonly Button btnGonder = new();
    private readonly Button btnMisafir = new();
    // true: Kayıt Ol sekmesi açık; false: Giriş Yap.
    private bool kayitModu;

    /// <summary>Başarılı girişte oluşan oturum (üye ya da misafir).</summary>
    public Oturum? Oturum { get; private set; }

    public GirisFormu(KayitMerkezi merkez, GirisHedefi baslangic = GirisHedefi.Giris, string? bilgi = null)
    {
        this.merkez = merkez;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Name = "GirisFormu";
        Text = "VoiceGuard - Giriş";
        ClientSize = new Size(420, 590);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Arayuz.Zemin;
        Font = new Font("Segoe UI", 10f);
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? Icon; }
        catch (Exception) { /* simge okunamazsa varsayılan simge kalır */ }

        // Üst başlık bandı: logo, ad ve alt başlık.
        var pnlBaslik = new Panel { Name = "pnlBaslik", Dock = DockStyle.Top, Height = 80, BackColor = Arayuz.Birincil };
        pnlBaslik.Controls.Add(new KalkanLogo { Name = "kalkanLogo", Location = new Point(20, 14), Size = new Size(46, 52) });
        pnlBaslik.Controls.Add(Arayuz.EtiketOlustur("VoiceGuard", 76, 10, 300, 34, Arayuz.OnRenk, 18f, FontStyle.Bold));
        pnlBaslik.Controls.Add(Arayuz.EtiketOlustur("Sentetik ve klonlanmış ses analiz aracı", 78, 48, 320, 22, Arayuz.BaslikAlt, 9.5f));
        Controls.Add(pnlBaslik);

        // Bilgi mesajı (örn. misafir hakkı bitti); boşsa görünmez.
        lblBilgi = Arayuz.EtiketOlustur(bilgi ?? "", 30, 94, 360, 44, Arayuz.Uyari, 9.5f, FontStyle.Bold);
        Controls.Add(lblBilgi);

        // Giriş Yap / Kayıt Ol geçiş çubuğu.
        pnlSegment.SetBounds(30, 142, 360, 36);
        pnlSegment.BackColor = Arayuz.SegmentZemin;
        btnSegGiris.SetBounds(3, 3, 177, 30);
        btnSegKayit.SetBounds(180, 3, 177, 30);
        btnSegGiris.Text = "Giriş Yap";
        btnSegKayit.Text = "Kayıt Ol";
        btnSegGiris.Click += (_, _) => ModuAyarla(false);
        btnSegKayit.Click += (_, _) => ModuAyarla(true);
        pnlSegment.Controls.Add(btnSegGiris);
        pnlSegment.Controls.Add(btnSegKayit);
        Controls.Add(pnlSegment);

        // Alanlar: etiket ve kutu çiftleri.
        lblKullaniciAdi = Arayuz.EtiketOlustur("Kullanıcı adı", 30, 194, 360, 18, Arayuz.Soluk, 8.5f);
        txtKullaniciAdi.SetBounds(30, 214, 360, 28);
        lblParola = Arayuz.EtiketOlustur("Parola", 30, 252, 360, 18, Arayuz.Soluk, 8.5f);
        txtParola.SetBounds(30, 272, 360, 28);
        lblParolaTekrar = Arayuz.EtiketOlustur("Parola (tekrar)", 30, 310, 360, 18, Arayuz.Soluk, 8.5f);
        txtParolaTekrar.SetBounds(30, 330, 360, 28);
        Controls.Add(lblKullaniciAdi);
        Controls.Add(txtKullaniciAdi);
        Controls.Add(lblParola);
        Controls.Add(txtParola);
        Controls.Add(lblParolaTekrar);
        Controls.Add(txtParolaTekrar);

        // Hata mesajı alanı (kırmızı).
        lblHata = Arayuz.EtiketOlustur("", 30, 368, 360, 40, Arayuz.Tehlike, 9f);
        Controls.Add(lblHata);

        btnGonder.SetBounds(30, 414, 360, 42);
        Arayuz.DugmeBicimle(btnGonder, DugmeTuru.Birincil);
        btnGonder.Click += (_, _) => Gonder();
        Controls.Add(btnGonder);
        // Enter tuşu ana düğmeyi çalıştırır.
        AcceptButton = btnGonder;

        // "veya" ayırıcısı: iki seçenek arasında ortalanmış küçük yazı.
        var lblVeya = Arayuz.EtiketOlustur("veya", 30, 468, 360, 20, Arayuz.Soluk, 9f);
        lblVeya.TextAlign = ContentAlignment.MiddleCenter;
        Controls.Add(lblVeya);

        btnMisafir.SetBounds(30, 492, 360, 42);
        Arayuz.DugmeBicimle(btnMisafir, DugmeTuru.Ikincil);
        btnMisafir.Click += (_, _) => MisafirDevam();
        Controls.Add(btnMisafir);

        Controls.Add(Arayuz.EtiketOlustur(
            $"Misafirler en fazla {MisafirKotasi.Limit} test yapabilir ve geçmişi göremez.",
            30, 542, 360, 34, Arayuz.Soluk, 8.5f));

        MisafirDugmesiniGuncelle();
        ModuAyarla(baslangic == GirisHedefi.Kayit);
        Arayuz.AlanAdlariniAta(this);
    }

    // Kutuları aynı görünümle üretir.
    private static TextBox YeniMetinKutusu(bool parolaMi) => new()
    {
        BorderStyle = BorderStyle.FixedSingle,
        Font = new Font("Segoe UI", 10.5f),
        BackColor = Arayuz.Giris,
        ForeColor = Arayuz.Yazi,
        MaxLength = 64,
        // Parola kutusunda yazılanlar nokta olarak görünür.
        UseSystemPasswordChar = parolaMi
    };

    // Giriş Yap / Kayıt Ol sekmesini değiştirir.
    private void ModuAyarla(bool kayit)
    {
        kayitModu = kayit;
        Arayuz.SegmentBicimle(btnSegGiris, !kayit);
        Arayuz.SegmentBicimle(btnSegKayit, kayit);
        btnGonder.Text = kayit ? "Kayıt Ol" : "Giriş Yap";
        // Parola tekrarı yalnızca kayıtta gerekir.
        lblParolaTekrar.Visible = kayit;
        txtParolaTekrar.Visible = kayit;
        lblHata.Text = "";
        txtParola.Text = "";
        txtParolaTekrar.Text = "";
    }

    // Misafir düğmesinin yazısını ve durumunu kalan hakka göre ayarlar.
    private void MisafirDugmesiniGuncelle()
    {
        var kota = merkez.MisafirKotasi;
        btnMisafir.Enabled = !kota.Doldu;
        btnMisafir.Text = kota.Doldu
            ? "Misafir test hakkı doldu"
            : $"Misafir olarak devam et ({kota.Kalan}/{MisafirKotasi.Limit} test hakkı)";
    }

    private void HataGoster(string mesaj) => lblHata.Text = "✖ " + mesaj;

    // Ana düğme: moda göre giriş yapar ya da kayıt olur.
    private void Gonder()
    {
        (Kullanici? kullanici, string? hata) = kayitModu
            ? merkez.KayitOl(txtKullaniciAdi.Text, txtParola.Text, txtParolaTekrar.Text)
            : merkez.GirisYap(txtKullaniciAdi.Text, txtParola.Text);

        if (kullanici == null)
        {
            HataGoster(hata ?? "İşlem tamamlanamadı.");
            txtParola.Text = "";
            txtParolaTekrar.Text = "";
            return;
        }

        Oturum = Oturum.Uye(kullanici);
        // DialogResult.OK atanınca pencere kapanır ve çağıran kod başarılı sonucu görür.
        DialogResult = DialogResult.OK;
    }

    private void MisafirDevam()
    {
        if (merkez.MisafirKotasi.Doldu)
        {
            HataGoster("Misafir test hakkınız doldu. Lütfen kayıt olun veya giriş yapın.");
            return;
        }
        Oturum = Oturum.Misafir();
        DialogResult = DialogResult.OK;
    }
}
