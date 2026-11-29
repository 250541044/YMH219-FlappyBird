using System.Diagnostics;
using BeeEscape.Game;
using BeeEscape.Services;

namespace BeeEscape;

/// <summary>
/// Ana oyun penceresi. Klavye/fare olaylarını oyun motoruna iletir,
/// zamanlayıcı ile oyun döngüsünü çalıştırır ve bilgi alanlarını günceller.
/// </summary>
public partial class MainForm : Form
{
    private readonly GameEngine _engine;
    private readonly GameRenderer _renderer = new();
    private readonly HighScoreRepository _highScores = new();
    private readonly SoundEffects _sounds = new();
    private readonly AutoPilot _autoPilot = new();
    private readonly Stopwatch _clock = new();
    private TimeSpan _lastTick;

    // Tuş basılı tutulduğunda Windows'un ürettiği tekrar eden KeyDown olaylarını yok saymak için.
    private bool _flapKeyHeld;

    // Bu oyun sırasında demo modu hiç açıldıysa skor rekor sayılmaz.
    private bool _demoUsedThisRun;

    public MainForm()
    {
        InitializeComponent();

        cmbDifficulty.DataSource = Enum.GetValues<DifficultyLevel>();
        cmbDifficulty.SelectedItem = DifficultyLevel.Normal;

        _highScores.Load();

        _engine = new GameEngine(gameCanvas.ClientSize, DifficultyLevel.Normal);
        _engine.ScoreChanged += Engine_ScoreChanged;
        _engine.LevelChanged += (_, _) => UpdateHud();
        _engine.StateChanged += Engine_StateChanged;
        _engine.Flapped += (_, _) => _sounds.PlayFlap();

        UpdateHud();
        Engine_StateChanged(this, EventArgs.Empty);
    }

    private DifficultyLevel SelectedDifficulty =>
        cmbDifficulty.SelectedItem is DifficultyLevel level ? level : DifficultyLevel.Normal;

    // ---------------------------------------------------------------
    // Oyun döngüsü
    // ---------------------------------------------------------------

    private void MainForm_Shown(object? sender, EventArgs e)
    {
        _clock.Start();
        _lastTick = _clock.Elapsed;
        gameTimer.Start();
        gameCanvas.Focus();
    }

    private void gameTimer_Tick(object? sender, EventArgs e)
    {
        TimeSpan now = _clock.Elapsed;
        float deltaTime = (float)(now - _lastTick).TotalSeconds;
        _lastTick = now;

        _autoPilot.Update(_engine, deltaTime);
        _engine.Update(deltaTime);
        gameCanvas.Invalidate();
    }

    private void gameCanvas_Paint(object? sender, PaintEventArgs e)
    {
        _renderer.Render(e.Graphics, _engine);
    }

    // ---------------------------------------------------------------
    // Klavye ve fare olayları
    // ---------------------------------------------------------------

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Space:
            case Keys.Up:
            case Keys.W:
                if (!_flapKeyHeld)
                {
                    _flapKeyHeld = true;
                    _engine.Flap();
                }
                break;

            case Keys.Enter:
            case Keys.R:
                StartNewGame();
                break;

            case Keys.P:
            case Keys.Escape:
                _engine.TogglePause();
                break;

            case Keys.M:
                chkSound.Checked = !chkSound.Checked;
                break;

            case Keys.D:
                ToggleDemoMode();
                break;

