using VoiceGuard.Sınıflar;

namespace VoiceGuard.Formlar;

/// <summary>Geçmiş sekmesi: eski analizleri listeler, ses kayıtlarını dinletir ve oranı gösterir. Yalnızca üyeler içindir.</summary>
public sealed class GecmisSayfasi : UserControl
{
    // Liste sütun genişlikleri: Tarih, Kaynak, Oran, Karar.
    private static readonly int[] SutunGenislikleri = { 130, 190, 80, 116 };
    private static readonly string[] SutunAdlari = { "Tarih", "Kaynak", "Oran", "Karar" };

    private readonly UygulamaAyarlari ayarlar;
    private readonly Oturum oturum;
    private readonly KayitMerkezi merkez;
    private readonly SesCalar calar = new();
    private readonly Label lblBaslik = new();
    private readonly Label[] lblSutunlar = { new(), new(), new(), new() };
    private readonly ListView lvwGecmis = new();
    private readonly Label lblDetay = new();
    private readonly Label lblDurum = new();
    private readonly Button btnDinle = new();
    private readonly Button btnSil = new();
    // Kilit paneli: misafir ya da geçmiş kapalıyken liste yerine gösterilir.
    private readonly Panel pnlKilit = new();
    private readonly Label lblKilit = new();
    private readonly Button btnKilitGiris = new();

    /// <summary>Kullanıcı giriş / kayıt ekranına gitmek isterse tetiklenir (misafir kilidindeki düğme).</summary>
    public event EventHandler<GirisHedefi>? YonlendirmeIstendi;

    public GecmisSayfasi(UygulamaAyarlari ayarlar, Oturum oturum, KayitMerkezi merkez)
    {
        this.ayarlar = ayarlar;
        this.oturum = oturum;
        this.merkez = merkez;
        Dock = DockStyle.Fill;
        BackColor = Arayuz.Zemin;

        ListeAlaniOlustur();
        KilitAlaniOlustur();

        // Ses kendiliğinden bitince düğme yazısı eski haline döner.
        calar.Bitti += (_, _) =>
        {
            if (InvokeRequired) BeginInvoke(new Action(DinlemeyiBitir));
            else DinlemeyiBitir();
        };
        // Sayfa gizlenince çalan ses durdurulur.
        VisibleChanged += (_, _) =>
        {
            if (!Visible) DinlemeyiBitir();
        };

        Arayuz.AlanAdlariniAta(this);
    }

    // ---------- Arayüz ----------

