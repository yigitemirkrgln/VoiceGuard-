using NAudio.Wave;

namespace VoiceGuard.Services;

/// <summary>NAudio ile mikrofondan WAV kaydı alır. UI iş parçacığında oluşturulmalıdır.</summary>
public sealed class AudioRecorder : IDisposable
{
    private WaveInEvent? waveIn;
    private WaveFileWriter? writer;
    private Exception? failure;

    public string? OutputPath { get; private set; }

    /// <summary>0..1 arası anlık ses seviyesi (arka plan iş parçacığından gelir).</summary>
    public event EventHandler<float>? LevelChanged;

    /// <summary>Kayıt bittiğinde tetiklenir; hata varsa Exception taşır.</summary>
    public event EventHandler<Exception?>? Stopped;

    public static List<string> GetDevices()
    {
        var list = new List<string>();
        for (int i = 0; i < WaveInEvent.DeviceCount; i++)
            list.Add(WaveInEvent.GetCapabilities(i).ProductName);
        return list;
    }

    public void Start(int deviceNumber, int sampleRate, int channels, bool saveToFile = true)
    {
        if (waveIn != null) throw new InvalidOperationException("Kayıt zaten sürüyor.");

        var format = new WaveFormat(sampleRate, 16, channels);
        try
        {
            if (saveToFile)
            {
                OutputPath = Path.Combine(Path.GetTempPath(), $"voiceguard_{DateTime.Now:yyyyMMdd_HHmmss}.wav");
                writer = new WaveFileWriter(OutputPath, format);
            }

            waveIn = new WaveInEvent
            {
                DeviceNumber = deviceNumber,
                WaveFormat = format,
                BufferMilliseconds = 50
            };
            waveIn.DataAvailable += OnData;
            waveIn.RecordingStopped += OnStopped;
            waveIn.StartRecording();
        }
        catch
        {
            Cleanup();
            if (OutputPath != null)
            {
                try { File.Delete(OutputPath); } catch (IOException) { }
                OutputPath = null;
            }
            throw;
        }
    }

    public void Stop() => waveIn?.StopRecording();

    public void Dispose() => Cleanup();

    private void OnData(object? sender, WaveInEventArgs e)
    {
        try
        {
            writer?.Write(e.Buffer, 0, e.BytesRecorded);
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException)
        {
            failure = ex;
            try { waveIn?.StopRecording(); } catch (Exception) { /* zaten durduruluyor */ }
            return;
        }

        int peak = 0;
        for (int i = 0; i + 1 < e.BytesRecorded; i += 2)
        {
            int s = Math.Abs((int)BitConverter.ToInt16(e.Buffer, i));
            if (s > peak) peak = s;
        }
        LevelChanged?.Invoke(this, peak / 32768f);
    }

    private void OnStopped(object? sender, StoppedEventArgs e)
    {
        Exception? error = e.Exception ?? failure;
        failure = null;
        Cleanup();
        Stopped?.Invoke(this, error);
    }

    private void Cleanup()
    {
        var w = waveIn;
        waveIn = null;
        if (w != null)
        {
            w.DataAvailable -= OnData;
            w.RecordingStopped -= OnStopped;
            w.Dispose();
        }
        writer?.Dispose();
        writer = null;
    }
}
