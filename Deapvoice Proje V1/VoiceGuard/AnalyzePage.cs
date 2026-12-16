using System.Diagnostics;
using VoiceGuard.Services;

namespace VoiceGuard;

/// <summary>Analiz sekmesi: dosya yükleme veya mikrofonla ses kaydı.</summary>
public sealed class AnalyzePage : UserControl
{
    private enum Mode { File, Record }

    private readonly AppSettings settings;
    private readonly Panel segPanel = new();
    private readonly Button segFile = new();
    private readonly Button segRecord = new();
    private readonly Panel dropPanel = new();
    private readonly Panel recPanel = new();
    private readonly Panel levelTrack = new();
    private readonly Panel levelFill = new();
    private readonly Label recStatus = new();
    private readonly Label recTimer = new();
    private readonly Label infoTitle = new();
    private readonly Label[] captions = { new(), new(), new() };
    private readonly Label[] values = { new(), new(), new() };
    private readonly Label lblStatus = new();
    private readonly Button btnMain = new();
    private readonly Button btnClear = new();
    private readonly Button btnAnalyze = new();
    private readonly System.Windows.Forms.Timer clock = new() { Interval = 200 };
    private readonly Stopwatch watch = new();

    private Mode mode = Mode.File;
    private AudioRecorder? recorder;
    private bool isRecording;
    private string? filePath;
    private string? recordingPath;

    public AnalyzePage(AppSettings settings)
    {
        this.settings = settings;
        Dock = DockStyle.Fill;
        BackColor = Ui.Background;

        BuildSegment();
        BuildDropPanel();
        BuildRecordPanel();
        BuildInfoCard();
        BuildFooter();

        clock.Tick += (_, _) => OnClockTick();
        SetMode(Mode.File);
    }

    // ---------- Arayüz ----------

    private void BuildSegment()
    {
        segPanel.SetBounds(20, 20, 520, 36);
        segPanel.BackColor = Color.FromArgb(228, 232, 240);
        segFile.SetBounds(3, 3, 255, 30);
        segRecord.SetBounds(262, 3, 255, 30);
        segFile.Text = "Dosya Yükle";
        segRecord.Text = "Ses Kaydet";
        segFile.Click += (_, _) => SetMode(Mode.File);
        segRecord.Click += (_, _) => SetMode(Mode.Record);
        segPanel.Controls.Add(segFile);
        segPanel.Controls.Add(segRecord);
        Controls.Add(segPanel);
    }

    private void BuildDropPanel()
    {
        dropPanel.SetBounds(20, 68, 520, 140);
        dropPanel.BackColor = Color.White;
        dropPanel.BorderStyle = BorderStyle.FixedSingle;
        dropPanel.AllowDrop = true;

        var dropLabel = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Ui.Muted,
            Cursor = Cursors.Hand,
            AllowDrop = true,
            Font = new Font("Segoe UI", 10f),
            Text = "Ses dosyasını buraya sürükleyin\r\nveya tıklayarak seçin\r\n\r\nWAV · MP3 · FLAC · OGG · M4A"
        };

        foreach (Control c in new Control[] { dropPanel, dropLabel })
        {
            c.DragEnter += HandleDragEnter;
            c.DragDrop += HandleDragDrop;
        }
        dropLabel.Click += (_, _) => SelectFile();

