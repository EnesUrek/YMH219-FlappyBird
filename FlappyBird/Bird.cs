namespace FlappyBird;

/// <summary>
/// Oyuncunun kontrol ettiği kuş. Konum, hız ve yer çekimi bilgisini tutar.
/// </summary>
public class Bird
{
    public const float Width = 34f;
    public const float Height = 26f;

    private const float Gravity = 0.55f;      // Her karede hıza eklenen yer çekimi
    private const float FlapPower = -8.5f;    // Zıplama anındaki yukarı hız
    private const float MaxFallSpeed = 11f;

    public float X { get; }
    public float Y { get; private set; }
    public float Velocity { get; private set; }

    private readonly float _startY;

    public Bird(float x, float startY)
    {
        X = x;
        _startY = startY;
        Reset();
    }

    public RectangleF Bounds => new RectangleF(X, Y, Width, Height);

    /// <summary>Kuşu yukarı doğru iter.</summary>
    public void Flap()
    {
        Velocity = FlapPower;
    }

    /// <summary>Yer çekimini uygular ve konumu günceller.</summary>
    public void Update()
    {
        Velocity = Math.Min(Velocity + Gravity, MaxFallSpeed);
        Y += Velocity;
        if (Y < 0)
        {
            Y = 0;
            Velocity = 0;
        }
    }

    public void Reset()
    {
        Y = _startY;
        Velocity = 0;
    }
}
