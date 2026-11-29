namespace BeeEscape.Game;

/// <summary>Oyunun zorluk seviyeleri.</summary>
public enum DifficultyLevel
{
    Kolay,
    Normal,
    Zor
}

/// <summary>
/// Bir zorluk seviyesine ait sayısal oyun ayarları.
/// </summary>
/// <param name="BaseSpeed">Oyun başındaki engel hızı (piksel / saniye).</param>
/// <param name="GapHeight">Engellerin arasındaki boşluk yüksekliği.</param>
/// <param name="SpeedIncreasePerLevel">Her seviye atlandığında hıza eklenen değer.</param>
/// <param name="MaxSpeed">Hızın ulaşabileceği en yüksek değer.</param>
public sealed record DifficultySettings(float BaseSpeed, float GapHeight, float SpeedIncreasePerLevel, float MaxSpeed)
{
    /// <summary>Zorluk seviyesine karşılık gelen ayarları döndürür.</summary>
    public static DifficultySettings For(DifficultyLevel level) => level switch
    {
        DifficultyLevel.Kolay => new DifficultySettings(BaseSpeed: 150f, GapHeight: 195f, SpeedIncreasePerLevel: 12f, MaxSpeed: 260f),
        DifficultyLevel.Zor => new DifficultySettings(BaseSpeed: 215f, GapHeight: 145f, SpeedIncreasePerLevel: 20f, MaxSpeed: 360f),
        _ => new DifficultySettings(BaseSpeed: 180f, GapHeight: 170f, SpeedIncreasePerLevel: 15f, MaxSpeed: 310f)
    };
}
