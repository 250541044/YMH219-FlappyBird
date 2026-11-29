namespace BeeEscape;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlTop = new Panel();
        lblScore = new Label();
        lblHighScore = new Label();
        lblLevel = new Label();
        lblSpeed = new Label();
        cmbDifficulty = new ComboBox();
        chkSound = new CheckBox();
        btnNewGame = new Button();
        btnPause = new Button();
        gameCanvas = new BeeEscape.Controls.GameCanvas();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        gameTimer = new System.Windows.Forms.Timer(components);
        pnlTop.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // pnlTop
        //
        pnlTop.BackColor = Color.FromArgb(28, 24, 52);
        pnlTop.Controls.Add(lblScore);
        pnlTop.Controls.Add(lblHighScore);
        pnlTop.Controls.Add(lblLevel);
        pnlTop.Controls.Add(lblSpeed);
        pnlTop.Controls.Add(cmbDifficulty);
        pnlTop.Controls.Add(chkSound);
        pnlTop.Controls.Add(btnNewGame);
        pnlTop.Controls.Add(btnPause);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(480, 60);
        pnlTop.TabIndex = 0;
        //
        // lblScore
        //
        lblScore.AutoSize = true;
        lblScore.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblScore.ForeColor = Color.FromArgb(255, 222, 60);
        lblScore.Location = new Point(10, 8);
        lblScore.Name = "lblScore";
        lblScore.Size = new Size(55, 19);
        lblScore.TabIndex = 0;
        lblScore.Text = "Skor: 0";
        //
        // lblHighScore
        //
        lblHighScore.AutoSize = true;
        lblHighScore.ForeColor = Color.Gainsboro;
        lblHighScore.Location = new Point(10, 34);
        lblHighScore.Name = "lblHighScore";
        lblHighScore.Size = new Size(79, 15);
        lblHighScore.TabIndex = 1;
        lblHighScore.Text = "En Yüksek: 0";
        //
        // lblLevel
        //
        lblLevel.AutoSize = true;
        lblLevel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblLevel.ForeColor = Color.White;
        lblLevel.Location = new Point(110, 8);
        lblLevel.Name = "lblLevel";
        lblLevel.Size = new Size(64, 19);
        lblLevel.TabIndex = 2;
        lblLevel.Text = "Seviye: 1";
        //
        // lblSpeed
        //
        lblSpeed.AutoSize = true;
        lblSpeed.ForeColor = Color.Gainsboro;
        lblSpeed.Location = new Point(110, 34);
        lblSpeed.Name = "lblSpeed";
        lblSpeed.Size = new Size(48, 15);
        lblSpeed.TabIndex = 3;
        lblSpeed.Text = "Hız: 180";
        //
        // cmbDifficulty
        //
        cmbDifficulty.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDifficulty.FormattingEnabled = true;
        cmbDifficulty.Location = new Point(200, 6);
        cmbDifficulty.Name = "cmbDifficulty";
        cmbDifficulty.Size = new Size(78, 23);
        cmbDifficulty.TabIndex = 4;
        cmbDifficulty.TabStop = false;
        cmbDifficulty.SelectionChangeCommitted += cmbDifficulty_SelectionChangeCommitted;
        //
        // chkSound
        //
        chkSound.AutoSize = true;
        chkSound.Checked = true;
        chkSound.CheckState = CheckState.Checked;
        chkSound.ForeColor = Color.Gainsboro;
        chkSound.Location = new Point(200, 34);
        chkSound.Name = "chkSound";
        chkSound.Size = new Size(64, 19);
        chkSound.TabIndex = 7;
        chkSound.TabStop = false;
        chkSound.Text = "Ses (M)";
        chkSound.UseVisualStyleBackColor = true;
        chkSound.CheckedChanged += chkSound_CheckedChanged;
        //
        // btnNewGame
        //
        btnNewGame.BackColor = Color.FromArgb(255, 222, 60);
        btnNewGame.FlatStyle = FlatStyle.Flat;
        btnNewGame.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnNewGame.Location = new Point(286, 14);
        btnNewGame.Name = "btnNewGame";
        btnNewGame.Size = new Size(88, 32);
        btnNewGame.TabIndex = 5;
        btnNewGame.TabStop = false;
        btnNewGame.Text = "Yeni Oyun";
        btnNewGame.UseVisualStyleBackColor = false;
        btnNewGame.Click += btnNewGame_Click;
        //
        // btnPause
        //
        btnPause.BackColor = Color.FromArgb(150, 90, 210);
        btnPause.FlatStyle = FlatStyle.Flat;
        btnPause.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnPause.ForeColor = Color.White;
        btnPause.Location = new Point(380, 14);
        btnPause.Name = "btnPause";
        btnPause.Size = new Size(90, 32);
        btnPause.TabIndex = 6;
        btnPause.TabStop = false;
        btnPause.Text = "Duraklat";
        btnPause.UseVisualStyleBackColor = false;
        btnPause.Click += btnPause_Click;
        //
        // gameCanvas
        //
        gameCanvas.Location = new Point(0, 60);
        gameCanvas.Name = "gameCanvas";
        gameCanvas.Size = new Size(480, 640);
        gameCanvas.TabIndex = 1;
        gameCanvas.Paint += gameCanvas_Paint;
        gameCanvas.MouseDown += gameCanvas_MouseDown;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus });
        statusStrip.Location = new Point(0, 700);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(480, 22);
        statusStrip.SizingGrip = false;
        statusStrip.TabIndex = 2;
        //
        // lblStatus
        //
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(465, 17);
        lblStatus.Spring = true;
        lblStatus.Text = "Hazır";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // gameTimer
        //
        gameTimer.Interval = 15;
        gameTimer.Tick += gameTimer_Tick;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(480, 722);
        Controls.Add(gameCanvas);
        Controls.Add(statusStrip);
        Controls.Add(pnlTop);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        KeyPreview = true;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Arı Kaçışı";
        Deactivate += MainForm_Deactivate;
        FormClosed += MainForm_FormClosed;
        Shown += MainForm_Shown;
        KeyDown += MainForm_KeyDown;
        KeyUp += MainForm_KeyUp;
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlTop;
    private Label lblScore;
    private Label lblHighScore;
    private Label lblLevel;
    private Label lblSpeed;
    private ComboBox cmbDifficulty;
    private CheckBox chkSound;
    private Button btnNewGame;
    private Button btnPause;
    private BeeEscape.Controls.GameCanvas gameCanvas;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatus;
    private System.Windows.Forms.Timer gameTimer;
}
