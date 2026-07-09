using FlappyBird.Core;

namespace FlappyBird.Tests;

public class GameCoreTests
{
    private static (GameCore Game, string HighScoreFile) CreateGame(GameConfig? config = null)
    {
        string highScoreFile = Path.Combine(
            Path.GetTempPath(),
            $"flappybird-test-{Guid.NewGuid()}.txt"
        );
        var store = new HighScoreStore(highScoreFile);
        var game = new GameCore(config ?? new GameConfig(), store, new Random(1));
        return (game, highScoreFile);
    }

    [Fact]
    public void InitialPhase_IsMenu()
    {
        var (game, _) = CreateGame();

        Assert.Equal(GamePhase.Menu, game.Phase);
    }

    [Fact]
    public void PressJump_FromMenu_StartsPlayingAndBirdJumps()
    {
        var (game, _) = CreateGame();

        game.PressJump();

        Assert.Equal(GamePhase.Playing, game.Phase);
        Assert.True(game.Bird.VelocityY < 0f);
    }

    [Fact]
    public void Update_WhileInMenu_DoesNotMoveBird()
    {
        var (game, _) = CreateGame();
        float startY = game.Bird.Y;

        game.Update(1f);

        Assert.Equal(startY, game.Bird.Y);
    }

    [Fact]
    public void BirdFallingToFloor_EndsGameAndPersistsHighScore()
    {
        string highScoreFile = Path.Combine(
            Path.GetTempPath(),
            $"flappybird-test-{Guid.NewGuid()}.txt"
        );
        var store = new HighScoreStore(highScoreFile);
        var config = new GameConfig(PipeSpawnInterval: 1000f); // effectively disable pipe spawning
        var game = new GameCore(config, store, new Random(1));
        game.PressJump();

        for (int i = 0; i < 200 && game.Phase == GamePhase.Playing; i++)
        {
            game.Update(0.1f);
        }

        Assert.Equal(GamePhase.GameOver, game.Phase);
        Assert.Equal(game.Score, store.Load());
    }

    [Fact]
    public void PressJump_FromGameOver_ResetsToPlaying()
    {
        var config = new GameConfig(PipeSpawnInterval: 1000f);
        var (game, _) = CreateGame(config);
        game.PressJump();
        for (int i = 0; i < 200 && game.Phase == GamePhase.Playing; i++)
        {
            game.Update(0.1f);
        }
        Assert.Equal(GamePhase.GameOver, game.Phase);

        game.PressJump();

        Assert.Equal(GamePhase.Playing, game.Phase);
        Assert.Equal(0, game.Score);
        Assert.Empty(game.Pipes);
    }

    [Fact]
    public void Score_IncrementsOncePipeScrollsPastBird()
    {
        // A huge gap keeps the bird from ever colliding, isolating the scoring behavior.
        var config = new GameConfig(
            PipeSpawnInterval: 0.01f,
            PipeGapHeight: 5000f,
            PipeSpeed: 1000f
        );
        var (game, _) = CreateGame(config);
        game.PressJump();

        for (int i = 0; i < 50; i++)
        {
            game.Update(0.02f);
        }

        Assert.True(game.Score >= 1);
    }

    [Fact]
    public void SelectNextBirdColor_WrapsAroundAtTheEnd()
    {
        var (game, _) = CreateGame();

        for (int i = 0; i < GameCore.BirdColorCount; i++)
        {
            game.SelectNextBirdColor();
        }

        Assert.Equal(0, game.BirdColorIndex);
    }

    [Fact]
    public void SelectPreviousBirdColor_WrapsAroundAtTheStart()
    {
        var (game, _) = CreateGame();

        game.SelectPreviousBirdColor();

        Assert.Equal(GameCore.BirdColorCount - 1, game.BirdColorIndex);
    }

    [Fact]
    public void SelectBirdColor_HasNoEffect_OncePlaying()
    {
        var (game, _) = CreateGame();
        game.PressJump();
        int colorBeforeAttempt = game.BirdColorIndex;

        game.SelectNextBirdColor();

        Assert.Equal(colorBeforeAttempt, game.BirdColorIndex);
    }
}
