// using NAudio.Wave: NAudio kütüphanesinin ses kaydı sınıflarını (WaveInEvent, WaveFileWriter...) getirir. NAudio, Windows ses işlemleri için kullandığımız NuGet paketidir.
using NAudio.Wave;

// namespace: bu sınıf "Sınıflar" kutusunda yer alır.
namespace VoiceGuard.Sınıflar;

/// <summary>NAudio ile mikrofondan WAV kaydı alır. UI iş parçacığında oluşturulmalıdır.</summary>
// IDisposable: sınıfın serbest bırakılması gereken kaynakları (mikrofon, dosya) olduğunu belirtir; Dispose() ile temizlenir. sealed: bu sınıftan türetilemez.
public sealed class SesKaydedici : IDisposable
{
    // WaveInEvent: mikrofondan gelen sesi parça parça (olay olarak) alan NAudio sınıfı. "?" boş olabilir demektir (kayıt yokken null).
    private WaveInEvent? dalgaGiris;
    // WaveFileWriter: gelen ses baytlarını .wav dosyasına yazar.
    private WaveFileWriter? yazici;
    // Exception?: kayıt sırasında oluşan hatayı saklamak için alan; kayıt bitince bildirmek için kullanılır.
    private Exception? sonHata;

    // CikisYolu: kaydın yazıldığı dosyanın yolu. "private set": dışarıdan okunur ama sadece bu sınıf değiştirebilir.
    public string? CikisYolu { get; private set; }

    /// <summary>0..1 arası anlık ses seviyesi (arka plan iş parçacığından gelir).</summary>
    // event: başkalarının "abone olup" haber alabileceği olay. EventHandler<float>: olay ses seviyesini (float, 0-1) taşır.
    public event EventHandler<float>? SeviyeDegisti;

    /// <summary>Kayıt bittiğinde tetiklenir; hata varsa Exception taşır.</summary>
    // Durdu olayı: kayıt bitince tetiklenir; varsa hatayı da taşır.
    public event EventHandler<Exception?>? Durdu;

    // static: nesne gerekmeden çağrılır (SesKaydedici.CihazlariGetir()). Bilgisayardaki mikrofon adlarının listesini döndürür.
    public static List<string> CihazlariGetir()
    {
        // List<string>: metinlerden oluşan, büyüyebilen liste.
        var liste = new List<string>();
        // for döngüsü: 0'dan mikrofon sayısına kadar her cihaz için tekrar eder. DeviceCount: bağlı kayıt cihazı sayısı.
        for (int i = 0; i < WaveInEvent.DeviceCount; i++)
            // GetCapabilities(i).ProductName: i. cihazın adını verir; Add ile listeye eklenir.
            liste.Add(WaveInEvent.GetCapabilities(i).ProductName);
        // return: oluşan listeyi çağırana verir.
        return liste;
    }

    // Baslat: kaydı başlatır. "bool dosyayaKaydet = true": isteğe bağlı parametre; false verilirse sadece seviye ölçülür, dosya yazılmaz (mikrofon testi için).
    public void Baslat(int cihazNo, int ornekHizi, int kanalSayisi, bool dosyayaKaydet = true)
    {
        // throw new InvalidOperationException: kayıt zaten sürüyorsa ikinci kez başlatmayı engellemek için bilinçli hata fırlatır.
        if (dalgaGiris != null) throw new InvalidOperationException("Kayıt zaten sürüyor.");

        // WaveFormat(hız, 16, kanal): ses biçimini tanımlar: örnekleme hızı, 16 bit çözünürlük, kanal sayısı.
        var bicim = new WaveFormat(ornekHizi, 16, kanalSayisi);
        // try: başlatma sırasında hata (mikrofon yok, dosya açılamadı) olabilir; aşağıdaki catch temizlik yapar.
        try
        {
            // Dosyaya kaydetmek isteniyorsa bu blok çalışır.
            if (dosyayaKaydet)
            {
                // Path.GetTempPath(): geçici dosyalar klasörü. DateTime.Now:yyyyMMdd_HHmmss: şu anki tarih-saat; her kaydın dosya adı benzersiz olur.
                CikisYolu = Path.Combine(Path.GetTempPath(), $"voiceguard_{DateTime.Now:yyyyMMdd_HHmmss}.wav");
                // new WaveFileWriter(yol, biçim): boş bir WAV dosyası açar, başlığını biçime göre yazar.
                yazici = new WaveFileWriter(CikisYolu, bicim);
            }

            // new WaveInEvent { ... }: nesne başlatıcı; özellikleri tek seferde atar.
            dalgaGiris = new WaveInEvent
            {
                // DeviceNumber: hangi mikrofonun kullanılacağı (listedeki sıra numarası).
                DeviceNumber = cihazNo,
                // WaveFormat: kayıt biçimi.
                WaveFormat = bicim,
                // BufferMilliseconds = 50: ses 50 milisaniyelik parçalar hâlinde gelir; seviye çubuğu akıcı güncellenir.
                BufferMilliseconds = 50
            };
            // += : olaya abone olur. Mikrofondan her ses parçası geldiğinde VeriGeldiginde metodu çalışır.
            dalgaGiris.DataAvailable += VeriGeldiginde;
            // Kayıt durduğunda KayitDurdugunda metodu çalışır.
            dalgaGiris.RecordingStopped += KayitDurdugunda;
            // StartRecording(): mikrofonu dinlemeye ve olayları üretmeye başlar.
            dalgaGiris.StartRecording();
        }
        // catch (parametresiz): her türlü hatayı yakalar.
        catch
        {
            // Temizle(): açılmış mikrofon ve dosya kaynaklarını serbest bırakır.
            Temizle();
            // Yarım kalmış dosya oluşturulmuşsa...
            if (CikisYolu != null)
            {
                // ...silinmeye çalışılır; silinemezse (IOException) yok sayılır.
                try { File.Delete(CikisYolu); } catch (IOException) { }
                // Yol bilgisi sıfırlanır.
                CikisYolu = null;
            }
            // throw;: yakalanan hatayı yeniden fırlatır; çağıran taraf (arayüz) kullanıcıya mesaj gösterebilsin.
            throw;
        }
    }

