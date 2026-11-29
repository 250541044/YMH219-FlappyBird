namespace BeeEscape.Game;

/// <summary>
/// Oyunun kurallarını ve durumunu yöneten sınıf.
/// Arının hareketi, engellerin kaydırılması/yeniden konumlandırılması,
/// skor, seviye, hız ve çarpışma kontrolü burada yapılır.
/// Arayüzden bağımsızdır; form yalnızca olayları dinler ve çizim yapar.
/// </summary>
public sealed class GameEngine
{
    /// <summary>Ekranda aynı anda bulunan engel çifti sayısı.</summary>
    public const int PillarCount = 3;

    /// <summary>İki engel arasındaki yatay mesafe.</summary>
    public const float PillarSpacing = 230f;

    /// <summary>Kaç puanda bir seviye atlanacağı.</summary>
    public const int ScorePerLevel = 5;

    private const float GapMargin = 60f;

    /// <summary>Art arda gelen iki engelin boşlukları arasındaki en büyük dikey fark (oyun adil kalsın diye).</summary>
    private const float MaxGapShift = 160f;

    private readonly Random _random;
    private readonly List<PillarPair> _pillars = new();
    private DifficultySettings _settings;

    public GameEngine(Size fieldSize, DifficultyLevel difficulty = DifficultyLevel.Normal, int? randomSeed = null)
    {
        if (fieldSize.Width <= 0 || fieldSize.Height <= 0)
            throw new ArgumentOutOfRangeException(nameof(fieldSize), "Oyun alanı boyutu sıfırdan büyük olmalıdır.");

        FieldSize = fieldSize;
        _random = randomSeed.HasValue ? new Random(randomSeed.Value) : new Random();
        Background = new Background(fieldSize);
        Difficulty = difficulty;
        _settings = DifficultySettings.For(difficulty);
        Bee = CreateBee();
        Reset(difficulty);
    }

    // ----- Olaylar -----
    public event EventHandler? ScoreChanged;
    public event EventHandler? LevelChanged;
    public event EventHandler? StateChanged;
    public event EventHandler? Flapped;

    // ----- Durum bilgileri (özellikler) -----
    public Size FieldSize { get; }
    public Background Background { get; }
    public Bee Bee { get; private set; }
    public IReadOnlyList<PillarPair> Pillars => _pillars;
    public GameState State { get; private set; }
    public DifficultyLevel Difficulty { get; private set; }
    public int Score { get; private set; }
    public int Level => 1 + Score / ScorePerLevel;

    /// <summary>Engellerin anlık yatay hızı (piksel / saniye).</summary>
    public float Speed { get; private set; }

    /// <summary>Oyunun başlangıcından bu yana geçen oynama süresi (saniye).</summary>
    public float ElapsedSeconds { get; private set; }

    public float GroundY => Background.GroundY;

    /// <summary>Yeni bir oyun hazırlar: skor sıfırlanır, arı ve engeller başlangıç konumuna gelir.</summary>
    public void Reset(DifficultyLevel difficulty)
    {
        Difficulty = difficulty;
        _settings = DifficultySettings.For(difficulty);
        Score = 0;
        ElapsedSeconds = 0;
        Speed = _settings.BaseSpeed;
        Bee = CreateBee();

        _pillars.Clear();
        float startX = FieldSize.Width + 120f;
        float? previousGapTop = null;
        for (int i = 0; i < PillarCount; i++)
        {
            float gapTop = RandomGapTop(previousGapTop);
            _pillars.Add(new PillarPair(startX + i * PillarSpacing, gapTop, _settings.GapHeight, GroundY));
            previousGapTop = gapTop;
        }

        ScoreChanged?.Invoke(this, EventArgs.Empty);
        LevelChanged?.Invoke(this, EventArgs.Empty);
        ChangeState(GameState.Ready);
    }

    /// <summary>
    /// Oyuncunun "uç" komutu. Hazır durumdaysa oyunu başlatır,
    /// oyun sürüyorsa arıyı yukarı zıplatır.
    /// </summary>
    public void Flap()
    {
        switch (State)
        {
            case GameState.Ready:
                ChangeState(GameState.Running);
                Bee.Flap();
                Flapped?.Invoke(this, EventArgs.Empty);
                break;
            case GameState.Running:
                Bee.Flap();
                Flapped?.Invoke(this, EventArgs.Empty);
                break;
        }
    }