        dropPanel.Controls.Add(dropLabel);
        Controls.Add(dropPanel);
    }

    private void BuildRecordPanel()
    {
        recPanel.SetBounds(20, 68, 520, 140);
        recPanel.BackColor = Color.White;
        recPanel.BorderStyle = BorderStyle.FixedSingle;
        recPanel.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var fill = new SolidBrush(isRecording ? Ui.Danger : Ui.Navy);
            using var white = new SolidBrush(Color.White);
            e.Graphics.FillEllipse(fill, 24, 38, 64, 64);
            if (isRecording)
                e.Graphics.FillRectangle(white, 44, 58, 24, 24);
            else
                e.Graphics.FillEllipse(white, 46, 60, 20, 20);
        };

        recStatus.SetBounds(108, 22, 380, 22);
        recStatus.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        recStatus.Text = "Hazır";
        recStatus.ForeColor = Ui.Muted;

        recTimer.SetBounds(108, 46, 380, 46);
        recTimer.Font = new Font("Segoe UI", 26f, FontStyle.Bold);
        recTimer.ForeColor = Ui.Navy;
        recTimer.Text = "00:00";

        levelTrack.SetBounds(108, 104, 380, 10);
        levelTrack.BackColor = Color.FromArgb(228, 232, 240);
        levelFill.Dock = DockStyle.Left;
        levelFill.Width = 0;
        levelFill.BackColor = Ui.Accent;
        levelTrack.Controls.Add(levelFill);

        recPanel.Controls.Add(recStatus);
        recPanel.Controls.Add(recTimer);
        recPanel.Controls.Add(levelTrack);
        Controls.Add(recPanel);
    }

    private void BuildInfoCard()
    {
        var card = new Panel
        {
            Location = new Point(20, 222),
            Size = new Size(520, 116),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        infoTitle.SetBounds(16, 10, 480, 20);
        infoTitle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        infoTitle.ForeColor = Ui.Muted;
        card.Controls.Add(infoTitle);

        for (int i = 0; i < 3; i++)
        {
            captions[i].SetBounds(16, 36 + i * 24, 80, 22);
            captions[i].ForeColor = Ui.Muted;
            captions[i].Font = new Font("Segoe UI", 9.5f);
            values[i].SetBounds(100, 36 + i * 24, 400, 22);
            values[i].ForeColor = Ui.Navy;
            values[i].Font = new Font("Segoe UI", 9.5f);
            values[i].AutoEllipsis = true;
            card.Controls.Add(captions[i]);
            card.Controls.Add(values[i]);
        }
        Controls.Add(card);
    }

    private void BuildFooter()
    {
        lblStatus.SetBounds(20, 350, 520, 22);
        lblStatus.AutoEllipsis = true;
        lblStatus.Font = new Font("Segoe UI", 9.5f);

        btnMain.SetBounds(20, 384, 150, 42);
        btnClear.SetBounds(180, 384, 110, 42);
        btnAnalyze.SetBounds(390, 384, 150, 42);
        btnClear.Text = "Temizle";
        btnAnalyze.Text = "Analiz Et";
        Ui.StyleButton(btnMain, ButtonKind.Secondary);
        Ui.StyleButton(btnClear, ButtonKind.Secondary);
        Ui.StyleButton(btnAnalyze, ButtonKind.Primary);

        btnMain.Click += (_, _) =>
        {
            if (mode == Mode.File) SelectFile();
            else ToggleRecording();
        };
        btnClear.Click += (_, _) => ClearSelection();
        btnAnalyze.Click += (_, _) => OnAnalyze();

        var disclaimer = Ui.MakeLabel("Not: Sonuçlar kesin doğrulama veya kanıt niteliği taşımaz.",
            20, 436, 520, 20, Ui.Muted, 8.5f);

        Controls.Add(lblStatus);
        Controls.Add(btnMain);
        Controls.Add(btnClear);
        Controls.Add(btnAnalyze);
        Controls.Add(disclaimer);
    }

    // ---------- Mod ve durum ----------

    private void SetMode(Mode m)
    {
        if (isRecording) return;

        mode = m;
        dropPanel.Visible = m == Mode.File;
        recPanel.Visible = m == Mode.Record;
        Ui.StyleSegment(segFile, m == Mode.File);
        Ui.StyleSegment(segRecord, m == Mode.Record);

        infoTitle.Text = m == Mode.File ? "Dosya bilgileri" : "Kayıt bilgileri";
        captions[0].Text = m == Mode.File ? "Ad" : "Mikrofon";
        captions[1].Text = m == Mode.File ? "Tür" : "Süre";
        captions[2].Text = m == Mode.File ? "Boyut" : "Biçim";
        btnMain.Text = m == Mode.File ? "Dosya Seç" : "Kaydı Başlat";
        ClearSelection();
    }

    private void ClearSelection()
    {
        filePath = null;
        DeleteRecordingFile();
        foreach (var v in values) v.Text = "—";
        recTimer.Text = "00:00";
        SetLevel(0);
        btnAnalyze.Enabled = false;
        SetStatus(mode == Mode.File ? "Henüz dosya seçilmedi." : "Henüz kayıt yapılmadı.", Ui.Muted);
    }

    private void SetStatus(string text, Color color)
    {
        lblStatus.ForeColor = color;
        lblStatus.Text = text;
    }

    private void Fail(string message)
    {
        ClearSelection();
        SetStatus("✖ " + message, Ui.Danger);
    }

    // ---------- Dosya yükleme ----------

    private void SelectFile()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Ses dosyası seçin",
            Filter = "Ses dosyaları|*.wav;*.mp3;*.flac;*.ogg;*.m4a|Tüm dosyalar|*.*"
        };
        if (dialog.ShowDialog() == DialogResult.OK)
            LoadFile(dialog.FileName);
    }

    private void HandleDragEnter(object? sender, DragEventArgs e)
    {
        e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true
            ? DragDropEffects.Copy
            : DragDropEffects.None;
    }

    private void HandleDragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
        {
            LoadFile(files[0]);
            if (files.Length > 1 && filePath != null)
                lblStatus.Text += " Yalnızca ilk dosya alındı.";
        }
    }

    private void LoadFile(string path)
    {
        string? error = AudioFileValidator.Validate(path);
        if (error != null)
        {
            Fail(error);
            return;
        }

        var info = new FileInfo(path);
        filePath = info.FullName;
        values[0].Text = info.Name;
        values[1].Text = info.Extension.TrimStart('.').ToUpperInvariant();
        values[2].Text = FormatSize(info.Length);
        btnAnalyze.Enabled = true;
        SetStatus("✔ Dosya hazır.", Ui.Success);
    }

    // ---------- Ses kaydı ----------

    private void ToggleRecording()
    {
        if (isRecording) StopRecording();
        else StartRecording();
    }

    private void StartRecording()
    {
        List<string> devices = AudioRecorder.GetDevices();
        if (devices.Count == 0)
        {
            Fail("Mikrofon bulunamadı. Bir mikrofon bağlayıp tekrar deneyin.");
            return;
        }

        int device = settings.MicrophoneName == null ? 0 : Math.Max(0, devices.IndexOf(settings.MicrophoneName));
        ClearSelection();

        var rec = new AudioRecorder();
        rec.LevelChanged += OnLevelChanged;
        rec.Stopped += OnRecorderStopped;
        try
        {
            rec.Start(device, settings.SampleRate, settings.Channels);
        }
        catch (Exception ex)
        {
            rec.Dispose();
            Fail($"Kayıt başlatılamadı: {ex.Message}");
            return;
        }

        recorder = rec;
        isRecording = true;
        watch.Restart();
        clock.Start();

        values[0].Text = devices[device];
        values[1].Text = "00:00";
        values[2].Text = settings.SampleRate == 44100 ? "WAV · 44,1 kHz · stereo" : "WAV · 16 kHz · mono";
        recStatus.Text = "● Kaydediliyor";
        recStatus.ForeColor = Ui.Danger;
        btnMain.Text = "Kaydı Durdur";
        Ui.SetKind(btnMain, ButtonKind.Danger);
        segFile.Enabled = false;
        segRecord.Enabled = false;
        btnClear.Enabled = false;
        SetStatus("Kayıt sürüyor. Bitirmek için “Kaydı Durdur”a basın.", Ui.Danger);
        recPanel.Invalidate();
    }

    private void StopRecording()
    {
        if (!isRecording || !btnMain.Enabled) return;
        btnMain.Enabled = false;
        recorder?.Stop();
    }

    private void OnRecorderStopped(object? sender, Exception? error)
    {
        if (InvokeRequired)
        {
            BeginInvoke(new Action(() => OnRecorderStopped(sender, error)));
            return;
        }

        clock.Stop();
        watch.Stop();
        TimeSpan length = watch.Elapsed;
        string? path = recorder?.OutputPath;
        recorder?.Dispose();
        recorder = null;
        isRecording = false;

        recStatus.Text = "Hazır";
        recStatus.ForeColor = Ui.Muted;
        btnMain.Text = "Kaydı Başlat";
        Ui.SetKind(btnMain, ButtonKind.Secondary);
        btnMain.Enabled = true;
        segFile.Enabled = true;
        segRecord.Enabled = true;
        btnClear.Enabled = true;
        recPanel.Invalidate();

        if (error != null)
        {
            TryDelete(path);
            Fail($"Kayıt sırasında hata oluştu: {error.Message}");
            return;
        }
        if (path == null || !File.Exists(path) || new FileInfo(path).Length <= 44)
        {
            TryDelete(path);
            Fail("Kayıt boş. Mikrofon ayarlarınızı kontrol edin.");
            return;
        }

        recordingPath = path;
        values[1].Text = FormatDuration(length);
        btnAnalyze.Enabled = true;
        if (settings.WarnShortAudio && length.TotalSeconds < 3)
            SetStatus("⚠ Kayıt 3 saniyeden kısa; sonuç güvenilir olmayabilir.", Ui.Warning);
        else
            SetStatus("✔ Kayıt hazır.", Ui.Success);
    }

    private void OnLevelChanged(object? sender, float level)
    {
        if (!IsHandleCreated || IsDisposed) return;
        try
        {
            BeginInvoke(new Action(() => SetLevel(level)));
        }
        catch (InvalidOperationException)
        {
            // Form kapanırken oluşabilir; yok sayılır.
        }
    }

    private void SetLevel(float level)
    {
        levelFill.Width = (int)(Math.Sqrt(Math.Clamp(level, 0f, 1f)) * levelTrack.Width);
    }

    private void OnClockTick()
    {
        if (!isRecording) return;
        TimeSpan t = watch.Elapsed;
        recTimer.Text = FormatDuration(t);
        values[1].Text = recTimer.Text;
        if (t.TotalSeconds >= settings.MaxRecordSeconds)
            StopRecording();
    }

    // ---------- Analiz ----------

    private void OnAnalyze()
    {
        string? target = mode == Mode.File ? filePath : recordingPath;
        if (target == null) return;

        string kind = mode == Mode.File ? "dosya" : "kayıt";
        MessageBox.Show(
            $"Seçilen {kind}: {Path.GetFileName(target)}\r\n\r\n" +
            $"Analiz modeli henüz bağlanmadı. Hassasiyet eşiği: %{settings.Sensitivity}.",
            "VoiceGuard", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // ---------- Temizlik ----------

    /// <summary>Uygulama kapanırken çağrılır: kaydı durdurur, geçici dosyaları siler.</summary>
    public void Shutdown()
    {
        clock.Stop();
        string? partial = recorder?.OutputPath;
        recorder?.Dispose();
        recorder = null;
        if (isRecording)
        {
            isRecording = false;
            TryDelete(partial);
        }
        DeleteRecordingFile();
    }

    private void DeleteRecordingFile()
    {
        if (recordingPath != null && settings.DeleteRecordingAfterAnalysis)
            TryDelete(recordingPath);
        recordingPath = null;
    }

    private static void TryDelete(string? path)
    {
        if (path == null) return;
        try { File.Delete(path); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }

    private static string FormatDuration(TimeSpan t) => $"{(int)t.TotalMinutes:00}:{t.Seconds:00}";

    private static string FormatSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
        return $"{bytes / (1024.0 * 1024.0):F2} MB";
    }
}
