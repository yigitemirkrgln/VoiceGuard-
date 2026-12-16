namespace VoiceGuard;

/// <summary>Altı çizgili sekme düğmesi.</summary>
internal sealed class TabButton : Button
{
    private bool active;

    public bool Active
    {
        get => active;
        set
        {
            active = value;
            Invalidate();
        }
    }

    public TabButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Color.White;
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI", 10f, FontStyle.Bold);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(BackColor);
        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle,
            active ? Ui.Navy : Ui.Muted,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        if (active)
        {
            using var brush = new SolidBrush(Ui.Accent);
            e.Graphics.FillRectangle(brush, 0, Height - 3, Width, 3);
        }
    }
}
