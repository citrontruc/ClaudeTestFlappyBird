namespace FlappyBird.Core;

/// <summary>
/// Pure gameplay engine: menu/playing/game-over state machine, bird physics, pipe spawning,
/// collision, and scoring. Has no dependency on Raylib so it can be unit tested directly.
/// </summary>
public sealed class GameCore
{
    /// <summary>Number of selectable bird colors (see Assets/Player/StyleBird1/Bird1-1..7.png).</summary>
    public const int BirdColorCount = 7;

    private readonly GameConfig _config;
    private readonly Random _random;
    private readonly HighScoreStore _highScoreStore;
    private float _timeSinceLastSpawn;

    public GamePhase Phase { get; private set; } = GamePhase.Menu;
    public BirdState Bird { get; private set; }
    public List<PipePair> Pipes { get; } = new();
    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public int BirdColorIndex { get; private set; }

    public GameCore(GameConfig config, HighScoreStore highScoreStore, Random? random = null)
    {
        _config = config;
        _highScoreStore = highScoreStore;
        _random = random ?? new Random();
        HighScore = _highScoreStore.Load();
        Bird = CreateBird();
    }

    private BirdState CreateBird() =>
        new(
            _config.BirdStartX,
            _config.BirdStartY,
            _config.Gravity,
            _config.JumpVelocity,
            _config.MaxFallSpeed
        );

    /// <summary>Handles the single "jump" input: starts the game from the menu, flaps while playing,
    /// or restarts after game over.</summary>
    public void PressJump()
    {
        switch (Phase)
        {
            case GamePhase.Menu:
                Phase = GamePhase.Playing;
                Bird.Jump();
                break;
            case GamePhase.Playing:
                Bird.Jump();
                break;
            case GamePhase.GameOver:
                Reset();
                Phase = GamePhase.Playing;
                Bird.Jump();
                break;
        }
    }

    /// <summary>Cycles the chosen bird color. Only has an effect on the menu screen, before playing.</summary>
    public void SelectNextBirdColor()
    {
        if (Phase == GamePhase.Menu)
        {
            BirdColorIndex = (BirdColorIndex + 1) % BirdColorCount;
        }
    }

    /// <summary>Cycles the chosen bird color. Only has an effect on the menu screen, before playing.</summary>
    public void SelectPreviousBirdColor()
    {
        if (Phase == GamePhase.Menu)
        {
            BirdColorIndex = (BirdColorIndex - 1 + BirdColorCount) % BirdColorCount;
        }
    }

    private void Reset()
    {
        Bird = CreateBird();
        Pipes.Clear();
        Score = 0;
        _timeSinceLastSpawn = 0f;
    }

    public void Update(float deltaTime)
    {
        if (Phase != GamePhase.Playing)
        {
            return;
        }

        Bird.Update(deltaTime);
        if (Bird.ClampToBounds(_config.FloorY))
        {
            EndGame();
            return;
        }

        UpdatePipes(deltaTime);
    }

    private void UpdatePipes(float deltaTime)
    {
        _timeSinceLastSpawn += deltaTime;
        if (_timeSinceLastSpawn >= _config.PipeSpawnInterval)
        {
            _timeSinceLastSpawn = 0f;
            SpawnPipe();
        }

        var birdBounds = Bird.Bounds;
        for (int i = Pipes.Count - 1; i >= 0; i--)
        {
            PipePair pipe = Pipes[i];
            pipe.Update(deltaTime, _config.PipeSpeed);

            if (pipe.CollidesWith(birdBounds, _config.FloorY))
            {
                EndGame();
                return;
            }

            if (!pipe.Scored && pipe.X + PipePair.Width < Bird.X)
            {
                pipe.Scored = true;
                Score++;
            }

            if (pipe.IsOffScreen)
            {
                Pipes.RemoveAt(i);
            }
        }
    }

    private void SpawnPipe()
    {
        float minCenter = _config.PipeGapMargin + _config.PipeGapHeight / 2f;
        float maxCenter = _config.FloorY - _config.PipeGapMargin - _config.PipeGapHeight / 2f;
        float gapCenter = (float)(_random.NextDouble() * (maxCenter - minCenter)) + minCenter;
        Pipes.Add(new PipePair(_config.ScreenWidth, gapCenter, _config.PipeGapHeight));
    }

    private void EndGame()
    {
        Phase = GamePhase.GameOver;
        if (Score > HighScore)
        {
            HighScore = Score;
            _highScoreStore.Save(HighScore);
        }
    }
}
