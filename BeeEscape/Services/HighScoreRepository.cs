using BeeEscape.Game;

namespace BeeEscape.Services;

/// <summary>
/// Her zorluk seviyesi için en yüksek skoru bir metin dosyasında saklar.
/// Dosya biçimi: her satırda "Seviye=Skor" (örnek: Normal=12).
/// Dosya okunamazsa/yazılamazsa oyun çökmez; hata <see cref="LastError"/> ile bildirilir.
/// </summary>
public sealed class HighScoreRepository
{
    private readonly Dictionary<DifficultyLevel, int> _scores = new();

    public HighScoreRepository(string? filePath = null)
    {
        FilePath = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YMH219", "BeeEscape", "highscores.txt");
    }

    /// <summary>Skorların saklandığı dosyanın tam yolu.</summary>
    public string FilePath { get; }

    /// <summary>Son dosya işleminde oluşan hata mesajı (yoksa null).</summary>
    public string? LastError { get; private set; }

    /// <summary>Kayıtlı skorları dosyadan okur.</summary>
    public void Load()
    {
        _scores.Clear();
        LastError = null;

        try
        {
            if (!File.Exists(FilePath)) return;

            foreach (string line in File.ReadAllLines(FilePath))
            {
                string[] parts = line.Split('=', 2, StringSplitOptions.TrimEntries);
                if (parts.Length == 2
                    && Enum.TryParse(parts[0], out DifficultyLevel level)
                    && int.TryParse(parts[1], out int score)
                    && score >= 0)
                {
                    _scores[level] = score;
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            LastError = $"En yüksek skor dosyası okunamadı: {ex.Message}";
        }
    }

    /// <summary>Verilen zorluk seviyesindeki en yüksek skoru döndürür.</summary>
    public int GetHighScore(DifficultyLevel level) => _scores.TryGetValue(level, out int score) ? score : 0;

    /// <summary>
    /// Skor mevcut rekordan büyükse kaydeder.
    /// </summary>
    /// <returns>Yeni rekor kırıldıysa true.</returns>
    public bool TrySubmit(DifficultyLevel level, int score)
    {
        if (score <= GetHighScore(level)) return false;

        _scores[level] = score;
        Save();
        return true;
    }

    private void Save()
    {
        LastError = null;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            using var writer = new StreamWriter(FilePath, append: false);
            foreach ((DifficultyLevel level, int score) in _scores.OrderBy(kv => kv.Key))
            {
                writer.WriteLine($"{level}={score}");
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            LastError = $"En yüksek skor kaydedilemedi: {ex.Message}";
        }
    }
}
