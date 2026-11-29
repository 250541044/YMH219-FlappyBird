using System.Drawing.Drawing2D;

namespace BeeEscape.Game;

/// <summary>
/// Oyuncunun kontrol ettiği arı. Tuşa basıldığında yukarı doğru hız kazanır,
/// her karede yer çekimi etkisiyle aşağı doğru hızlanır.
/// </summary>
public sealed class Bee : GameObject
{
    /// <summary>Yer çekimi ivmesi (piksel / saniye²).</summary>
    public const float Gravity = 1500f;

    /// <summary>Kanat çırpıldığında verilen anlık dikey hız (negatif = yukarı).</summary>
    public const float FlapVelocity = -430f;

    /// <summary>Düşüş hızının üst sınırı.</summary>
    public const float MaxFallSpeed = 620f;

    private const float BeeWidth = 46f;
    private const float BeeHeight = 34f;

    private float _wingPhase;
    private float _hoverTime;
    private readonly float _startY;

    public Bee(float x, float y) : base(x, y, BeeWidth, BeeHeight)
    {
        _startY = y;
    }

    /// <summary>Dikey hız (piksel / saniye). Pozitif değer aşağı yönü gösterir.</summary>
    public float VelocityY { get; private set; }

    /// <summary>
    /// Çarpışma kontrolünde kullanılan alan. Çizilen gövdeden biraz küçüktür,
    /// böylece kanat uçlarının engele değmesi oyunu bitirmez.
    /// </summary>
    public RectangleF HitBox => RectangleF.Inflate(Bounds, -6f, -5f);

    /// <summary>Kanat çırpma: arıya yukarı yönlü anlık hız verir.</summary>
    public void Flap()
    {
        VelocityY = FlapVelocity;
        _wingPhase = 0f;
    }

    /// <summary>Oyun başlamadan önce arının yerinde hafifçe süzülmesini sağlar.</summary>
    public void Hover(float deltaTime)
    {
        _hoverTime += deltaTime;
        _wingPhase += deltaTime * 18f;
        Y = _startY + MathF.Sin(_hoverTime * 4f) * 8f;
        VelocityY = 0f;
    }

    public override void Update(float deltaTime)
    {
        VelocityY = Math.Min(VelocityY + Gravity * deltaTime, MaxFallSpeed);
        Y += VelocityY * deltaTime;
        _wingPhase += deltaTime * 24f;
    }

    /// <summary>Arıyı tavanın üstüne çıkmayacak şekilde sınırlar.</summary>
    public void ClampToCeiling()
    {
        if (Y < 0)
        {
            Y = 0;
            VelocityY = 0;
        }
    }

    /// <summary>Arıyı zemin seviyesine yerleştirir (oyun bittiğinde kullanılır).</summary>
    public void LandOn(float groundY)
    {
        Y = groundY - Height;
        VelocityY = 0;
    }

    public override void Draw(Graphics g)
    {
        GraphicsState state = g.Save();

        // Arı, dikey hızına göre hafifçe yukarı/aşağı eğilir.
        float angle = Math.Clamp(VelocityY / 12f, -25f, 70f);
        g.TranslateTransform(X + Width / 2f, Y + Height / 2f);
        g.RotateTransform(angle);

        float w = Width, h = Height;
        var body = new RectangleF(-w / 2f, -h / 2f, w, h);

        // Kanatlar (gövdenin arkasında, çırpma animasyonlu)
        float wingLift = MathF.Sin(_wingPhase) * 7f;
        using (var wingBrush = new SolidBrush(Color.FromArgb(170, 220, 240, 255)))
        using (var wingPen = new Pen(Color.FromArgb(200, 120, 160, 200), 1.5f))
        {
            var backWing = new RectangleF(-6f, -h / 2f - 16f - wingLift, 20f, 22f);
            var frontWing = new RectangleF(-16f, -h / 2f - 14f - wingLift, 22f, 24f);
            g.FillEllipse(wingBrush, backWing);
            g.DrawEllipse(wingPen, backWing);
            g.FillEllipse(wingBrush, frontWing);
            g.DrawEllipse(wingPen, frontWing);
        }

        // İğne
        using (var stingBrush = new SolidBrush(Color.FromArgb(40, 30, 20)))
        {
            g.FillPolygon(stingBrush, new[]
            {
                new PointF(-w / 2f + 2f, -4f),
                new PointF(-w / 2f - 9f, 0f),
                new PointF(-w / 2f + 2f, 4f)
            });
        }

        // Gövde ve siyah çizgiler
        using (var bodyPath = new GraphicsPath())
        {
            bodyPath.AddEllipse(body);
            using var bodyBrush = new LinearGradientBrush(body, Color.FromArgb(255, 222, 60), Color.FromArgb(240, 170, 20), LinearGradientMode.Vertical);
            g.FillPath(bodyBrush, bodyPath);

            Region oldClip = g.Clip;
            g.SetClip(bodyPath, CombineMode.Intersect);
            using (var stripeBrush = new SolidBrush(Color.FromArgb(45, 35, 25)))
            {
                g.FillRectangle(stripeBrush, -10f, -h / 2f, 7f, h);
                g.FillRectangle(stripeBrush, 2f, -h / 2f, 7f, h);
                g.FillRectangle(stripeBrush, -w / 2f, -h / 2f, 7f, h);
            }
            g.Clip = oldClip;

            using var outline = new Pen(Color.FromArgb(60, 45, 30), 2f);
            g.DrawPath(outline, bodyPath);
        }

        // Göz
        g.FillEllipse(Brushes.White, w / 2f - 15f, -h / 2f + 6f, 11f, 11f);
        g.FillEllipse(Brushes.Black, w / 2f - 10f, -h / 2f + 9f, 5f, 6f);

        // Anten
        using (var antennaPen = new Pen(Color.FromArgb(45, 35, 25), 2f))
        {
            g.DrawBezier(antennaPen, w / 2f - 10f, -h / 2f + 3f, w / 2f - 6f, -h / 2f - 8f, w / 2f, -h / 2f - 10f, w / 2f + 4f, -h / 2f - 6f);
            g.FillEllipse(Brushes.Black, w / 2f + 2f, -h / 2f - 9f, 5f, 5f);
        }

        g.Restore(state);
    }
}
