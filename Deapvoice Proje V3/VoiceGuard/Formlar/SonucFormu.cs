using VoiceGuard.Sınıflar;

namespace VoiceGuard.Formlar;

/// <summary>Analiz sonucunu (oran, karar, eşik) gösteren pencere. Misafirin son testinde yalnızca Kayıt Ol / Giriş Yap seçenekleri sunar.</summary>
public sealed class SonucFormu : Form
{
    // Oranı yatay çubuk olarak çizen panel.
    private readonly Panel pnlOranCubugu = new();
    private readonly Button btnTamam = new();
    private readonly Button btnKayitOl = new();
    private readonly Button btnGirisYap = new();
    // Sonuç değerleri; çubuğun çiziminde kullanılır.
    private readonly double oran;
    private readonly double esik;
    private readonly bool yapayMi;
    private readonly bool misafirSon;

    /// <summary>Kullanıcının seçtiği yönlendirme (Yok: normal kapanış).</summary>
    public GirisHedefi Hedef { get; private set; } = GirisHedefi.Yok;

    public SonucFormu(AnalizSonucu sonuc, int hassasiyet, string bilgiNotu, bool gercekModelMi, bool misafirSon)
    {
        this.misafirSon = misafirSon;
        oran = sonuc.YapayOran;
        esik = sonuc.Esik;
        // Karar eşik ile belirlenir: oran eşiğe eşit ya da büyükse yapay olabilir.
        yapayMi = oran >= esik;

        // Ekran yoğunluğuna göre denetimleri orantılı büyüt.
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Name = "SonucFormu";
        Text = "Analiz sonucu";
        ClientSize = new Size(420, 392);
        StartPosition = FormStartPosition.CenterParent;
        // FixedDialog: boyutu değiştirilemeyen iletişim penceresi görünümü.
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = Arayuz.Zemin;
        Font = new Font("Segoe UI", 10f);

        Color kararRengi = yapayMi ? Arayuz.Tehlike : Arayuz.Basari;
        Controls.Add(Arayuz.EtiketOlustur("Analiz sonucu", 24, 18, 372, 26, Arayuz.Yazi, 13f, FontStyle.Bold));
        // Büyük yüzde yazısı: örn. "%72,4".
        Controls.Add(Arayuz.EtiketOlustur($"%{oran * 100:F1}", 24, 50, 372, 50, kararRengi, 30f, FontStyle.Bold));
        Controls.Add(Arayuz.EtiketOlustur(sonuc.Karar, 24, 102, 372, 24, kararRengi, 11f, FontStyle.Bold));

        // Çubuk: dolu kısım oranı, dikey çizgi eşiği gösterir.
        pnlOranCubugu.SetBounds(24, 136, 372, 22);
        pnlOranCubugu.Paint += (_, e) => CubuguCiz(e.Graphics);
        Controls.Add(pnlOranCubugu);

        Controls.Add(Arayuz.EtiketOlustur(
            $"Yapay olma oranı. Karar eşiği: %{esik * 100:F0} (hassasiyet %{hassasiyet}). Çizgi eşiği gösterir.",
            24, 164, 372, 36, Arayuz.Soluk, 9f));
        Controls.Add(Arayuz.EtiketOlustur($"Motor: {sonuc.Motor}", 24, 204, 372, 20, Arayuz.Soluk, 9f));

        // Gerçek model yoksa bunu açıkça belirt: sonuç kesin değildir.
        if (!gercekModelMi)
            Controls.Add(Arayuz.EtiketOlustur(
                "⚠ Bu sonuç demo simülasyonudur; gerçek yapay ses tespiti yapmaz. Model bağlandığında gerçek oran gösterilecektir.",
                24, 230, 372, 44, Arayuz.Uyari, 9f));

        Controls.Add(Arayuz.EtiketOlustur(bilgiNotu, 24, 282, 372, 40, Arayuz.Soluk, 9f));

        if (misafirSon)
        {
            // Misafir hakkı bitti: yalnızca iki seçenek vardır, ikisi de giriş ekranına götürür.
            btnKayitOl.SetBounds(24, 334, 180, 42);
            btnKayitOl.Text = "Kayıt Ol";
            btnGirisYap.SetBounds(216, 334, 180, 42);
            btnGirisYap.Text = "Giriş Yap";
            Arayuz.DugmeBicimle(btnKayitOl, DugmeTuru.Birincil);
            Arayuz.DugmeBicimle(btnGirisYap, DugmeTuru.Ikincil);
            btnKayitOl.Click += (_, _) => Yonlendir(GirisHedefi.Kayit);
            btnGirisYap.Click += (_, _) => Yonlendir(GirisHedefi.Giris);
            Controls.Add(btnKayitOl);
            Controls.Add(btnGirisYap);
        }
        else
        {
            btnTamam.SetBounds(246, 334, 150, 42);
            btnTamam.Text = "Tamam";
            Arayuz.DugmeBicimle(btnTamam, DugmeTuru.Birincil);
            btnTamam.Click += (_, _) => Close();
            Controls.Add(btnTamam);
            AcceptButton = btnTamam;
        }

        // Pencere X ile, Alt+F4 ile ya da başka yolla kapansa bile misafir giriş ekranına yönlendirilir.
        FormClosing += (_, _) =>
        {
            if (this.misafirSon && Hedef == GirisHedefi.Yok)
                Hedef = GirisHedefi.Kayit;
        };

        Arayuz.AlanAdlariniAta(this);
    }

    // Seçilen hedefi kaydedip pencereyi kapatır.
    private void Yonlendir(GirisHedefi hedef)
    {
        Hedef = hedef;
        Close();
    }

    // Oran çubuğunu çizer.
    private void CubuguCiz(Graphics g)
    {
        var alan = pnlOranCubugu.ClientRectangle;
        using var zemin = new SolidBrush(Arayuz.SegmentZemin);
        g.FillRectangle(zemin, alan);
        using var dolgu = new SolidBrush(yapayMi ? Arayuz.Tehlike : Arayuz.Basari);
        g.FillRectangle(dolgu, 0, 0, (int)(alan.Width * Math.Clamp(oran, 0, 1)), alan.Height);
        // Eşik çizgisi.
        using var kalem = new Pen(Arayuz.Yazi, 2f);
        int x = (int)(alan.Width * Math.Clamp(esik, 0, 1));
        g.DrawLine(kalem, x, 0, x, alan.Height);
    }
}
