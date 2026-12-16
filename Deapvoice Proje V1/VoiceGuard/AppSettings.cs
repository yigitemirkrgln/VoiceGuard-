using System.Text.Json;

namespace VoiceGuard;

/// <summary>Kullanıcı ayarları. %AppData%\VoiceGuard\settings.json dosyasında saklanır.</summary>
public class AppSettings
{
    public string? MicrophoneName { get; set; }
    public int SampleRate { get; set; } = 16000;
    public int Channels { get; set; } = 1;
    public int MaxRecordSeconds { get; set; } = 60;
    public int Sensitivity { get; set; } = 70;
    public bool WarnShortAudio { get; set; } = true;
    public bool DeleteRecordingAfterAnalysis { get; set; } = true;

    // Henüz uygulanmayan ayarlar (arayüzde "yakında" olarak işaretli).
    public bool NoiseReduction { get; set; }
    public string AnalysisMethod { get; set; } = "Local";
    public string Language { get; set; } = "tr";
    public string Theme { get; set; } = "System";
    public bool AskBeforeCloudUpload { get; set; } = true;
    public bool KeepHistory { get; set; }

    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "VoiceGuard", "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var loaded = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath));
                if (loaded != null)
                {
                    loaded.Normalize();
                    return loaded;
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            // Bozuk veya okunamayan dosya: varsayılanlarla devam edilir.
        }
        return new AppSettings();
    }

    public bool Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    public void ResetToDefaults()
    {
        var defaults = new AppSettings();
        foreach (var p in typeof(AppSettings).GetProperties())
            if (p.CanWrite)
                p.SetValue(this, p.GetValue(defaults));
    }

    public void Normalize()
    {
        Sensitivity = Math.Clamp(Sensitivity, 0, 100);
        if (SampleRate != 16000 && SampleRate != 44100) SampleRate = 16000;
        Channels = SampleRate == 44100 ? 2 : 1;
        if (MaxRecordSeconds is not (30 or 60 or 120)) MaxRecordSeconds = 60;
    }
}