    private void ListeAlaniOlustur()
    {
        lblBaslik.SetBounds(20, 16, 520, 26);
        lblBaslik.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
        lblBaslik.ForeColor = Arayuz.Yazi;
        lblBaslik.Text = "Analiz geçmişi";
        Controls.Add(lblBaslik);

        // Sütun başlıkları: ListView'ın kendi başlığı sistem renginde olduğu için temayla uyumlu etiketler kullanılır.
        int x = 24;
        for (int i = 0; i < lblSutunlar.Length; i++)
        {
            lblSutunlar[i].SetBounds(x, 50, SutunGenislikleri[i], 18);
            lblSutunlar[i].Text = SutunAdlari[i];
            lblSutunlar[i].Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lblSutunlar[i].ForeColor = Arayuz.Soluk;
            Controls.Add(lblSutunlar[i]);
            x += SutunGenislikleri[i];
        }

        lvwGecmis.SetBounds(20, 72, 520, 262);
        // Details: tablo görünümü. FullRowSelect: satırın her yerine tıklayınca seçilir.
        lvwGecmis.View = View.Details;
        lvwGecmis.FullRowSelect = true;
        lvwGecmis.HideSelection = false;
        lvwGecmis.MultiSelect = false;
        // Başlığı gizliyoruz (yukarıdaki etiketler başlık görevi görüyor).
        lvwGecmis.HeaderStyle = ColumnHeaderStyle.None;
        lvwGecmis.BorderStyle = BorderStyle.FixedSingle;
        lvwGecmis.Font = new Font("Segoe UI", 9.5f);
        lvwGecmis.BackColor = Arayuz.Kart;
        lvwGecmis.ForeColor = Arayuz.Yazi;
        for (int i = 0; i < SutunAdlari.Length; i++)
            lvwGecmis.Columns.Add(SutunAdlari[i], SutunGenislikleri[i]);
        lvwGecmis.SelectedIndexChanged += (_, _) =>
        {
            // Seçim değişince çalan ses durur ve ayrıntı güncellenir.
            DinlemeyiBitir();
            DetayiGuncelle();
        };
        Controls.Add(lvwGecmis);

        btnDinle.SetBounds(20, 346, 150, 42);
        btnDinle.Text = "Dinle";
        btnSil.SetBounds(180, 346, 110, 42);
        btnSil.Text = "Sil";
        Arayuz.DugmeBicimle(btnDinle, DugmeTuru.Birincil);
        Arayuz.DugmeBicimle(btnSil, DugmeTuru.Ikincil);
        btnDinle.Click += (_, _) => DinleDegistir();
        btnSil.Click += (_, _) => KaydiSil();
        Controls.Add(btnDinle);
        Controls.Add(btnSil);

        lblDetay.SetBounds(20, 398, 520, 20);
        lblDetay.Font = new Font("Segoe UI", 9.5f);
        lblDetay.ForeColor = Arayuz.Yazi;
        lblDetay.AutoEllipsis = true;
        Controls.Add(lblDetay);

        lblDurum.SetBounds(20, 422, 520, 20);
        lblDurum.Font = new Font("Segoe UI", 9f);
        lblDurum.ForeColor = Arayuz.Soluk;
        lblDurum.AutoEllipsis = true;
        Controls.Add(lblDurum);
    }

    private void KilitAlaniOlustur()
    {
        pnlKilit.SetBounds(20, 60, 520, 200);
        pnlKilit.BackColor = Arayuz.Kart;
        pnlKilit.BorderStyle = BorderStyle.FixedSingle;

        lblKilit.SetBounds(20, 24, 478, 84);
        lblKilit.Font = new Font("Segoe UI", 10.5f);
        lblKilit.ForeColor = Arayuz.Yazi;
        lblKilit.TextAlign = ContentAlignment.MiddleCenter;

        btnKilitGiris.SetBounds(140, 124, 240, 42);
        btnKilitGiris.Text = "Giriş Yap / Kayıt Ol";
        Arayuz.DugmeBicimle(btnKilitGiris, DugmeTuru.Birincil);
        btnKilitGiris.Click += (_, _) => YonlendirmeIstendi?.Invoke(this, GirisHedefi.Giris);

        pnlKilit.Controls.Add(lblKilit);
        pnlKilit.Controls.Add(btnKilitGiris);
        pnlKilit.Visible = false;
        Controls.Add(pnlKilit);
    }

    // ---------- Veri ----------

    /// <summary>Sekme her açıldığında çağrılır: duruma göre kilit ya da güncel liste gösterilir.</summary>
    public void Yenile()
    {
        DinlemeyiBitir();

        // 1) Misafir: geçmişi göremez.
        // 2) Üye ama geçmiş saklama kapalı: liste gösterilmez.
        bool kilitli = oturum.MisafirMi || !ayarlar.GecmisiSakla;
        pnlKilit.Visible = kilitli;
        lvwGecmis.Visible = !kilitli;
        btnDinle.Visible = !kilitli;
        btnSil.Visible = !kilitli;
        lblDetay.Visible = !kilitli;
        foreach (var etiket in lblSutunlar) etiket.Visible = !kilitli;

        if (oturum.MisafirMi)
        {
            lblKilit.Text = "Geçmiş yalnızca üyeler içindir.\r\nMisafirler eski kayıtları göremez ve dinleyemez.";
            btnKilitGiris.Visible = true;
            lblDurum.Text = "";
            return;
        }
        if (!ayarlar.GecmisiSakla)
        {
            lblKilit.Text = "Geçmiş kaydı kapalı.\r\nAyarlar > Gizlilik ve veri bölümünden \"Analiz geçmişini sakla\" seçeneğini açın.";
            btnKilitGiris.Visible = false;
            lblDurum.Text = "";
            return;
        }

        ListeyiDoldur();
    }

