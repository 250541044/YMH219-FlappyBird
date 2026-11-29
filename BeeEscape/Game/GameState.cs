namespace BeeEscape.Game;

/// <summary>Oyunun bulunabileceği durumlar.</summary>
public enum GameState
{
    /// <summary>Oyun hazır, oyuncunun ilk tuşa basması bekleniyor.</summary>
    Ready,

    /// <summary>Oyun devam ediyor.</summary>
    Running,

    /// <summary>Oyun duraklatıldı.</summary>
    Paused,

    /// <summary>Oyuncu çarptı, oyun bitti.</summary>
    GameOver
}
