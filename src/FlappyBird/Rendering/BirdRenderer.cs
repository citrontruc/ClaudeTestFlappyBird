using FlappyBird.Core;
using Raylib_cs;

namespace FlappyBird.Rendering;

/// <summary>Loads every selectable bird color's 4-frame flap sheet and draws/animates a <see cref="BirdState"/>.</summary>
public sealed class BirdRenderer : IDisposable
{
    private const int FrameCount = 4;
    private const int FrameSize = 16;
    private const float SecondsPerFrame = 0.1f;

    private readonly Texture2D[] _sheets;
    private float _animationTime;

    public BirdRenderer(string assetsRoot)
    {
        _sheets = new Texture2D[GameCore.BirdColorCount];
        for (int i = 0; i < _sheets.Length; i++)
        {
            _sheets[i] = Raylib.LoadTexture(
                Path.Combine(assetsRoot, "Player", "StyleBird1", $"Bird1-{i + 1}.png")
            );
        }
    }

    public void Update(float deltaTime) => _animationTime += deltaTime;

    public void Draw(BirdState bird, int colorIndex)
    {
        int frame = (int)(_animationTime / SecondsPerFrame) % FrameCount;
        var source = new Rectangle(frame * FrameSize, 0, FrameSize, FrameSize);
        var dest = new Rectangle(bird.X, bird.Y, BirdState.Width, BirdState.Height);
        var origin = new System.Numerics.Vector2(BirdState.Width / 2f, BirdState.Height / 2f);
        Raylib.DrawTexturePro(
            _sheets[colorIndex],
            source,
            dest,
            origin,
            bird.RotationDegrees,
            Color.White
        );
    }

    public void Dispose()
    {
        foreach (Texture2D sheet in _sheets)
        {
            Raylib.UnloadTexture(sheet);
        }
    }
}
