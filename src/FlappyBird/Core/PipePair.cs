namespace FlappyBird.Core;

/// <summary>A single top/bottom pipe obstacle scrolling right-to-left with one gap for the bird.</summary>
public sealed class PipePair
{
    public const float Width = 52f;

    public float X { get; private set; }
    public float GapCenterY { get; }
    public float GapHeight { get; }
    public bool Scored { get; set; }

    public PipePair(float x, float gapCenterY, float gapHeight)
    {
        X = x;
        GapCenterY = gapCenterY;
        GapHeight = gapHeight;
    }

    public void Update(float deltaTime, float scrollSpeed) => X -= scrollSpeed * deltaTime;

    public bool IsOffScreen => X + Width < 0f;

    public Rect TopRect => new(X, 0f, Width, GapCenterY - GapHeight / 2f);

    public Rect BottomRect(float floorY)
    {
        float gapBottom = GapCenterY + GapHeight / 2f;
        return new Rect(X, gapBottom, Width, floorY - gapBottom);
    }

    public bool CollidesWith(Rect birdBounds, float floorY) =>
        birdBounds.Intersects(TopRect) || birdBounds.Intersects(BottomRect(floorY));
}
