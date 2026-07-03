using FlappyBird.Core;
using Raylib_cs;

namespace FlappyBird.Rendering;

/// <summary>
/// Draws pipes and the scrolling ground using a single "SimpleStyle" tileset that packs
/// 4 pipe colors (top rows) and a ground strip (bottom row) side by side.
/// </summary>
public sealed class TilesetRenderer : IDisposable
{
    private const int ColorSlotWidth = 32;
    private const int PipeSourceHeight = 80;
    private const int GroundSourceY = 80;
    private const int GroundSourceHeight = 32;
    private const int TilesetWidth = 128;

    private readonly Texture2D _tileset;
    private readonly float _groundDisplayHeight;

    public TilesetRenderer(string assetsRoot, float groundDisplayHeight)
    {
        _tileset = Raylib.LoadTexture(
            Path.Combine(assetsRoot, "Tiles", "Style 1", "SimpleStyle1.png")
        );
        _groundDisplayHeight = groundDisplayHeight;
    }

    public void DrawPipe(PipePair pipe, float floorY)
    {
        var pipeSource = new Rectangle(0, 0, ColorSlotWidth, PipeSourceHeight);

        Rect top = pipe.TopRect;
        if (top.Height > 0)
        {
            // Flip vertically (negative source height) so the cap faces down into the gap.
            var flippedSource = pipeSource with
            {
                Height = -PipeSourceHeight,
            };
            Raylib.DrawTexturePro(
                _tileset,
                flippedSource,
                new Rectangle(top.X, top.Y, top.Width, top.Height),
                System.Numerics.Vector2.Zero,
                0f,
                Color.White
            );
        }

        Rect bottom = pipe.BottomRect(floorY);
        if (bottom.Height > 0)
        {
            Raylib.DrawTexturePro(
                _tileset,
                pipeSource,
                new Rectangle(bottom.X, bottom.Y, bottom.Width, bottom.Height),
                System.Numerics.Vector2.Zero,
                0f,
                Color.White
            );
        }
    }

    public void DrawScrollingGround(float scrollOffsetX, float screenWidth, float floorY)
    {
        var source = new Rectangle(0, GroundSourceY, TilesetWidth, GroundSourceHeight);
        float tileDisplayWidth = TilesetWidth * (_groundDisplayHeight / GroundSourceHeight);

        float startX = -(scrollOffsetX % tileDisplayWidth);
        for (float x = startX; x < screenWidth; x += tileDisplayWidth)
        {
            Raylib.DrawTexturePro(
                _tileset,
                source,
                new Rectangle(x, floorY, tileDisplayWidth, _groundDisplayHeight),
                System.Numerics.Vector2.Zero,
                0f,
                Color.White
            );
        }
    }

    public void Dispose() => Raylib.UnloadTexture(_tileset);
}
