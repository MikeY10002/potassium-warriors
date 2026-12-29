using System.Drawing.Drawing2D;

namespace PotassiumLauncher;

internal sealed class ArenaHeader : Panel
{
    private readonly Bitmap? _arena;

    public ArenaHeader()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        AccessibleName = "Potassium Warriors";
        using var stream = typeof(ArenaHeader).Assembly.GetManifestResourceStream("Arena.jpg");
        // Source-only checkouts may contain the LFS pointer.
        if (stream is { Length: > 1024 })
        {
            using var image = Image.FromStream(stream);
            _arena = new Bitmap(image);
        }
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (Width == 0 || Height == 0) return;
        var g = e.Graphics;
        g.Clear(Color.FromArgb(36, 54, 74));
        if (_arena != null)
        {
            float scale = Math.Max((float)Width / _arena.Width, (float)Height / _arena.Height);
            float h = Height / scale;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(_arena, ClientRectangle, 0, (_arena.Height - h) * .64f,
                Width / scale, h, GraphicsUnit.Pixel);
        }

        using var shade = new LinearGradientBrush(ClientRectangle,
            Color.FromArgb(250, 13, 20, 32), Color.FromArgb(40, 12, 16, 23), 0f);
        shade.Blend = new Blend { Positions = [0, .42f, 1], Factors = [0, .12f, 1] };
        g.FillRectangle(shade, ClientRectangle);
        float unit = Height / 154f;
        using var gold = new SolidBrush(Color.FromArgb(255, 210, 64));
        using var title = new Font("Segoe UI Black", 36 * unit, FontStyle.Italic, GraphicsUnit.Pixel);
        using var label = new Font("Segoe UI", 12 * unit, FontStyle.Bold, GraphicsUnit.Pixel);
        g.FillRectangle(gold, 0, 0, 5 * unit, Height);
        g.DrawString("POTASSIUM", title, Brushes.White, 22 * unit, 14 * unit);
        g.DrawString("WARRIORS", title, gold, 22 * unit, 52 * unit);
        g.DrawString("GAME LAUNCHER     /     V" + Core.LauncherConfig.CurrentLauncherVersion,
            label, Brushes.White, 28 * unit, 113 * unit);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _arena?.Dispose();
        base.Dispose(disposing);
    }
}
