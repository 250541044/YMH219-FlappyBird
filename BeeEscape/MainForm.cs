using System.Diagnostics;
using BeeEscape.Game;

namespace BeeEscape;

/// <summary>
/// Ana oyun penceresi. Klavye/fare olaylarını oyun motoruna iletir,
/// zamanlayıcı ile oyun döngüsünü çalıştırır ve bilgi alanlarını günceller.
/// </summary>
public partial class MainForm : Form
{
    private readonly GameEngine _engine;
    private readonly GameRenderer _renderer = new();
    private readonly Stopwatch _clock = new();
    private TimeSpan _lastTick;

    // Tuş basılı tutulduğunda Windows'un ürettiği tekrar eden KeyDown olaylarını yok saymak için.
    private bool _flapKeyHeld;

    public MainForm()
    {
        InitializeComponent();

        cmbDifficulty.DataSource = Enum.GetValues<DifficultyLevel>();
        cmbDifficulty.SelectedItem = DifficultyLevel.Normal;

        _engine = new GameEngine(gameCanvas.ClientSize, DifficultyLevel.Normal);
        _engine.ScoreChanged += (_, _) => UpdateHud();
        _engine.LevelChanged += (_, _) => UpdateHud();
        _engine.StateChanged += Engine_StateChanged;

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
        // Pencere arka plana geçerse oyun otomatik duraklatılır.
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

    private void StartNewGame()
    {
        _engine.Reset(SelectedDifficulty);
        gameCanvas.Invalidate();
    }

    // ---------------------------------------------------------------
    // Arayüz güncellemeleri
    // ---------------------------------------------------------------

    private void Engine_StateChanged(object? sender, EventArgs e)
    {
        btnPause.Text = _engine.State == GameState.Paused ? "Devam Et" : "Duraklat";
        btnPause.Enabled = _engine.State is GameState.Running or GameState.Paused;
        UpdateStatus();
    }

    private void UpdateHud()
    {
        lblScore.Text = $"Skor: {_engine.Score}";
        lblLevel.Text = $"Seviye: {_engine.Level}";
        lblSpeed.Text = $"Hız: {_engine.Speed:0}";
    }

    private void UpdateStatus()
    {
        lblStatus.Text = _engine.State switch
        {
            GameState.Ready => $"Hazır ({_engine.Difficulty}) — başlamak için SPACE / ↑ tuşuna basın",
            GameState.Running => "Oyun devam ediyor — SPACE / ↑: uç, P: duraklat",
            GameState.Paused => "Duraklatıldı — devam etmek için P",
            GameState.GameOver => $"Game Over! Skor: {_engine.Score} — yeni oyun için ENTER",
            _ => string.Empty
        };
    }

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        gameTimer.Stop();
        _renderer.Dispose();
    }
}
