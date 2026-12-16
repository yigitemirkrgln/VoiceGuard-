// using System.Drawing.Drawing2D: degrade fırçası, çizgi uçları gibi gelişmiş çizim sınıflarını getirir.
using System.Drawing.Drawing2D;

// namespace: bu sınıf "Sınıflar" kutusunda yer alır.
namespace VoiceGuard.Sınıflar;

/// <summary>Mavi kalkan ve ses dalgası çubuklarından oluşan VoiceGuard logosunu çizen denetim.</summary>
// Control: boş bir çizim yüzeyidir; miras alarak kendi çizdiğimiz özel bir denetim yapıyoruz.
internal sealed class KalkanLogo : Control
{
    // Yapıcı metot: logo oluşturulurken bir kez çalışır.
    public KalkanLogo()
    {
        // Arka planı şeffaf yap ve titremeyi önlemek için çift tamponlu çizim kullan.
        // SetStyle: denetimin çizim davranışını ayarlar; "|" işareti birden çok seçeneği birleştirir, sondaki true hepsini açar.
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
        // Color.Transparent: arka plan şeffaf olur, logo başlık bandının rengi üzerinde görünür.
        BackColor = Color.Transparent;
    }

    // OnPaint: Windows "çizim zamanı geldi" dediğinde çağrılır; PaintEventArgs çizim araçlarını (Graphics) taşır.
    protected override void OnPaint(PaintEventArgs e)
    {
        // Ciz metodunu denetimin tüm alanı için çağırır; ClientRectangle denetimin iç alanıdır.
        Ciz(e.Graphics, ClientRectangle);
    }

    /// <summary>Verilen dikdörtgenin içine logoyu çizer.</summary>
    // static: nesne gerektirmez, ikon gibi başka yerlerde de aynı çizim kullanılabilir. Graphics: çizim yapılan yüzey.
    public static void Ciz(Graphics g, Rectangle alan)
    {
        // if ... return: alan çok küçükse (4 pikselden az) çizmeden çıkar; degrade fırçası boş alanda hata verdiği için önlem.
        if (alan.Width < 4 || alan.Height < 4) return; // çok küçük alanda degrade fırçası hata verir

        // AntiAlias: kenarları yumuşatır, çapraz ve eğri çizgiler tırtıklı görünmez.
        g.SmoothingMode = SmoothingMode.AntiAlias;
        // float w: genişliği ondalıklı sayıya çevirir; oranlarla (0.05 gibi) çarpmak için gerekir.
        float w = alan.Width;
        // float h: yükseklik, aynı nedenle ondalıklı.
        float h = alan.Height;

        // Dış çerçeve: açık renkli, tam boyutlu kalkan.
        // using (...): fırça işi bitince otomatik silinir. SolidBrush: tek renkli fırça. Color.FromArgb(kırmızı, yeşil, mavi): renk üretir.
        using (var cerceve = new SolidBrush(Color.FromArgb(235, 245, 255)))
            // FillPolygon: köşe noktaları verilen şekli boyar; KalkanNoktalari kalkanın dış hattını döndürür.
            g.FillPolygon(cerceve, KalkanNoktalari(alan.X, alan.Y, w, h));

        // İç dolgu: %5 içeriden başlayan, yukarıdan aşağı koyulaşan mavi kalkan.
        // LinearGradientBrush: iki renk arasında yumuşak geçiş yapan fırça; Vertical yukarıdan aşağıya demektir.
        using (var mavi = new LinearGradientBrush(alan, Color.FromArgb(74, 144, 255), Color.FromArgb(30, 82, 196), LinearGradientMode.Vertical))
            // Aynı kalkanı %90 boyutunda ve %5 içeriden çizer; böylece dışta açık renkli ince bir çerçeve kalır.
            g.FillPolygon(mavi, KalkanNoktalari(alan.X + w * 0.05f, alan.Y + h * 0.05f, w * 0.90f, h * 0.90f));

        // Ses dalgasını temsil eden 5 yuvarlak uçlu beyaz çubuk.
        // float[]: ondalıklı sayı dizisi; her sayı bir çubuğun yüksekliğinin oranıdır.
        float[] yukseklikler = { 0.14f, 0.26f, 0.38f, 0.26f, 0.14f };
        // Pen: çizgi kalemi. Kalınlığı genişliğin %7'si, en az 1 piksel (Math.Max). Round uçlar çubukları yuvarlak yapar.
        using var kalem = new Pen(Color.White, Math.Max(1f, w * 0.07f)) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        // for döngüsü: 5 çubuğun her biri için aynı işlemi tekrarlar.
        for (int i = 0; i < yukseklikler.Length; i++)
        {
            // x: çubuğun yatay konumu; i arttıkça sağa kayar.
            float x = alan.X + w * (0.30f + 0.10f * i);
            // merkezY: çubukların ortak orta çizgisi (yüksekliğin %47'si).
            float merkezY = alan.Y + h * 0.47f;
            // yarim: çubuğun yarı boyu; merkezin hem üstüne hem altına uzatılır.
            float yarim = h * yukseklikler[i] / 2f;
            // DrawLine: iki nokta arasına çizgi çizer; dikey çubuğu oluşturur.
            g.DrawLine(kalem, x, merkezY - yarim, x, merkezY + yarim);
        }
    }

