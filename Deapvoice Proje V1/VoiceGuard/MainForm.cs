namespace VoiceGuard;

public sealed class MainForm : Form
{
    private readonly AppSettings settings = AppSettings.Load();
    private readonly AnalyzePage analyzePage;
    private readonly SettingsPage settingsPage;
    private readonly TabButton tabAnalyze = new() { Text = "Analiz" };
    private readonly TabButton tabSettings = new() { Text = "Ayarlar" };

    public MainForm()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "VoiceGuard";
        ClientSize = new Size(560, 620);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Ui.Background;
        Font = new Font("Segoe UI", 10f);

        analyzePage = new AnalyzePage(settings);
        settingsPage = new SettingsPage(settings) { Visible = false };

        var content = new Panel { Dock = DockStyle.Fill };
        content.Controls.Add(analyzePage);
        content.Controls.Add(settingsPage);

        var tabBar = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = Color.White };
        tabAnalyze.SetBounds(20, 0, 90, 40);
        tabSettings.SetBounds(114, 0, 100, 40);
        tabBar.Controls.Add(tabAnalyze);
        tabBar.Controls.Add(tabSettings);
        tabBar.Paint += (_, e) =>
        {
            using var pen = new Pen(Ui.Border);
            e.Graphics.DrawLine(pen, 0, tabBar.Height - 1, tabBar.Width, tabBar.Height - 1);
        };

        var header = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Ui.Navy };
        header.Controls.Add(Ui.MakeLabel("VoiceGuard", 20, 10, 400, 34, Color.White, 18f, FontStyle.Bold));
        header.Controls.Add(Ui.MakeLabel("Yapay zekâ ile üretilmiş ses analiz aracı", 22, 48, 480, 22,
            Color.FromArgb(195, 204, 224), 9.5f));

        // Sıra önemli: önce Fill, sonra Top denetimleri eklenir.
        Controls.Add(content);
        Controls.Add(tabBar);
        Controls.Add(header);

        tabAnalyze.Click += (_, _) => ShowPage(false);
        tabSettings.Click += (_, _) => ShowPage(true);
        FormClosing += (_, _) =>
        {
            analyzePage.Shutdown();
            settingsPage.Shutdown();
        };

        ShowPage(false);
    }

    private void ShowPage(bool showSettings)
    {
        analyzePage.Visible = !showSettings;
        settingsPage.Visible = showSettings;
        tabAnalyze.Active = !showSettings;
        tabSettings.Active = showSettings;
    }
}
