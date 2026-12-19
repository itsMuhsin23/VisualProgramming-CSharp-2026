using System.Drawing.Drawing2D;

namespace Scene;

/// <summary>Draws a scene: sky, sun, house, tree and ground, using only simple GDI+ shapes.</summary>
public partial class Form1 : Form
{
    /// <summary>Creates the form.</summary>
    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.FromArgb(222, 241, 252)); // sky

        DrawGround(g);
        DrawSun(g);
        DrawTree(g);
        DrawHouse(g);
    }

    /// <summary>Ground strip along the bottom — FillRectangle.</summary>
    private void DrawGround(Graphics g)
    {
        using var grass = new SolidBrush(Color.FromArgb(134, 195, 122));
        g.FillRectangle(grass, 0, 320, ClientSize.Width, ClientSize.Height - 320);
    }

    /// <summary>Sun: FillEllipse for the disc, DrawLine for each of the 8 rays.</summary>
    private void DrawSun(Graphics g)
    {
        const int cx = 490, cy = 90, radius = 32;

        using var rayPen = new Pen(Color.FromArgb(230, 160, 20), 3);
        for (int i = 0; i < 8; i++)
        {
            double angle = i * Math.PI / 4;
            float dx = (float)Math.Cos(angle);
            float dy = (float)Math.Sin(angle);
            g.DrawLine(rayPen,
                cx + dx * (radius + 10), cy + dy * (radius + 10),
                cx + dx * (radius + 30), cy + dy * (radius + 30));
        }

        using var fill = new SolidBrush(Color.FromArgb(250, 205, 20));
        using var edge = new Pen(Color.FromArgb(230, 160, 20), 3);
        g.FillEllipse(fill, cx - radius, cy - radius, radius * 2, radius * 2);
        g.DrawEllipse(edge, cx - radius, cy - radius, radius * 2, radius * 2);
    }

    /// <summary>Tree: FillRectangle trunk, FillEllipse crown.</summary>
    private void DrawTree(Graphics g)
    {
        using var outline = new Pen(Color.FromArgb(30, 40, 60), 3);
        using var trunk = new SolidBrush(Color.FromArgb(125, 75, 35));
        using var crown = new SolidBrush(Color.FromArgb(70, 220, 120));

        g.FillRectangle(trunk, 447, 270, 16, 50);
        g.DrawRectangle(outline, 447, 270, 16, 50);
        g.FillEllipse(crown, 415, 195, 80, 80);
        g.DrawEllipse(outline, 415, 195, 80, 80);
    }

    /// <summary>House: body, roof (two DrawLine strokes), door and windows.</summary>
    private void DrawHouse(Graphics g)
    {
        using var outline = new Pen(Color.FromArgb(30, 40, 60), 3);
        using var wall = new SolidBrush(Color.FromArgb(253, 228, 140));
        using var roof = new SolidBrush(Color.FromArgb(183, 85, 10));
        using var door = new SolidBrush(Color.FromArgb(125, 75, 35));
        using var glass = new SolidBrush(Color.FromArgb(170, 215, 245));

        // body — FillRectangle + DrawRectangle
        var body = new Rectangle(100, 200, 160, 120);
        g.FillRectangle(wall, body);
        g.DrawRectangle(outline, body);

        // roof — filled triangle, outlined with two DrawLine strokes
        var apex = new Point(180, 120);
        var left = new Point(75, 200);
        var right = new Point(285, 200);
        g.FillPolygon(roof, new[] { left, apex, right });
        g.DrawLine(outline, left, apex);
        g.DrawLine(outline, apex, right);

        // door — FillRectangle
        g.FillRectangle(door, 160, 250, 40, 70);
        g.DrawRectangle(outline, 160, 250, 40, 70);

        // windows — DrawRectangle (with panes)
        DrawWindow(g, glass, outline, 120, 225);
        DrawWindow(g, glass, outline, 205, 225);
    }

    private static void DrawWindow(Graphics g, Brush glass, Pen outline, int x, int y)
    {
        const int size = 32;
        g.FillRectangle(glass, x, y, size, size);
        g.DrawRectangle(outline, x, y, size, size);
        g.DrawLine(outline, x + size / 2, y, x + size / 2, y + size);
        g.DrawLine(outline, x, y + size / 2, x + size, y + size / 2);
    }
}
