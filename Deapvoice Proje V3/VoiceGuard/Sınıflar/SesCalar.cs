using NAudio.Wave;

namespace VoiceGuard.Sınıflar;

/// <summary>Kayıtlı bir ses dosyasını hoparlörden çalar (geçmişte "Dinle" için). UI iş parçacığında oluşturulmalıdır.</summary>
public sealed class SesCalar : IDisposable
{
    // Hoparlör çıkışı.
    private WaveOutEvent? cikis;
    // Dosyayı okuyup çalınabilir sese çeviren NAudio sınıfı (WAV, MP3 ve Media Foundation'ın desteklediği biçimler).
    private AudioFileReader? okuyucu;

    /// <summary>Ses kendiliğinden sonuna geldiğinde tetiklenir (kullanıcı durdurursa tetiklenmez).</summary>
    public event EventHandler? Bitti;

    public bool Caliyor => cikis != null;

    public void Cal(string yol)
    {
        // Çalan bir şey varsa önce kapat.
        Durdur();
        try
        {
            okuyucu = new AudioFileReader(yol);
            cikis = new WaveOutEvent();
            cikis.PlaybackStopped += CalmaDurdu;
            cikis.Init(okuyucu);
            cikis.Play();
        }
        catch
        {
            // Biçim desteklenmiyorsa ya da cihaz yoksa temizlik yapılıp hata çağırana iletilir.
            Temizle();
            throw;
        }
    }

    public void Durdur() => Temizle();

    public void Dispose() => Temizle();

    // Ses kendiliğinden bittiğinde (ya da hata olduğunda) çalışır.
    private void CalmaDurdu(object? sender, StoppedEventArgs e)
    {
        Temizle();
        Bitti?.Invoke(this, EventArgs.Empty);
    }

    private void Temizle()
    {
        // Alan hemen null yapılır; kapanırken gelen geç olaylar yeni çalmayı bozmasın.
        var c = cikis;
        cikis = null;
        if (c != null)
        {
            c.PlaybackStopped -= CalmaDurdu;
            c.Dispose();
        }
        okuyucu?.Dispose();
        okuyucu = null;
    }
}
