namespace VoiceGuard;

internal enum ButtonKind { Secondary, Primary, Danger }

internal static class Ui
{
    public static readonly Color Navy = Color.FromArgb(24, 38, 66);
    public static readonly Color Accent = Color.FromArgb(59, 111, 224);
    public static readonly Color Muted = Color.FromArgb(90, 100, 120);
    public static readonly Color Background = Color.FromArgb(245, 247, 250);
    public static readonly Color Border = Color.FromArgb(214, 220, 232);
    public static readonly Color Danger = Color.FromArgb(179, 38, 30);
    public static readonly Color Success = Color.FromArgb(30, 130, 60);
    public static readonly Color Warning = Color.FromArgb(150, 90, 0);

    public static Label MakeLabel(string text, int x, int y, int w, int h,
        Color? color = null, float size = 9.5f, FontStyle style = FontStyle.Regular)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(w, h),
            AutoSize = false,
            ForeColor = color ?? Navy,
            Font = new Font("Segoe UI", size, style),
            BackColor = Color.Transparent
        };
    }

    public static void StyleButton(Button b, ButtonKind kind)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.UseVisualStyleBackColor = false;
        b.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        b.Cursor = Cursors.Hand;
        b.Tag = kind;
        b.EnabledChanged += (_, _) => ApplyButtonLook(b);
        ApplyButtonLook(b);
    }

    public static void SetKind(Button b, ButtonKind kind)
    {
        b.Tag = kind;
        ApplyButtonLook(b);
    }

    private static void ApplyButtonLook(Button b)
    {
        var kind = b.Tag is ButtonKind k ? k : ButtonKind.Secondary;
        b.FlatAppearance.BorderColor = Color.FromArgb(154, 168, 196);
        b.FlatAppearance.BorderSize = kind == ButtonKind.Secondary && b.Enabled ? 1 : 0;

        if (!b.Enabled)
        {
            b.BackColor = Color.FromArgb(201, 209, 224);
            b.ForeColor = Color.FromArgb(90, 104, 130);
            return;
        }

        switch (kind)
        {
            case ButtonKind.Primary:
                b.BackColor = Navy;
                b.ForeColor = Color.White;
                break;
            case ButtonKind.Danger:
                b.BackColor = Danger;
                b.ForeColor = Color.White;
                break;
            default:
                b.BackColor = Color.White;
                b.ForeColor = Navy;
                break;
        }
    }

    public static void StyleSegment(Button b, bool active)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.UseVisualStyleBackColor = false;
        b.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        b.Cursor = Cursors.Hand;
        b.BackColor = active ? Color.White : Color.FromArgb(228, 232, 240);
        b.ForeColor = active ? Navy : Color.FromArgb(58, 74, 104);
    }
}
