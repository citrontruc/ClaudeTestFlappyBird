namespace FlappyBird.Core;

/// <summary>Plain axis-aligned bounding box, independent of any rendering library so it can be unit tested.</summary>
public readonly record struct Rect(float X, float Y, float Width, float Height)
{
    public float Left => X;
    public float Right => X + Width;
    public float Top => Y;
    public float Bottom => Y + Height;

    public bool Intersects(Rect other) =>
        Left < other.Right && Right > other.Left && Top < other.Bottom && Bottom > other.Top;
}
