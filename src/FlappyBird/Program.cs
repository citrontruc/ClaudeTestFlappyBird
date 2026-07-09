using FlappyBird.Core;
using FlappyBird.Rendering;
using Raylib_cs;

var config = new GameConfig();
var highScoreStore = new HighScoreStore(HighScoreStore.DefaultFilePath());
var game = new GameCore(config, highScoreStore);

Raylib.InitWindow((int)config.ScreenWidth, (int)config.ScreenHeight, "Flappy Bird");
Raylib.SetTargetFPS(60);

string assetsRoot = Path.Combine(AppContext.BaseDirectory, "Assets");
var background = Raylib.LoadTexture(Path.Combine(assetsRoot, "Background", "Background1.png"));
var bird = new BirdRenderer(assetsRoot);
var tileset = new TilesetRenderer(assetsRoot, config.GroundHeight);

float groundScroll = 0f;

while (!Raylib.WindowShouldClose())
{
    float deltaTime = Raylib.GetFrameTime();

    if (Raylib.IsKeyPressed(KeyboardKey.Space))
    {
        game.PressJump();
    }

    if (Raylib.IsKeyPressed(KeyboardKey.Right))
    {
        game.SelectNextBirdColor();
    }

    if (Raylib.IsKeyPressed(KeyboardKey.Left))
    {
        game.SelectPreviousBirdColor();
    }

    game.Update(deltaTime);
    bird.Update(deltaTime);
    if (game.Phase == GamePhase.Playing)
    {
        groundScroll += config.PipeSpeed * deltaTime;
    }

    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.SkyBlue);
    Raylib.DrawTexturePro(
        background,
        new Rectangle(0, 0, background.Width, background.Height),
        new Rectangle(0, 0, config.ScreenWidth, config.ScreenHeight),
        System.Numerics.Vector2.Zero,
        0f,
        Color.White
    );

    foreach (PipePair pipe in game.Pipes)
    {
        tileset.DrawPipe(pipe, config.FloorY);
    }

    tileset.DrawScrollingGround(groundScroll, config.ScreenWidth, config.FloorY);
    bird.Draw(game.Bird, game.BirdColorIndex);

    switch (game.Phase)
    {
        case GamePhase.Menu:
            Hud.DrawMenu(game.HighScore, config.ScreenWidth, config.ScreenHeight);
            break;
        case GamePhase.Playing:
            Hud.DrawScore(game.Score, config.ScreenWidth);
            break;
        case GamePhase.GameOver:
            Hud.DrawGameOver(game.Score, game.HighScore, config.ScreenWidth, config.ScreenHeight);
            break;
    }

    Raylib.EndDrawing();
}

Raylib.UnloadTexture(background);
bird.Dispose();
tileset.Dispose();
Raylib.CloseWindow();