    private void ListeyiDoldur()
    {
        lvwGecmis.Items.Clear();
        var kayitlar = merkez.GecmisiOku(oturum.Kullanici!.Id);
        foreach (var kayit in kayitlar)
        {
            var oge = new ListViewItem(kayit.Tarih.ToString("dd.MM.yyyy HH:mm"));
            oge.SubItems.Add(kayit.KaynakAdi);
            oge.SubItems.Add($"%{kayit.YapayOran * 100:F1}");
            oge.SubItems.Add(kayit.Karar);
            // Yapay olabilir kararları kırmızı yazılır; hangi kayda ait olduğu Tag içinde saklanır.
            oge.ForeColor = kayit.YapayOran >= kayit.Esik ? Arayuz.Tehlike : Arayuz.Yazi;
            oge.Tag = kayit;
            lvwGecmis.Items.Add(oge);
        }
        lblDurum.Text = kayitlar.Count == 0
            ? "Henüz kayıt yok. Analiz yaptıkça burada listelenir."
            : $"{kayitlar.Count} kayıt.";
        DetayiGuncelle();
    }

    // Seçili kaydın oranını ve eşiğini alt satırda gösterir.
    private void DetayiGuncelle()
    {
        if (SeciliKayit() is { } kayit)
            lblDetay.Text = $"Oran %{kayit.YapayOran * 100:F1} · Eşik %{kayit.Esik * 100:F0} · {kayit.Motor}";
        else
            lblDetay.Text = "";
    }

    private AnalizKaydi? SeciliKayit() =>
        lvwGecmis.SelectedItems.Count > 0 ? lvwGecmis.SelectedItems[0].Tag as AnalizKaydi : null;

    // ---------- Dinleme ve silme ----------

    private void DinleDegistir()
    {
        // Çalıyorsa durdur.
        if (calar.Caliyor)
        {
            DinlemeyiBitir();
            return;
        }
        var kayit = SeciliKayit();
        if (kayit == null)
        {
            lblDurum.Text = "Dinlemek için listeden bir kayıt seçin.";
            return;
        }
        string yol = merkez.SesYolu(oturum.Kullanici!.Id, kayit);
        if (!File.Exists(yol))
        {
            lblDurum.Text = "Ses dosyası bulunamadı (silinmiş olabilir).";
            return;
        }
        try
        {
            calar.Cal(yol);
            btnDinle.Text = "Durdur";
            lblDurum.Text = "▶ Çalıyor: " + kayit.KaynakAdi;
        }
        catch (Exception ex)
        {
            // Desteklenmeyen biçim (örn. OGG) ya da ses cihazı yok: COMException gibi çeşitli hatalar olabilir.
            lblDurum.Text = "Bu kayıt çalınamadı: " + ex.Message;
        }
    }

    private void DinlemeyiBitir()
    {
        calar.Durdur();
        btnDinle.Text = "Dinle";
        if (lblDurum.Text.StartsWith("▶")) lblDurum.Text = "";
    }

    private void KaydiSil()
    {
        var kayit = SeciliKayit();
        if (kayit == null)
        {
            lblDurum.Text = "Silmek için listeden bir kayıt seçin.";
            return;
        }
        var cevap = MessageBox.Show("Bu kayıt ve ses kopyası kalıcı olarak silinsin mi?", "VoiceGuard",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes) return;

        DinlemeyiBitir();
        try
        {
            merkez.KaydiSil(oturum.Kullanici!.Id, kayit.Id);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            lblDurum.Text = "Kayıt silinemedi: " + ex.Message;
            return;
        }
        ListeyiDoldur();
    }

    /// <summary>Uygulama kapanırken çağrılır.</summary>
    public void Kapat() => calar.Dispose();
}
