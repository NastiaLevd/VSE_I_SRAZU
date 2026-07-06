using System.Drawing.Drawing2D;

namespace SportManager;

internal static class Theme
{
    public static readonly Color Ink = Color.FromArgb(40, 42, 44);
    public static readonly Color Muted = Color.FromArgb(103, 107, 110);
    public static readonly Color Surface = Color.White;
    public static readonly Color Canvas = Color.FromArgb(245, 245, 244);
    public static readonly Color Primary = Color.FromArgb(75, 92, 88);
    public static readonly Color PrimaryDark = Color.FromArgb(49, 55, 55);
    public static readonly Color Secondary = Color.FromArgb(96, 101, 102);
    public static readonly Color Danger = Color.FromArgb(132, 79, 79);
    public static readonly Color Border = Color.FromArgb(220, 222, 222);

    public static Font Font(float size = 10, FontStyle style = FontStyle.Regular) =>
        new("Segoe UI", size, style);

    public static Button Button(string text, Color? color = null)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = false,
            Height = 40,
            FlatStyle = FlatStyle.Flat,
            BackColor = color ?? Primary,
            ForeColor = Color.White,
            Font = Font(9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Padding = new Padding(12, 0, 12, 0)
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Border;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ColumnHeadersHeight = 42;
        grid.RowTemplate.Height = 36;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(238, 239, 239),
            ForeColor = Ink,
            Font = Font(9, FontStyle.Bold),
            Padding = new Padding(6),
            SelectionBackColor = Color.FromArgb(238, 239, 239)
        };
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Surface,
            ForeColor = Ink,
            Font = Font(9.5f),
            Padding = new Padding(6),
            SelectionBackColor = Color.FromArgb(224, 230, 228),
            SelectionForeColor = PrimaryDark
        };
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 247);
    }

    public static void PaintRounded(Graphics graphics, Rectangle bounds, Color color, int radius = 8)
    {
        using var path = new GraphicsPath();
        var diameter = radius * 2;
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        using var brush = new SolidBrush(color);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.FillPath(brush, path);
    }
}
