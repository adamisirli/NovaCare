using System.Drawing.Drawing2D;

namespace NovaCareDesk.Forms;

public static class UiTheme
{
    public static readonly Color Ink = Color.FromArgb(26, 33, 48);
    public static readonly Color Muted = Color.FromArgb(102, 112, 133);
    public static readonly Color Surface = Color.FromArgb(248, 250, 252);
    public static readonly Color Panel = Color.White;
    public static readonly Color Navy = Color.FromArgb(18, 32, 58);
    public static readonly Color Accent = Color.FromArgb(0, 145, 160);
    public static readonly Color AccentDark = Color.FromArgb(0, 104, 116);
    public static readonly Color Danger = Color.FromArgb(213, 63, 73);
    public static readonly Color Border = Color.FromArgb(226, 232, 240);

    public static Font TitleFont(float size = 18) => new("Segoe UI Semibold", size, FontStyle.Bold);
    public static Font TextFont(float size = 10) => new("Segoe UI", size, FontStyle.Regular);
    public static Font BoldFont(float size = 10) => new("Segoe UI Semibold", size, FontStyle.Bold);

    public static Button CreatePrimaryButton(string text)
    {
        Button button = CreateFlatButton(text, Accent, Color.White);
        button.FlatAppearance.MouseOverBackColor = AccentDark;
        return button;
    }

    public static Button CreateSecondaryButton(string text)
    {
        Button button = CreateFlatButton(text, Color.FromArgb(238, 242, 247), Ink);
        button.FlatAppearance.BorderColor = Border;
        button.FlatAppearance.BorderSize = 1;
        return button;
    }

    public static Button CreateDangerButton(string text)
    {
        Button button = CreateFlatButton(text, Danger, Color.White);
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 45, 55);
        return button;
    }

    public static TextBox CreateTextBox()
    {
        return new TextBox
        {
            BorderStyle = BorderStyle.FixedSingle,
            Font = TextFont(10.5f),
            Height = 34,
            Margin = new Padding(0, 4, 0, 12)
        };
    }

    public static ComboBox CreateComboBox(params string[] items)
    {
        ComboBox comboBox = new()
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = TextFont(10.5f),
            Height = 34,
            Margin = new Padding(0, 4, 0, 12)
        };
        comboBox.Items.AddRange(items);
        if (comboBox.Items.Count > 0)
        {
            comboBox.SelectedIndex = 0;
        }

        return comboBox;
    }

    public static Label CreateLabel(string text, float size = 9.5f, bool bold = false)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            Font = bold ? BoldFont(size) : TextFont(size),
            ForeColor = bold ? Ink : Muted,
            Margin = new Padding(0, 0, 0, 0)
        };
    }

    public static Panel CreateCard()
    {
        return new Panel
        {
            BackColor = Panel,
            Padding = new Padding(18),
            Margin = new Padding(0, 0, 16, 16)
        };
    }

    public static void PaintRoundedPanel(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel)
        {
            return;
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle rectangle = new(0, 0, panel.Width - 1, panel.Height - 1);
        using GraphicsPath path = RoundedRectangle(rectangle, 10);
        using SolidBrush brush = new(panel.BackColor);
        using Pen pen = new(Border);
        e.Graphics.FillPath(brush, path);
        e.Graphics.DrawPath(pen, path);
    }

    private static Button CreateFlatButton(string text, Color backColor, Color foreColor)
    {
        return new Button
        {
            Text = text,
            BackColor = backColor,
            ForeColor = foreColor,
            FlatStyle = FlatStyle.Flat,
            Font = BoldFont(10),
            Height = 40,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 6, 8, 0)
        };
    }

    private static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
    {
        int diameter = radius * 2;
        GraphicsPath path = new();
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
