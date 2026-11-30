namespace FlappyBird;

public enum GameState
{
    Ready,      // Başlamayı bekliyor
    Running,    // Oynanıyor
    GameOver    // Çarpışma oldu
}

/// <summary>
/// Oyunun tüm durumunu (kuş, engeller, skor, hız, seviye) yöneten sınıf.
/// Form yalnızca bu sınıfın metotlarını çağırır ve sonucu çizer.
/// </summary>
public class Game
{
    public const int AreaWidth = 400;
    public const int AreaHeight = 600;
    public const int GroundHeight = 70;
    public const int PlayHeight = AreaHeight - GroundHeight;

    private const int PipeCount = 3;
    private const float PipeSpacing = 230f;
    private const float BaseSpeed = 3f;
    private const float MaxSpeed = 8f;
    private const int PointsPerLevel = 5;

    private readonly Random _random = new();
    private readonly HighScoreStore _highScoreStore = new();
    private readonly List<Pipe> _pipes = new();

    public Bird Bird { get; }
    public IReadOnlyList<Pipe> Pipes => _pipes;
    public GameState State { get; private set; }
    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public int Level => 1 + Score / PointsPerLevel;
    public float Speed => Math.Min(BaseSpeed + (Level - 1) * 0.5f, MaxSpeed);

    public event EventHandler ScoreChanged;
    public event EventHandler GameOverOccurred;

    public Game()
    {
        Bird = new Bird(80, PlayHeight / 2f - Bird.Height / 2f);
        for (int i = 0; i < PipeCount; i++)
        {
            _pipes.Add(new Pipe(0, 0, PlayHeight));
        }
        HighScore = _highScoreStore.Load();
        Reset();
    }

    /// <summary>Oyunu başlangıç durumuna döndürür (Yeni Oyun).</summary>
    public void Reset()
    {
        Score = 0;
        Bird.Reset();
        for (int i = 0; i < _pipes.Count; i++)
        {
            _pipes[i].Reposition(AreaWidth + 100 + i * PipeSpacing, RandomGapY());
        }
        State = GameState.Ready;
        ScoreChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Kullanıcı zıplama tuşuna bastığında çağrılır.</summary>
    public void Flap()
    {
        if (State == GameState.Ready)
        {
            State = GameState.Running;
        }
        if (State == GameState.Running)
        {
            Bird.Flap();
        }
    }

    /// <summary>Timer tarafından her karede çağrılan oyun döngüsü adımı.</summary>
    public void Update()
    {
        if (State != GameState.Running) return;

        Bird.Update();

        float rightMost = _pipes.Max(p => p.X);
        foreach (var pipe in _pipes)
        {
            pipe.Move(Speed);

            // Skor: kuş engelin sağ kenarını geçtiğinde
            if (!pipe.Passed && pipe.X + Pipe.Width < Bird.X)
            {
                pipe.Passed = true;
                Score++;
                ScoreChanged?.Invoke(this, EventArgs.Empty);
            }

            // Ekran dışına çıkan engel en sağdakinin arkasına taşınır
            if (pipe.IsOffScreen)
            {
                pipe.Reposition(rightMost + PipeSpacing, RandomGapY());
                rightMost = pipe.X;
            }

            if (pipe.CollidesWith(Bird.Bounds))
            {
                EndGame();
                return;
            }
        }

        // Zemine çarpma kontrolü
        if (Bird.Bounds.Bottom >= PlayHeight)
        {
            EndGame();
        }
    }

    private void EndGame()
    {
        State = GameState.GameOver;
        if (Score > HighScore)
        {
            HighScore = Score;
            _highScoreStore.Save(HighScore);
        }
        GameOverOccurred?.Invoke(this, EventArgs.Empty);
    }

    private float RandomGapY()
    {
        const int margin = 60;
        return _random.Next(margin, (int)(PlayHeight - Pipe.GapHeight - margin));
    }
}
