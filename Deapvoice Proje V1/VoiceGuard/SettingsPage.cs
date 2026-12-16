using VoiceGuard.Services;

namespace VoiceGuard;

/// <summary>Ayarlar sekmesi: mikrofon, kayıt, hassasiyet ve gizlilik seçenekleri.</summary>
public sealed class SettingsPage : UserControl
{
    private static readonly string[] QualityItems = { "16 kHz mono (önerilen)", "44,1 kHz stereo" };
    private static readonly string[] DurationItems = { "30 saniye", "1 dakika", "2 dakika" };
    private static readonly int[] DurationValues = { 30, 60, 120 };
    private static readonly string[] MethodItems = { "Yerel model (çevrim dışı)", "Bulut API (internet gerekir)" };
    private static readonly string[] LanguageItems = { "Türkçe", "English" };
    private static readonly string[] ThemeItems = { "Açık", "Koyu", "Sistem" };

    private readonly AppSettings settings;
    private readonly ComboBox cmbMic = NewCombo(Array.Empty<string>());
    private readonly ComboBox cmbQuality = NewCombo(QualityItems);
    private readonly ComboBox cmbDuration = NewCombo(DurationItems);
    private readonly ComboBox cmbMethod = NewCombo(MethodItems);
    private readonly ComboBox cmbLanguage = NewCombo(LanguageItems);
    private readonly ComboBox cmbTheme = NewCombo(ThemeItems);
    private readonly CheckBox chkNoise = new();
    private readonly CheckBox chkWarn = new();
    private readonly CheckBox chkDelete = new();
    private readonly CheckBox chkAsk = new();
    private readonly CheckBox chkHistory = new();
    private readonly TrackBar trackSens = new() { Minimum = 0, Maximum = 100, TickFrequency = 10, LargeChange = 10, SmallChange = 1 };
    private readonly Label lblSens = new();
    private readonly Label lblSaved = new();
    private readonly Panel meterTrack = new();
    private readonly Panel meterFill = new();
    private readonly Button btnTest = new();
    private readonly Button btnClearHistory = new();
    private readonly Button btnDefaults = new();
    private readonly Button btnSave = new();
    private readonly System.Windows.Forms.Timer testTimer = new() { Interval = 5000 };

    private List<string> devices = new();
    private AudioRecorder? testRecorder;

    public SettingsPage(AppSettings settings)
    {
        this.settings = settings;
        Dock = DockStyle.Fill;
        AutoScroll = true;
        AutoScrollMargin = new Size(20, 20);
        BackColor = Ui.Background;

        BuildMicCard();
        BuildAiCard();
        BuildAppearanceCard();
        BuildPrivacyCard();
        BuildFooter();

        trackSens.ValueChanged += (_, _) => lblSens.Text = $"%{trackSens.Value}";
        btnTest.Click += (_, _) => ToggleTest();
        testTimer.Tick += (_, _) => StopTest();
        btnDefaults.Click += (_, _) =>
        {
            settings.ResetToDefaults();
            LoadControls();
            lblSaved.ForeColor = Ui.Muted;
            lblSaved.Text = "Varsayılanlar yüklendi. Kaydet'e basın.";
        };
        btnSave.Click += (_, _) => Save();
        VisibleChanged += (_, _) =>
        {
            if (Visible) RefreshDevices();
        };

        LoadControls();
    }

    // ---------- Arayüz ----------

