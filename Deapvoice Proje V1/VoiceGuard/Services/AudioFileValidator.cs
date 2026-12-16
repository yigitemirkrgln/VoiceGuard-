namespace VoiceGuard.Services;

public static class AudioFileValidator
{
    public static readonly string[] SupportedExtensions = { ".wav", ".mp3", ".flac", ".ogg", ".m4a" };
    public const long MaxFileBytes = 50L * 1024 * 1024;

    /// <summary>Dosya geçerliyse null, değilse kullanıcıya gösterilecek hata mesajını döndürür.</summary>
    public static string? Validate(string path)
    {
        try
        {
            var info = new FileInfo(path);
            string ext = info.Extension.ToLowerInvariant();

            if (!info.Exists) return "Dosya bulunamadı.";
            if (!SupportedExtensions.Contains(ext))
                return $"Desteklenmeyen dosya türü: {ext}. Desteklenenler: WAV, MP3, FLAC, OGG, M4A.";
            if (info.Length == 0) return "Dosya boş.";
            if (info.Length > MaxFileBytes) return "Dosya çok büyük (en fazla 50 MB).";
            if (!HasValidSignature(info.FullName, ext)) return "Dosya içeriği seçilen ses biçimiyle uyuşmuyor.";
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return "Dosya okunamadı. Başka bir program kullanıyor veya erişim izni yok.";
        }
        catch (Exception)
        {
            return "Dosya okunamadı.";
        }
    }

    // Uzantıya güvenmeden dosyanın ilk baytlarına bakar.
    private static bool HasValidSignature(string path, string ext)
    {
        Span<byte> h = stackalloc byte[12];
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        int n = fs.Read(h);
        if (n < 4) return false;

        return ext switch
        {
            ".wav" => n >= 12 && h[0] == 'R' && h[1] == 'I' && h[2] == 'F' && h[3] == 'F'
                      && h[8] == 'W' && h[9] == 'A' && h[10] == 'V' && h[11] == 'E',
            ".mp3" => (h[0] == 'I' && h[1] == 'D' && h[2] == '3')
                      || (h[0] == 0xFF && (h[1] & 0xE0) == 0xE0),
            ".flac" => h[0] == 'f' && h[1] == 'L' && h[2] == 'a' && h[3] == 'C',
            ".ogg" => h[0] == 'O' && h[1] == 'g' && h[2] == 'g' && h[3] == 'S',
            ".m4a" => n >= 8 && h[4] == 'f' && h[5] == 't' && h[6] == 'y' && h[7] == 'p',
            _ => false
        };
    }
}
