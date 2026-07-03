namespace FlappyBird.Core;

/// <summary>Persists the high score as plain text at a given file path.</summary>
public sealed class HighScoreStore
{
    private readonly string _filePath;

    public HighScoreStore(string filePath) => _filePath = filePath;

    public static string DefaultFilePath() =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "FlappyBird",
            "highscore.txt"
        );

    public int Load()
    {
        if (!File.Exists(_filePath))
        {
            return 0;
        }

        string text = File.ReadAllText(_filePath).Trim();
        return int.TryParse(text, out int value) ? value : 0;
    }

    public void Save(int highScore)
    {
        string? directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(_filePath, highScore.ToString());
    }
}