    private static ComboBox NewCombo(string[] items)
    {
        var c = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10f)
        };
        c.Items.AddRange(items);
        return c;
    }

    private Panel AddCard(int y, int height, string title)
    {
        var card = new Panel
        {
            Location = new Point(20, y),
            Size = new Size(520, height),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };
        card.Controls.Add(Ui.MakeLabel(title, 16, 12, 480, 22, Ui.Navy, 10.5f, FontStyle.Bold));
        Controls.Add(card);
        return card;
    }

    private static Label Caption(string text, int x, int y, int w = 240) =>
        Ui.MakeLabel(text, x, y, w, 18, Ui.Muted, 8.5f);

    private static void AddCheck(Panel card, CheckBox box, string text, string description, int y)
    {
        box.Text = text;
        box.AutoSize = false;
        box.SetBounds(16, y, 486, 24);
        box.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        box.ForeColor = Ui.Navy;
        card.Controls.Add(box);
        card.Controls.Add(Ui.MakeLabel(description, 36, y + 24, 466, 34, Ui.Muted, 8.5f));
    }

    private void BuildMicCard()
    {
        var c = AddCard(20, 272, "Mikrofon ve kayıt");

        c.Controls.Add(Caption("Giriş cihazı", 16, 40));
        cmbMic.SetBounds(16, 60, 486, 28);
        c.Controls.Add(cmbMic);

        c.Controls.Add(Ui.MakeLabel("Giriş seviyesi", 16, 104, 92, 20, Ui.Muted, 9.5f));
        meterTrack.SetBounds(112, 109, 240, 10);
        meterTrack.BackColor = Color.FromArgb(228, 232, 240);
        meterFill.Dock = DockStyle.Left;
        meterFill.Width = 0;
        meterFill.BackColor = Ui.Accent;
        meterTrack.Controls.Add(meterFill);
        c.Controls.Add(meterTrack);

        btnTest.SetBounds(366, 98, 136, 30);
        btnTest.Text = "Mikrofonu Test Et";
        Ui.StyleButton(btnTest, ButtonKind.Secondary);
        btnTest.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        c.Controls.Add(btnTest);

        c.Controls.Add(Caption("Kayıt kalitesi", 16, 140));
        cmbQuality.SetBounds(16, 160, 236, 28);
        c.Controls.Add(cmbQuality);
        c.Controls.Add(Caption("Maksimum kayıt süresi", 268, 140));
        cmbDuration.SetBounds(268, 160, 234, 28);
        c.Controls.Add(cmbDuration);

        AddCheck(c, chkNoise, "Gürültü azaltma (yakında)",
            "Kapalı önerilir: gürültü temizleme sahte ses izlerini silebilir.", 204);
        chkNoise.Enabled = false;
    }

    private void BuildAiCard()
    {
        var c = AddCard(306, 328, "AI yakalama hassasiyeti");

        c.Controls.Add(Caption("Eşik değeri", 16, 42, 200));
        lblSens.SetBounds(388, 36, 114, 26);
        lblSens.TextAlign = ContentAlignment.MiddleRight;
        lblSens.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        lblSens.ForeColor = Ui.Navy;
        c.Controls.Add(lblSens);

        trackSens.SetBounds(12, 64, 494, 45);
        c.Controls.Add(trackSens);

        c.Controls.Add(Caption("Düşük hassasiyet", 16, 112, 200));
        var high = Caption("Yüksek hassasiyet", 286, 112, 216);
        high.TextAlign = ContentAlignment.TopRight;
        c.Controls.Add(high);

        c.Controls.Add(Ui.MakeLabel(
            "Yüksek hassasiyet daha fazla sesi yapay olarak işaretler; yanlış alarm artabilir. " +
            "Düşük hassasiyet yalnızca emin olunan durumları işaretler; bazı sahte sesler kaçabilir.",
            16, 136, 486, 56, Ui.Muted, 8.5f));

        c.Controls.Add(Caption("Analiz yöntemi (yakında)", 16, 200));
        cmbMethod.SetBounds(16, 220, 486, 28);
        cmbMethod.Enabled = false;
        c.Controls.Add(cmbMethod);

        AddCheck(c, chkWarn, "Kısa seslerde uyar",
            "3 saniyeden kısa kayıtlarda sonuç güvenilir olmayabilir.", 262);
    }

    private void BuildAppearanceCard()
    {
        var c = AddCard(648, 104, "Görünüm");
        c.Controls.Add(Caption("Dil (yakında)", 16, 40));
        cmbLanguage.SetBounds(16, 60, 236, 28);
        cmbLanguage.Enabled = false;
        c.Controls.Add(cmbLanguage);
        c.Controls.Add(Caption("Tema (yakında)", 268, 40));
        cmbTheme.SetBounds(268, 60, 234, 28);
        cmbTheme.Enabled = false;
        c.Controls.Add(cmbTheme);
    }

    private void BuildPrivacyCard()
    {
        var c = AddCard(766, 274, "Gizlilik ve veri");
        AddCheck(c, chkDelete, "Analizden sonra kaydı sil",
            "Mikrofon kayıtları temizlenince veya uygulama kapanınca cihazdan silinir.", 40);
        AddCheck(c, chkAsk, "Bulutta analizden önce onay iste (yakında)",
            "Ses sunucuya gönderilmeden önce sorulur.", 104);
        AddCheck(c, chkHistory, "Analiz geçmişini sakla (yakında)",
            "Sonuçlar yalnızca bu cihazda listelenir.", 168);
        chkAsk.Enabled = false;
        chkHistory.Enabled = false;

        btnClearHistory.SetBounds(16, 232, 150, 30);
        btnClearHistory.Text = "Geçmişi Temizle";
        Ui.StyleButton(btnClearHistory, ButtonKind.Secondary);
        btnClearHistory.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnClearHistory.Enabled = false;
        c.Controls.Add(btnClearHistory);
    }

    private void BuildFooter()
    {
        btnDefaults.SetBounds(20, 1054, 150, 42);
        btnDefaults.Text = "Varsayılana Dön";
        Ui.StyleButton(btnDefaults, ButtonKind.Secondary);

        btnSave.SetBounds(390, 1054, 150, 42);
        btnSave.Text = "Kaydet";
        Ui.StyleButton(btnSave, ButtonKind.Primary);

        lblSaved.SetBounds(176, 1054, 208, 42);
        lblSaved.TextAlign = ContentAlignment.MiddleCenter;
        lblSaved.Font = new Font("Segoe UI", 8.5f);

        Controls.Add(btnDefaults);
        Controls.Add(lblSaved);
        Controls.Add(btnSave);
    }

    // ---------- Ayarları yükle / kaydet ----------

    private void LoadControls()
    {
        cmbQuality.SelectedIndex = settings.SampleRate == 44100 ? 1 : 0;
        cmbDuration.SelectedIndex = Math.Max(0, Array.IndexOf(DurationValues, settings.MaxRecordSeconds));
        trackSens.Value = Math.Clamp(settings.Sensitivity, 0, 100);
        lblSens.Text = $"%{trackSens.Value}";
        cmbMethod.SelectedIndex = settings.AnalysisMethod == "Cloud" ? 1 : 0;
        cmbLanguage.SelectedIndex = settings.Language == "en" ? 1 : 0;
        cmbTheme.SelectedIndex = settings.Theme switch { "Light" => 0, "Dark" => 1, _ => 2 };
        chkNoise.Checked = settings.NoiseReduction;
        chkWarn.Checked = settings.WarnShortAudio;
        chkDelete.Checked = settings.DeleteRecordingAfterAnalysis;
        chkAsk.Checked = settings.AskBeforeCloudUpload;
        chkHistory.Checked = settings.KeepHistory;
        RefreshDevices();
    }

    private void RefreshDevices()
    {
        if (testRecorder != null) return; // test sürerken liste değişmesin

        string? current = cmbMic.SelectedItem as string ?? settings.MicrophoneName;
        devices = AudioRecorder.GetDevices();
        cmbMic.Items.Clear();

        if (devices.Count == 0)
        {
            cmbMic.Items.Add("Mikrofon bulunamadı");
            cmbMic.SelectedIndex = 0;
            cmbMic.Enabled = false;
            btnTest.Enabled = false;
            return;
        }

        cmbMic.Items.AddRange(devices.ToArray());
        cmbMic.Enabled = true;
        btnTest.Enabled = true;
        int idx = current == null ? -1 : devices.IndexOf(current);
        cmbMic.SelectedIndex = idx >= 0 ? idx : 0;
    }

    private void Save()
    {
        if (devices.Count > 0 && cmbMic.SelectedItem is string mic)
            settings.MicrophoneName = mic;

        bool hiQuality = cmbQuality.SelectedIndex == 1;
        settings.SampleRate = hiQuality ? 44100 : 16000;
        settings.Channels = hiQuality ? 2 : 1;
        settings.MaxRecordSeconds = DurationValues[Math.Max(0, cmbDuration.SelectedIndex)];
        settings.Sensitivity = trackSens.Value;
        settings.WarnShortAudio = chkWarn.Checked;
        settings.DeleteRecordingAfterAnalysis = chkDelete.Checked;
        settings.Normalize();

        bool ok = settings.Save();
        lblSaved.ForeColor = ok ? Ui.Success : Ui.Danger;
        lblSaved.Text = ok ? "✔ Ayarlar kaydedildi." : "✖ Ayarlar kaydedilemedi.";
    }

    // ---------- Mikrofon testi ----------

    private void ToggleTest()
    {
        if (testRecorder != null)
        {
            StopTest();
            return;
        }
        if (devices.Count == 0 || cmbMic.SelectedIndex < 0) return;

        var rec = new AudioRecorder();
        rec.LevelChanged += OnTestLevel;
        rec.Stopped += (_, _) => OnTestStopped();
        try
        {
            rec.Start(cmbMic.SelectedIndex, 16000, 1, saveToFile: false);
        }
        catch (Exception ex)
        {
            rec.Dispose();
            MessageBox.Show($"Mikrofon açılamadı: {ex.Message}", "VoiceGuard",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        testRecorder = rec;
        btnTest.Text = "Testi Durdur";
        testTimer.Start(); // 5 saniye sonra kendiliğinden durur
    }

    private void StopTest()
    {
        testTimer.Stop();
        testRecorder?.Stop();
    }

    private void OnTestStopped()
    {
        if (InvokeRequired)
        {
            BeginInvoke(new Action(OnTestStopped));
            return;
        }
        testTimer.Stop();
        testRecorder?.Dispose();
        testRecorder = null;
        btnTest.Text = "Mikrofonu Test Et";
        meterFill.Width = 0;
    }

    private void OnTestLevel(object? sender, float level)
    {
        if (!IsHandleCreated || IsDisposed) return;
        try
        {
            BeginInvoke(new Action(() =>
                meterFill.Width = (int)(Math.Sqrt(Math.Clamp(level, 0f, 1f)) * meterTrack.Width)));
        }
        catch (InvalidOperationException)
        {
            // Form kapanırken oluşabilir; yok sayılır.
        }
    }

    /// <summary>Uygulama kapanırken çağrılır.</summary>
    public void Shutdown()
    {
        testTimer.Stop();
        testRecorder?.Dispose();
        testRecorder = null;
    }
}
