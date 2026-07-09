using Raylib_cs;

namespace FlappyBird.Rendering;

/// <summary>Draws score, menu, and game-over text overlays.</summary>
public static class Hud
{
    public static void DrawScore(int score, float screenWidth)
    {
        string text = score.ToString();
        int fontSize = 36;
        int width = Raylib.MeasureText(text, fontSize);
        Raylib.DrawText(text, (int)(screenWidth / 2f - width / 2f), 20, fontSize, Color.White);
    }

    public static void DrawMenu(int highScore, float screenWidth, float screenHeight)
    {
        DrawCentered("FLAPPY BIRD", screenWidth, screenHeight * 0.3f, 32, Color.White);
        DrawCentered(
            "<-  LEFT / RIGHT to change color  ->",
            screenWidth,
            screenHeight * 0.4f,
            16,
            Color.Black
        );
        DrawCentered("Press SPACE to start", screenWidth, screenHeight * 0.55f, 20, Color.White);
        DrawCentered(
            $"High score: {highScore}",
            screenWidth,
            screenHeight * 0.62f,
            20,
            Color.Black
        );
    }

    public static void DrawGameOver(int score, int highScore, float screenWidth, float screenHeight)
    {
        DrawCentered("GAME OVER", screenWidth, screenHeight * 0.3f, 32, Color.Red);
        DrawCentered($"Score: {score}", screenWidth, screenHeight * 0.45f, 24, Color.White);
        DrawCentered(
            $"High score: {highScore}",
            screenWidth,
            screenHeight * 0.52f,
            24,
            Color.Black
        );
        DrawCentered("Press SPACE to restart", screenWidth, screenHeight * 0.62f, 20, Color.White);
    }

    private static void DrawCentered(
        string text,
        float screenWidth,
        float y,
        int fontSize,
        Color color
    )
    {
        int width = Raylib.MeasureText(text, fontSize);
        Raylib.DrawText(text, (int)(screenWidth / 2f - width / 2f), (int)y, fontSize, color);
    }
}
