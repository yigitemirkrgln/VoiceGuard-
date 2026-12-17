// namespace: bu sınıfın "Sınıflar" kutusuna ait olduğunu söyler.
namespace VoiceGuard.Sınıflar;

/// <summary>Altı çizgili sekme düğmesi.</summary>
// class ... : Button: hazır Button sınıfından miras alır (özelliklerini devralır). sealed: başka sınıf bundan türetilemez.
internal sealed class SekmeDugmesi : Button
{
    // aktif: sekmenin seçili olup olmadığını tutan özel (private) alan; dışarıdan Aktif özelliğiyle okunur/yazılır.
    private bool aktif;

    // Aktif: alanı dışarıya güvenle açan özellik (property).
    public bool Aktif
    {
        // get => aktif: değer okunurken alanın değerini döndürür.
        get => aktif;
        // set: değer atanırken çalışır.
        set
        {
            // value: atanan yeni değerdir; alana kaydedilir.
            aktif = value;
            // Invalidate(): "bu denetimi yeniden çiz" der; böylece alt çizgi anında görünür/kaybolur.
            Invalidate();
        }
    }

    // Yapıcı metot (constructor): nesne oluşturulurken bir kez çalışır, başlangıç görünümünü kurar.
    public SekmeDugmesi()
    {
        // FlatStyle.Flat: sistemin 3 boyutlu düğme görünümünü kapatıp düz görünüm verir.
        FlatStyle = FlatStyle.Flat;
        // BorderSize = 0: düğme kenarlığını kaldırır.
        FlatAppearance.BorderSize = 0;
        // BackColor: arka plan rengi; Arayuz.Kart seçili temanın kart rengidir (tema değişince renk de değişir).
        BackColor = Arayuz.Kart;
        // Cursor: fare üzerine gelince el imleci gösterir, tıklanabilir olduğunu belli eder.
        Cursor = Cursors.Hand;
        // Font: yazı tipi; "Segoe UI", 10 punto, kalın.
        Font = new Font("Segoe UI", 10f, FontStyle.Bold);
    }

    // override OnPaint: düğmenin çizimini sistem yerine biz yaparız; Windows çizim gerektiğinde bu metodu çağırır.
    protected override void OnPaint(PaintEventArgs e)
    {
        // Graphics.Clear: tüm alanı arka plan rengiyle boyar (önceki çizimi siler).
        e.Graphics.Clear(BackColor);
        // TextRenderer.DrawText: yazıyı çizer. Seçiliyse koyu yazı rengi, değilse soluk renk kullanılır; ortalamak için TextFormatFlags verilir.
        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle,
            aktif ? Arayuz.Yazi : Arayuz.Soluk,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        // if (aktif): yalnızca seçili sekmede alt çizgi çizilir.
        if (aktif)
        {
            // using var: fırça iş bitince otomatik serbest bırakılır (bellek sızıntısını önler). SolidBrush: tek renkli fırçadır.
            using var firca = new SolidBrush(Arayuz.Vurgu);
            // FillRectangle: dolu dikdörtgen çizer; burada sekmenin altına 3 piksel kalınlığında vurgu çizgisi çizilir.
            e.Graphics.FillRectangle(firca, 0, Height - 3, Width, 3);
        }
    }
}
