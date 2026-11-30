using Timer = System.Windows.Forms.Timer;

namespace FlappyBird;

/// <summary>
/// Oyun penceresi: Timer ile oyun döngüsünü çalıştırır, klavye olaylarını
/// Game sınıfına iletir ve oyunu çizer.
/// </summary>
public class MainForm : Form
{
    private readonly Game _game = new();
    private readonly Timer _gameTimer = new() { Interval = 20 };   // ~50 FPS

    private GameCanvas canvas;
    private Label lblScore;
    private Label lblInfo;
    private NoFocusButton btnNewGame;

    private readonly Font _bigFont = new("Segoe UI", 28F, FontStyle.Bold);
    private readonly Font _mediumFont = new("Segoe UI", 13F, FontStyle.Bold);

    public MainForm()
    {
        BuildUi();

        KeyPreview = true;
        PreviewKeyDown += MainForm_PreviewKeyDown;
        KeyDown += MainForm_KeyDown;

        _game.ScoreChanged += (s, e) => UpdateLabels();
        _game.GameOverOccurred += (s, e) => UpdateLabels();

        _gameTimer.Tick += GameTimer_Tick;
        _gameTimer.Start();
        UpdateLabels();
    }

    private void BuildUi()
    {
        Text = "Flappy Bird - YMH219";
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(Game.AreaWidth, Game.AreaHeight + 50);
        Font = new Font("Segoe UI", 10F);

        var topPanel = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(40, 44, 52) };
        lblScore = new Label
        {
            Location = new Point(8, 4),
            Size = new Size(260, 22),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };
        lblInfo = new Label
        {
            Location = new Point(8, 26),
            Size = new Size(270, 20),
            ForeColor = Color.Gainsboro
        };
        btnNewGame = new NoFocusButton
        {
            Text = "Yeni Oyun",
            Location = new Point(Game.AreaWidth - 108, 9),
            Size = new Size(100, 32),
            BackColor = Color.WhiteSmoke
        };
        btnNewGame.Click += (s, e) => StartNewGame();
        topPanel.Controls.AddRange(new Control[] { lblScore, lblInfo, btnNewGame });

        canvas = new GameCanvas { Dock = DockStyle.Fill, BackColor = Color.SkyBlue };
        canvas.Paint += Canvas_Paint;

        Controls.Add(canvas);
        Controls.Add(topPanel);
    }

    // ---------------- Klavye olayları ----------------

    private void MainForm_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
    {
        // Yön ve Enter tuşları normalde "dialog tuşu" sayılır; oyunda kullanabilmek için
        // bunları normal giriş tuşu olarak işaretliyoruz.
        if (e.KeyCode is Keys.Up or Keys.Enter)
        {
            e.IsInputKey = true;
        }
    }

    private void MainForm_KeyDown(object sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Space:
            case Keys.Up:
            case Keys.W:
                _game.Flap();
                e.Handled = true;
                e.SuppressKeyPress = true;
                break;
            case Keys.Enter:
            case Keys.R:
                if (_game.State == GameState.GameOver)
                {
                    StartNewGame();
                }
                e.Handled = true;
                break;
        }
    }

    private void StartNewGame()
    {
        _game.Reset();
        UpdateLabels();
        canvas.Invalidate();
    }

    // ---------------- Oyun döngüsü ----------------

    private void GameTimer_Tick(object sender, EventArgs e)
    {
        _game.Update();
        canvas.Invalidate();
    }

    private void UpdateLabels()
    {
        lblScore.Text = $"Skor: {_game.Score}    En Yüksek: {_game.HighScore}";
        string state = _game.State switch
        {
            GameState.Ready => "Hazır",
            GameState.Running => "Oynanıyor",
            _ => "Oyun Bitti"
        };
        lblInfo.Text = $"Seviye: {_game.Level}   Hız: {_game.Speed:0.0}   Durum: {state}";
    }

    // ---------------- Çizim ----------------

    private void Canvas_Paint(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        // Engeller
        using (var pipeBrush = new SolidBrush(Color.FromArgb(76, 175, 80)))
        using (var pipeBorder = new Pen(Color.FromArgb(46, 125, 50), 3))
        {
            foreach (var pipe in _game.Pipes)
            {
                g.FillRectangle(pipeBrush, pipe.TopRect);
                g.DrawRectangle(pipeBorder, pipe.TopRect.X, pipe.TopRect.Y, pipe.TopRect.Width, pipe.TopRect.Height);
                g.FillRectangle(pipeBrush, pipe.BottomRect);
                g.DrawRectangle(pipeBorder, pipe.BottomRect.X, pipe.BottomRect.Y, pipe.BottomRect.Width, pipe.BottomRect.Height);
            }
        }

        // Zemin
        g.FillRectangle(Brushes.Peru, 0, Game.PlayHeight, Game.AreaWidth, Game.GroundHeight);
        g.FillRectangle(Brushes.OliveDrab, 0, Game.PlayHeight, Game.AreaWidth, 12);

        // Kuş
        RectangleF b = _game.Bird.Bounds;
        g.FillEllipse(Brushes.Gold, b);
        g.DrawEllipse(Pens.DarkOrange, b);
        g.FillEllipse(Brushes.White, b.X + 20, b.Y + 5, 9, 9);
        g.FillEllipse(Brushes.Black, b.X + 24, b.Y + 8, 4, 4);
        g.FillPolygon(Brushes.OrangeRed, new[]
        {
            new PointF(b.Right - 2, b.Y + 12),
            new PointF(b.Right + 9, b.Y + 15),
            new PointF(b.Right - 2, b.Y + 19)
        });

        // Skor (oyun alanında büyük)
        DrawCenteredText(g, _game.Score.ToString(), _bigFont, 30);

        if (_game.State == GameState.Ready)
        {
            DrawCenteredText(g, "Başlamak için BOŞLUK / ↑", _mediumFont, 220);
        }
        else if (_game.State == GameState.GameOver)
        {
            using var overlay = new SolidBrush(Color.FromArgb(140, 0, 0, 0));
            g.FillRectangle(overlay, 0, 0, Game.AreaWidth, Game.AreaHeight);
            DrawCenteredText(g, "GAME OVER", _bigFont, 200);
            DrawCenteredText(g, $"Skor: {_game.Score}   En Yüksek: {_game.HighScore}", _mediumFont, 260);
            DrawCenteredText(g, "Yeniden başlamak için ENTER / R", _mediumFont, 300);
        }
    }

    private static void DrawCenteredText(Graphics g, string text, Font font, float y)
    {
        SizeF size = g.MeasureString(text, font);
        float x = (Game.AreaWidth - size.Width) / 2f;
        g.DrawString(text, font, Brushes.Black, x + 2, y + 2);   // gölge
        g.DrawString(text, font, Brushes.White, x, y);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _gameTimer.Stop();
        _gameTimer.Dispose();
        _bigFont.Dispose();
        _mediumFont.Dispose();
        base.OnFormClosed(e);
    }
}
