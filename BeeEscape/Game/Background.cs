using System.Drawing.Drawing2D;

namespace BeeEscape.Game;

/// <summary>
/// Gece gökyüzü, yıldızlar, uzaktaki tepeler ve kayan zeminden oluşan arka plan.
/// Tepeler ve zemin farklı hızlarda kayarak derinlik (parallax) hissi verir.
/// </summary>
public sealed class Background
{
    public const float GroundHeight = 70f;

    private readonly Size _size;
    private readonly PointF[] _stars;
    private float _hillOffset;
    private float _groundOffset;

    public Background(Size size, int seed = 42)
    {
        _size = size;
        var random = new Random(seed);
        _stars = new PointF[60];
        for (int i = 0; i < _stars.Length; i++)
        {
            _stars[i] = new PointF(random.Next(size.Width), random.Next((int)(size.Height * 0.6f)));
        }
    }

    public float GroundY => _size.Height - GroundHeight;

    /// <summary>Arka planı oyun hızına göre kaydırır.</summary>
    public void Scroll(float deltaTime, float speed)
    {
        _hillOffset = (_hillOffset + speed * 0.3f * deltaTime) % 240f;
        _groundOffset = (_groundOffset + speed * deltaTime) % 40f;
    }

    public void DrawSky(Graphics g)
    {
        var sky = new Rectangle(0, 0, _size.Width, _size.Height);
        using (var skyBrush = new LinearGradientBrush(sky, Color.FromArgb(18, 24, 62), Color.FromArgb(70, 60, 130), LinearGradientMode.Vertical))
        {
            g.FillRectangle(skyBrush, sky);
        }

        foreach (PointF star in _stars)
        {
            g.FillEllipse(Brushes.White, star.X, star.Y, 2f, 2f);
        }

        // Ay
        using (var moonGlow = new SolidBrush(Color.FromArgb(40, 255, 250, 210)))
        {
            g.FillEllipse(moonGlow, _size.Width - 120, 40, 80, 80);
        }
        using (var moon = new SolidBrush(Color.FromArgb(255, 250, 220)))
        {
            g.FillEllipse(moon, _size.Width - 108, 52, 56, 56);
        }

        // Uzak tepeler (yavaş kayar)
        using var hillBrush = new SolidBrush(Color.FromArgb(40, 70, 90));
        for (float x = -_hillOffset - 240; x < _size.Width + 240; x += 240)
        {
            g.FillEllipse(hillBrush, x, GroundY - 90, 300, 200);
        }
    }

    public void DrawGround(Graphics g)
    {
        var ground = new RectangleF(0, GroundY, _size.Width, GroundHeight);
        using (var soil = new LinearGradientBrush(ground, Color.FromArgb(120, 80, 45), Color.FromArgb(70, 45, 25), LinearGradientMode.Vertical))
        {
            g.FillRectangle(soil, ground);
        }

        using (var grass = new SolidBrush(Color.FromArgb(70, 170, 80)))
        {
            g.FillRectangle(grass, 0, GroundY, _size.Width, 14);
        }

        // Kayan çim desenleri hareket hissini güçlendirir
        using var tuft = new SolidBrush(Color.FromArgb(50, 130, 60));
        for (float x = -_groundOffset; x < _size.Width; x += 40)
        {
            g.FillPolygon(tuft, new[]
            {
                new PointF(x, GroundY + 14), new PointF(x + 10, GroundY + 2), new PointF(x + 20, GroundY + 14)
            });
        }

        using var line = new Pen(Color.FromArgb(40, 25, 15), 2f);
        g.DrawLine(line, 0, GroundY, _size.Width, GroundY);
    }
}