    /// <summary>Oyunu duraklatır veya kaldığı yerden devam ettirir.</summary>
    public void TogglePause()
    {
        if (State == GameState.Running)
            ChangeState(GameState.Paused);
        else if (State == GameState.Paused)
            ChangeState(GameState.Running);
    }

    /// <summary>Oyun sürüyorsa duraklatır (örneğin pencere odağı kaybettiğinde).</summary>
    public void Pause()
    {
        if (State == GameState.Running)
            ChangeState(GameState.Paused);
    }

    /// <summary>Oyun döngüsünün tek adımı. Zamanlayıcı her tetiklendiğinde çağrılır.</summary>
    public void Update(float deltaTime)
    {
        // Çok uzun duraksamalarda (pencere taşıma vb.) nesnelerin "ışınlanmasını" önle.
        deltaTime = Math.Clamp(deltaTime, 0f, 0.05f);

        switch (State)
        {
            case GameState.Ready:
                Background.Scroll(deltaTime, _settings.BaseSpeed);
                Bee.Hover(deltaTime);
                break;

            case GameState.Running:
                UpdateRunning(deltaTime);
                break;
        }
    }

    private void UpdateRunning(float deltaTime)
    {
        ElapsedSeconds += deltaTime;
        Background.Scroll(deltaTime, Speed);

        Bee.Update(deltaTime);
        Bee.ClampToCeiling();

        foreach (PillarPair pillar in _pillars)
        {
            pillar.Speed = Speed;
            pillar.Update(deltaTime);

            if (pillar.TryMarkPassed(Bee.X))
                AddPoint();
        }

        RecycleOffScreenPillars();

        if (HasCollision())
        {
            if (Bee.Bounds.Bottom >= GroundY)
                Bee.LandOn(GroundY);
            ChangeState(GameState.GameOver);
        }
    }

    /// <summary>Ekranın solundan çıkan engelleri en sağdaki engelin arkasına taşır.</summary>
    private void RecycleOffScreenPillars()
    {
        foreach (PillarPair pillar in _pillars)
        {
            if (!pillar.IsOffScreen) continue;

            PillarPair rightMost = _pillars.MaxBy(p => p.X)!;
            pillar.Reposition(rightMost.X + PillarSpacing, RandomGapTop(rightMost.GapTop), _settings.GapHeight);
        }
    }

    private bool HasCollision()
    {
        if (Bee.HitBox.Bottom >= GroundY)
            return true;

        RectangleF hitBox = Bee.HitBox;
        return _pillars.Any(p => p.CollidesWith(hitBox));
    }

    private void AddPoint()
    {
        int previousLevel = Level;
        Score++;
        ScoreChanged?.Invoke(this, EventArgs.Empty);

        if (Level != previousLevel)
        {
            // Seviye atlandıkça hız artar (üst sınırı aşmadan).
            Speed = Math.Min(_settings.BaseSpeed + (Level - 1) * _settings.SpeedIncreasePerLevel, _settings.MaxSpeed);
            LevelChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Yeni bir engel için rastgele boşluk konumu üretir. Bir önceki engel verilirse
    /// yeni boşluk ondan en fazla <see cref="MaxGapShift"/> kadar uzakta olur.
    /// </summary>
    private float RandomGapTop(float? previousGapTop = null)
    {
        float min = GapMargin;
        float max = Math.Max(min + 1, GroundY - _settings.GapHeight - GapMargin);

        if (previousGapTop is float previous)
        {
            min = Math.Max(min, previous - MaxGapShift);
            max = Math.Min(max, previous + MaxGapShift);
        }

        return min + (float)_random.NextDouble() * (max - min);
    }

    private Bee CreateBee() => new(FieldSize.Width * 0.25f, FieldSize.Height * 0.4f);

    private void ChangeState(GameState newState)
    {
        if (State == newState && newState != GameState.Ready) return;
        State = newState;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }
}
