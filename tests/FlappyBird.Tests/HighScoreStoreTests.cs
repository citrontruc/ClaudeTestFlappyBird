using FlappyBird.Core;

namespace FlappyBird.Tests;

public class HighScoreStoreTests
{
    private static string TempPath() =>
        Path.Combine(Path.GetTempPath(), $"flappybird-hs-{Guid.NewGuid()}.txt");

    [Fact]
    public void Load_ReturnsZero_WhenFileDoesNotExist()
    {
        var store = new HighScoreStore(TempPath());

        Assert.Equal(0, store.Load());
    }

    [Fact]
    public void SaveThenLoad_RoundTripsTheValue()
    {
        string path = TempPath();
        var store = new HighScoreStore(path);

        store.Save(42);

        Assert.Equal(42, store.Load());
        File.Delete(path);
    }

    [Fact]
    public void Save_CreatesMissingDirectory()
    {
        string path = Path.Combine(
            Path.GetTempPath(),
            $"flappybird-hs-dir-{Guid.NewGuid()}",
            "highscore.txt"
        );
        var store = new HighScoreStore(path);

        store.Save(7);

        Assert.Equal(7, store.Load());
        Directory.Delete(Path.GetDirectoryName(path)!, recursive: true);
    }
}