    // Kalkanın dış hattını (düz çizgiler + iki eğri) noktalara çevirir; koordinatlar 0-1 arasındadır.
    // private static: sadece bu sınıf içinde kullanılır. PointF[]: ondalıklı koordinatlı noktalar dizisi döner.
    private static PointF[] KalkanNoktalari(float x, float y, float w, float h)
    {
        // List<PointF>: büyüyebilen nokta listesi. new(x, y): kalkanın üst ve sağ kenar noktalarıyla başlar (0-1 arası oransal).
        var noktalar = new List<PointF> { new(0.5f, 0.03f), new(0.88f, 0.17f), new(0.88f, 0.52f) };
        // Sağ alt eğriyi ekler: başlangıç, kontrol (eğriyi büküyor) ve bitiş noktası verilir.
        EgriEkle(noktalar, new PointF(0.88f, 0.52f), new PointF(0.88f, 0.82f), new PointF(0.5f, 0.97f));
        // Sol alt eğriyi ekler.
        EgriEkle(noktalar, new PointF(0.5f, 0.97f), new PointF(0.12f, 0.82f), new PointF(0.12f, 0.52f));
        // Add: sol üst köşe noktasını listeye ekler, şekil kapanır.
        noktalar.Add(new PointF(0.12f, 0.17f));
        // Select (LINQ): her oransal noktayı gerçek piksel konumuna çevirir; ToArray listeyi diziye dönüştürür.
        return noktalar.Select(p => new PointF(x + p.X * w, y + p.Y * h)).ToArray();
    }

    // İkinci dereceden Bezier eğrisini 24 küçük doğru parçasına bölerek listeye ekler.
    // Bezier eğrisi: üç nokta (başlangıç, kontrol, bitiş) ile düzgün bir kavis tanımlar.
    private static void EgriEkle(List<PointF> liste, PointF baslangic, PointF kontrol, PointF bitis)
    {
        // 24 adımda eğriyi küçük doğru parçalarına böler; ne kadar çok adım, o kadar yumuşak görünür.
        for (int i = 1; i <= 24; i++)
        {
            // t: eğri üzerindeki ilerleme oranı (0 ile 1 arası).
            float t = i / 24f;
            // k: (1 - t); Bezier formülünde kullanılan yardımcı değer.
            float k = 1 - t;
            // Bezier formülüyle hesaplanan noktayı listeye ekler (x ve y ayrı ayrı hesaplanır).
            liste.Add(new PointF(
                k * k * baslangic.X + 2 * k * t * kontrol.X + t * t * bitis.X,
                k * k * baslangic.Y + 2 * k * t * kontrol.Y + t * t * bitis.Y));
        }
    }
}
