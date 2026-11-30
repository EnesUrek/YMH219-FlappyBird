namespace FlappyBird;

/// <summary>
/// En yüksek skoru uygulama klasöründeki bir metin dosyasında saklar.
/// </summary>
public class HighScoreStore
{
    private readonly string _filePath;

    public HighScoreStore(string fileName = "highscore.txt")
    {
        _filePath = Path.Combine(AppContext.BaseDirectory, fileName);
    }

    public int Load()
    {
        try
        {
            if (File.Exists(_filePath) && int.TryParse(File.ReadAllText(_filePath).Trim(), out int score))
            {
                return score;
            }
        }
        catch (IOException)
        {
            // Dosya okunamazsa en yüksek skor 0 kabul edilir.
        }
        return 0;
    }

    public void Save(int score)
    {
        try
        {
            File.WriteAllText(_filePath, score.ToString());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Kaydetme hatası oyunu durdurmamalı.
        }
    }
}