            default:
                return;
        }

        e.Handled = true;
        e.SuppressKeyPress = true;
    }

    private void MainForm_KeyUp(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Space or Keys.Up or Keys.W)
        {
            _flapKeyHeld = false;
            e.Handled = true;
        }
    }

    private void gameCanvas_MouseDown(object? sender, MouseEventArgs e)
    {
        gameCanvas.Focus();
        if (e.Button == MouseButtons.Left)
            _engine.Flap();
    }

    private void MainForm_Deactivate(object? sender, EventArgs e)
    {
        // Pencere arka plana geçerse oyun otomatik duraklatılır (demo modu hariç).
        if (!_autoPilot.IsEnabled)
            _engine.Pause();
        _flapKeyHeld = false;
    }

    // ---------------------------------------------------------------
    // Butonlar ve ayarlar
    // ---------------------------------------------------------------

    private void btnNewGame_Click(object? sender, EventArgs e)
    {
        StartNewGame();
        gameCanvas.Focus();
    }

    private void btnPause_Click(object? sender, EventArgs e)
    {
        _engine.TogglePause();
        gameCanvas.Focus();
    }

    private void cmbDifficulty_SelectionChangeCommitted(object? sender, EventArgs e)
    {
        StartNewGame();
        gameCanvas.Focus();
    }

    private void chkSound_CheckedChanged(object? sender, EventArgs e)
    {
        _sounds.IsEnabled = chkSound.Checked;
        gameCanvas.Focus();
    }

    private void StartNewGame()
    {
        _renderer.IsNewRecord = false;
        _demoUsedThisRun = _autoPilot.IsEnabled;
        _engine.Reset(SelectedDifficulty);
        gameCanvas.Invalidate();
    }

    private void ToggleDemoMode()
    {
        _autoPilot.IsEnabled = !_autoPilot.IsEnabled;
        _renderer.IsDemoMode = _autoPilot.IsEnabled;
        _demoUsedThisRun |= _autoPilot.IsEnabled;
        // Oyun bitmişken demo açılırsa yeni oyun otomatik başlar.
        if (_autoPilot.IsEnabled && _engine.State == GameState.GameOver)
            StartNewGame();
        UpdateStatus();
    }

    // ---------------------------------------------------------------
    // Oyun motoru olayları
    // ---------------------------------------------------------------

    private void Engine_ScoreChanged(object? sender, EventArgs e)
    {
        if (_engine.Score > 0)
            _sounds.PlayScore();
        UpdateHud();
    }

    private void Engine_StateChanged(object? sender, EventArgs e)
    {
        if (_engine.State == GameState.GameOver)
            OnGameOver();

        btnPause.Text = _engine.State == GameState.Paused ? "Devam Et" : "Duraklat";
        btnPause.Enabled = _engine.State is GameState.Running or GameState.Paused;
        UpdateHud();
        UpdateStatus();
    }

    private void OnGameOver()
    {
        _sounds.PlayHit();

        // Demo modunda elde edilen skorlar rekor tablosuna yazılmaz.
        _renderer.IsNewRecord = !_demoUsedThisRun && _highScores.TrySubmit(_engine.Difficulty, _engine.Score);
        _renderer.HighScore = _highScores.GetHighScore(_engine.Difficulty);
    }

    // ---------------------------------------------------------------
    // Arayüz güncellemeleri
    // ---------------------------------------------------------------

    private void UpdateHud()
    {
        int highScore = _highScores.GetHighScore(_engine.Difficulty);
        _renderer.HighScore = highScore;

        lblScore.Text = $"Skor: {_engine.Score}";
        lblHighScore.Text = $"En Yüksek: {highScore}";
        lblLevel.Text = $"Seviye: {_engine.Level}";
        lblSpeed.Text = $"Hız: {_engine.Speed:0}";
    }

    private void UpdateStatus()
    {
        if (_highScores.LastError is { } error)
        {
            lblStatus.Text = error;
            return;
        }

        string demo = _autoPilot.IsEnabled ? " [DEMO]" : string.Empty;
        lblStatus.Text = _engine.State switch
        {
            GameState.Ready => $"Hazır ({_engine.Difficulty}) — başlamak için SPACE / ↑ tuşuna basın{demo}",
            GameState.Running => $"Oyun devam ediyor — SPACE / ↑: uç, P: duraklat{demo}",
            GameState.Paused => "Duraklatıldı — devam etmek için P",
            GameState.GameOver => _renderer.IsNewRecord
                ? $"Game Over! Yeni rekor: {_engine.Score} — yeni oyun için ENTER"
                : $"Game Over! Skor: {_engine.Score} — yeni oyun için ENTER{demo}",
            _ => string.Empty
        };
    }

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        gameTimer.Stop();
        _renderer.Dispose();
        _sounds.Dispose();
    }
}