    // "=>" tek satırlık metot. "?." : dalgaGiris boş değilse StopRecording çağırır; kayıt yokken hata vermez.
    public void Durdur() => dalgaGiris?.StopRecording();

    // Dispose: using ile veya elle çağrıldığında kaynakları serbest bırakır.
    public void Dispose() => Temizle();

    // VeriGeldiginde: mikrofondan her ses parçası geldiğinde çalışır. e.Buffer ses baytlarını, e.BytesRecorded kaç bayt geldiğini taşır. Not: arka plan iş parçacığında çalışır.
    private void VeriGeldiginde(object? sender, WaveInEventArgs e)
    {
        // try: dosyaya yazarken disk dolu gibi hatalar olabilir.
        try
        {
            // yazici?.Write(...): yazıcı varsa gelen baytları dosyaya ekler.
            yazici?.Write(e.Buffer, 0, e.BytesRecorded);
        }
        // catch ... when: disk hatası (IOException) veya zaten kapatılmış yazıcı (ObjectDisposedException) için.
        catch (Exception ex) when (ex is IOException or ObjectDisposedException)
        {
            // Hatayı saklar; kayıt bitince arayüze bildirilecek.
            sonHata = ex;
            // Kaydı durdurmayı dener; zaten durduruluyorsa çıkan hata önemsizdir, bu yüzden yok sayılır.
            try { dalgaGiris?.StopRecording(); } catch (Exception) { /* zaten durduruluyor */ }
            // return: bu ses parçasının geri kalanını işlemeden çıkar.
            return;
        }

        // tepe: bu parçadaki en yüksek ses genliği (başlangıçta 0).
        int tepe = 0;
        // Her örnek 2 bayttır (16 bit), bu yüzden i 2'şer artar. "i + 1 < ..." son tek baytı okumamak içindir.
        for (int i = 0; i + 1 < e.BytesRecorded; i += 2)
        {
            // BitConverter.ToInt16: iki baytı tek bir işaretli sayıya çevirir (ses örneği). Math.Abs: negatif dalgayı pozitife çevirir (genlik).
            int s = Math.Abs((int)BitConverter.ToInt16(e.Buffer, i));
            // Şimdiye kadarki en büyükten büyükse tepe güncellenir.
            if (s > tepe) tepe = s;
        }
        // tepe / 32768f: 16 bitlik en büyük değer 32768 olduğundan sonuç 0-1 arasına oranlanır. "?.Invoke": abone varsa olayı tetikler.
        SeviyeDegisti?.Invoke(this, tepe / 32768f);
    }

    // KayitDurdugunda: kayıt bittiğinde (kullanıcı durdurdu ya da hata oldu) çalışır. StoppedEventArgs hata bilgisini taşır.
    private void KayitDurdugunda(object? sender, StoppedEventArgs e)
    {
        // "??": soldaki boşsa sağdakini kullanır; önce NAudio'nun hatası, yoksa bizim yazma hatamız.
        Exception? hataMesaji = e.Exception ?? sonHata;
        // Saklanan hata sıfırlanır (bir sonraki kayıt için temiz başlangıç).
        sonHata = null;
        // Dosya ve mikrofon kaynaklarını kapatır; dosyanın tam kaydedilmesi için gereklidir.
        Temizle();
        // Durdu olayını tetikler; arayüz buna abone olup sonucu gösterir.
        Durdu?.Invoke(this, hataMesaji);
    }

    // Temizle: kaynakları güvenli ve tekrar çağrılsa da zararsız biçimde serbest bırakır.
    private void Temizle()
    {
        // Alan yerel değişkene kopyalanır; böylece alan hemen null yapılıp başka bir iş parçacığı kullanmaya çalışmaz.
        var w = dalgaGiris;
        // Alan null yapılır: artık kayıt yok.
        dalgaGiris = null;
        // Mikrofon nesnesi varsa...
        if (w != null)
        {
            // -= : olay aboneliğini kaldırır; kapanırken geç gelen olaylar tetiklenmesin.
            w.DataAvailable -= VeriGeldiginde;
            // Aynı şekilde durma olayı aboneliği kaldırılır.
            w.RecordingStopped -= KayitDurdugunda;
            // Dispose: mikrofonu serbest bırakır.
            w.Dispose();
        }
        // Dosya yazıcısı kapatılır; WAV dosyasının başlığı da burada tamamlanır (kapatılmazsa dosya bozuk kalır).
        yazici?.Dispose();
        // Alan null yapılır.
        yazici = null;
    }
}
