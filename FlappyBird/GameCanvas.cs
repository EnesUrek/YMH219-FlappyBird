namespace FlappyBird;

/// <summary>
/// Titremeyi önlemek için çift tamponlu (DoubleBuffered) çizim alanı.
/// </summary>
public class GameCanvas : Panel
{
    public GameCanvas()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer, true);
    }
}

/// <summary>
/// Fare ile tıklanabilen ama klavye odağını almayan buton.
/// Böylece Boşluk tuşu butonu değil, kuşu kontrol eder.
/// </summary>
public class NoFocusButton : Button
{
    public NoFocusButton()
    {
        SetStyle(ControlStyles.Selectable, false);
        TabStop = false;
    }
}
