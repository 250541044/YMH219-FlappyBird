namespace BeeEscape.Game;

/// <summary>
/// Oyun alanındaki tüm görsel/hareketli nesnelerin ortak taban sınıfı.
/// Konum ve boyut bilgisini tutar; güncelleme ve çizim işini alt sınıflara bırakır.
/// </summary>
public abstract class GameObject
{
    protected GameObject(float x, float y, float width, float height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public float X { get; protected set; }
    public float Y { get; protected set; }
    public float Width { get; protected set; }
    public float Height { get; protected set; }

    /// <summary>Nesnenin ekrandaki dikdörtgen alanı.</summary>
    public RectangleF Bounds => new(X, Y, Width, Height);

    /// <summary>Nesnenin durumunu bir kare (frame) ilerletir.</summary>
    /// <param name="deltaTime">Önceki kareden bu yana geçen süre (saniye).</param>
    public abstract void Update(float deltaTime);

    /// <summary>Nesneyi verilen grafik yüzeyine çizer.</summary>
    public abstract void Draw(Graphics g);
}
