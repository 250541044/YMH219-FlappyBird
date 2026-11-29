using System.Drawing.Drawing2D;

namespace BeeEscape.Game;

/// <summary>
/// Üstte ve altta birer kristal sütundan oluşan engel çifti.
/// Ortadaki boşluktan geçen oyuncu 1 puan kazanır.
/// </summary>
public sealed class PillarPair : GameObject
{
    public const float PillarWidth = 72f;
    private const float CapHeight = 22f;

    private readonly float _groundY;

    public PillarPair(float x, float gapTop, float gapHeight, float groundY)
        : base(x, 0, PillarWidth, groundY)
    {
        _groundY = groundY;
        GapTop = gapTop;
        GapHeight = gapHeight;
    }

    /// <summary>Boşluğun üst kenarının Y koordinatı.</summary>
    public float GapTop { get; private set; }

    /// <summary>Oyuncunun geçebileceği boşluğun yüksekliği.</summary>
    public float GapHeight { get; private set; }

    /// <summary>Engelin sola doğru kayma hızı (piksel / saniye). Oyun motoru tarafından ayarlanır.</summary>
    public float Speed { get; set; }

    /// <summary>Oyuncu bu engeli geçip puan aldı mı?</summary>
    public bool IsPassed { get; private set; }

    /// <summary>Engel tamamen ekranın solundan çıktı mı?</summary>
    public bool IsOffScreen => X + Width < 0;

    public RectangleF TopRect => new(X, 0, Width, GapTop);

    public RectangleF BottomRect => new(X, GapTop + GapHeight, Width, _groundY - (GapTop + GapHeight));

    public override void Update(float deltaTime)
    {
        X -= Speed * deltaTime;
    }

    /// <summary>
    /// Ekran dışına çıkan engeli yeni bir konuma taşır (nesne yeniden kullanılır, yeni nesne üretilmez).
    /// </summary>
    public void Reposition(float newX, float gapTop, float gapHeight)
    {
        X = newX;
        GapTop = gapTop;
        GapHeight = gapHeight;
        IsPassed = false;
    }

    /// <summary>Oyuncu engelin sağ kenarını geçtiyse engeli "geçildi" olarak işaretler.</summary>
    /// <returns>Engel bu çağrıda ilk kez geçildiyse true.</returns>
    public bool TryMarkPassed(float playerX)
    {
        if (!IsPassed && playerX > X + Width)
        {
            IsPassed = true;
            return true;
        }
        return false;
    }

    public bool CollidesWith(RectangleF hitBox) =>
        hitBox.IntersectsWith(TopRect) || hitBox.IntersectsWith(BottomRect);

    public override void Draw(Graphics g)
    {
        DrawPillar(g, TopRect, capAtBottom: true);
        DrawPillar(g, BottomRect, capAtBottom: false);
    }

    private static void DrawPillar(Graphics g, RectangleF rect, bool capAtBottom)
    {
        if (rect.Height <= 0) return;

        using (var bodyBrush = new LinearGradientBrush(
                   new RectangleF(rect.X - 1, rect.Y, rect.Width + 2, Math.Max(rect.Height, 1)),
                   Color.FromArgb(150, 90, 210), Color.FromArgb(70, 35, 130), LinearGradientMode.Horizontal))
        {
            g.FillRectangle(bodyBrush, rect.X + 6, rect.Y, rect.Width - 12, rect.Height);
        }

        // Kristal yüzey parlaklığı
        using (var shine = new SolidBrush(Color.FromArgb(90, 255, 255, 255)))
        {
            g.FillRectangle(shine, rect.X + 14, rect.Y, 6, rect.Height);
        }

        // Sütun başlığı (boşluğa bakan uç)
        float capY = capAtBottom ? rect.Bottom - CapHeight : rect.Y;
        var cap = new RectangleF(rect.X, capY, rect.Width, CapHeight);
        using (var capBrush = new LinearGradientBrush(cap, Color.FromArgb(200, 150, 255), Color.FromArgb(100, 50, 170), LinearGradientMode.Horizontal))
        {
            g.FillRectangle(capBrush, cap);
        }

        using var edge = new Pen(Color.FromArgb(50, 20, 90), 2f);
        g.DrawRectangle(edge, rect.X + 6, rect.Y, rect.Width - 12, rect.Height);
        g.DrawRectangle(edge, cap.X, cap.Y, cap.Width, cap.Height);

        // Başlıktaki küçük elmas süs
        float cx = cap.X + cap.Width / 2f, cy = cap.Y + cap.Height / 2f;
        using var gem = new SolidBrush(Color.FromArgb(240, 255, 230, 120));
        g.FillPolygon(gem, new[]
        {
            new PointF(cx, cy - 7), new PointF(cx + 7, cy), new PointF(cx, cy + 7), new PointF(cx - 7, cy)
        });
    }
}
