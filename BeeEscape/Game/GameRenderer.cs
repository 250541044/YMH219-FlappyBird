using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace BeeEscape.Game;

/// <summary>
/// Oyun motorunun durumunu ekrana çizer: arka plan, engeller, arı, skor
/// ve duruma göre bilgi panelleri (Hazır / Duraklatıldı / Game Over).
/// </summary>
public sealed class GameRenderer : IDisposable
{
    private readonly Font _scoreFont = new("Segoe UI", 34f, FontStyle.Bold);
    private readonly Font _titleFont = new("Segoe UI", 26f, FontStyle.Bold);
    private readonly Font _textFont = new("Segoe UI", 12f, FontStyle.Regular);
    private readonly StringFormat _center = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

    /// <summary>Game Over ekranında gösterilecek en yüksek skor.</summary>
    public int HighScore { get; set; }

    /// <summary>Son oyunda yeni rekor kırıldıysa true.</summary>
    public bool IsNewRecord { get; set; }

    /// <summary>Demo (otomatik oynatma) modu açıksa ekranda belirtilir.</summary>
    public bool IsDemoMode { get; set; }

    public void Render(Graphics g, GameEngine engine)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        engine.Background.DrawSky(g);
        foreach (PillarPair pillar in engine.Pillars)
        {
            pillar.Draw(g);
        }
        engine.Background.DrawGround(g);
        engine.Bee.Draw(g);

        if (engine.State != GameState.Ready)
            DrawScore(g, engine);

        if (IsDemoMode)
            g.DrawString("DEMO MODU (D ile kapat)", _textFont, Brushes.White, 10, engine.GroundY + 30);

        switch (engine.State)
        {
            case GameState.Ready:
                // Hazır ekranında panel, süzülen arının altında kalacak şekilde aşağıda çizilir.
                DrawPanel(g, engine.FieldSize, engine.FieldSize.Height * 0.52f, "ARI KAÇIŞI",
                    "Başlamak için SPACE / ↑ veya tıkla\n\nP: Duraklat   Enter: Yeni oyun\nM: Ses aç/kapat   D: Demo modu");
                break;
            case GameState.Paused:
                DrawPanel(g, engine.FieldSize, CenteredTop(engine.FieldSize), "DURAKLATILDI", "Devam etmek için P tuşuna bas");
                break;
            case GameState.GameOver:
                string record = IsNewRecord ? "\n★ YENİ REKOR! ★" : string.Empty;
                DrawPanel(g, engine.FieldSize, CenteredTop(engine.FieldSize), "GAME OVER",
                    $"Skor: {engine.Score}     En yüksek: {HighScore}{record}\n\nYeniden başlamak için ENTER");
                break;
        }
    }

    private void DrawScore(Graphics g, GameEngine engine)
    {
        var rect = new RectangleF(0, 20, engine.FieldSize.Width, 50);
        using var shadow = new SolidBrush(Color.FromArgb(160, 0, 0, 0));
        g.DrawString(engine.Score.ToString(), _scoreFont, shadow, new RectangleF(rect.X + 3, rect.Y + 3, rect.Width, rect.Height), _center);
        g.DrawString(engine.Score.ToString(), _scoreFont, Brushes.White, rect, _center);
    }

    private const float PanelHeight = 210f;

    private static float CenteredTop(Size field) => field.Height / 2f - PanelHeight / 2f - 20f;

    private void DrawPanel(Graphics g, Size field, float top, string title, string text)
    {
        var panel = new RectangleF(40, top, field.Width - 80, PanelHeight);

        using (var path = RoundedRect(panel, 18))
        using (var fill = new SolidBrush(Color.FromArgb(200, 20, 15, 45)))
        using (var border = new Pen(Color.FromArgb(255, 222, 60), 3f))
        {
            g.FillPath(fill, path);
            g.DrawPath(border, path);
        }

        using var titleBrush = new SolidBrush(Color.FromArgb(255, 222, 60));
        g.DrawString(title, _titleFont, titleBrush, new RectangleF(panel.X, panel.Y + 12, panel.Width, 50), _center);
        g.DrawString(text, _textFont, Brushes.White, new RectangleF(panel.X + 10, panel.Y + 62, panel.Width - 20, panel.Height - 72), _center);
    }

    private static GraphicsPath RoundedRect(RectangleF r, float radius)
    {
        float d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public void Dispose()
    {
        _scoreFont.Dispose();
        _titleFont.Dispose();
        _textFont.Dispose();
        _center.Dispose();
    }
}
