namespace BeeEscape.Controls;

/// <summary>
/// Oyunun çizildiği, titreşimsiz (double-buffered) özel kontrol.
/// Yön tuşları ve boşluk tuşunu "giriş tuşu" kabul eder; böylece bu tuşlar
/// odak değiştirmek yerine KeyDown olayına ulaşır.
/// </summary>
public sealed class GameCanvas : Control
{
    public GameCanvas()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint
                 | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint
                 | ControlStyles.ResizeRedraw
                 | ControlStyles.Selectable, true);
        TabStop = true;
    }

    protected override bool IsInputKey(Keys keyData) =>
        keyData is Keys.Up or Keys.Down or Keys.Left or Keys.Right or Keys.Space || base.IsInputKey(keyData);
}
