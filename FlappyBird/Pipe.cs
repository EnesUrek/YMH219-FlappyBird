namespace FlappyBird;

/// <summary>
/// Üst ve alt borudan oluşan bir engel çifti. Arada kuşun geçeceği boşluk vardır.
/// </summary>
public class Pipe
{
    public const float Width = 64f;
    public const float GapHeight = 160f;

    public float X { get; private set; }
    public float GapY { get; private set; }     // Boşluğun üst kenarı
    public bool Passed { get; set; }            // Kuş bu engeli geçti mi (skor için)

    private readonly float _areaHeight;          // Zemin hariç oyun alanı yüksekliği

    public Pipe(float x, float gapY, float areaHeight)
    {
        _areaHeight = areaHeight;
        Reposition(x, gapY);
    }

    public RectangleF TopRect => new RectangleF(X, 0, Width, GapY);
    public RectangleF BottomRect => new RectangleF(X, GapY + GapHeight, Width, _areaHeight - (GapY + GapHeight));

    public bool IsOffScreen => X + Width < 0;

    public void Move(float speed)
    {
        X -= speed;
    }

    /// <summary>Ekran dışına çıkan engeli sağa, yeni bir boşluk yüksekliğiyle taşır.</summary>
    public void Reposition(float x, float gapY)
    {
        X = x;
        GapY = gapY;
        Passed = false;
    }

    public bool CollidesWith(RectangleF rect)
    {
        return rect.IntersectsWith(TopRect) || rect.IntersectsWith(BottomRect);
    }
}
