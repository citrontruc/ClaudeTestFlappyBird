namespace FlappyBird.Core;

/// <summary>Bird physics: gravity-driven vertical movement plus an upward impulse on jump.</summary>
public sealed class BirdState
{
    public const float Width = 32f;
    public const float Height = 32f;

    private readonly float _gravity;
    private readonly float _jumpVelocity;
    private readonly float _maxFallSpeed;

    public float X { get; }
    public float Y { get; private set; }
    public float VelocityY { get; private set; }

    /// <summary>Visual tilt in degrees, derived from vertical speed. Rendering-only, no gameplay effect.</summary>
    public float RotationDegrees => Math.Clamp(VelocityY * 0.15f, -25f, 90f);

    public BirdState(float x, float startY, float gravity, float jumpVelocity, float maxFallSpeed)
    {
        X = x;
        Y = startY;
        _gravity = gravity;
        _jumpVelocity = jumpVelocity;
        _maxFallSpeed = maxFallSpeed;
    }

    public void Jump() => VelocityY = _jumpVelocity;

    public void Update(float deltaTime)
    {
        VelocityY = Math.Min(VelocityY + _gravity * deltaTime, _maxFallSpeed);
        Y += VelocityY * deltaTime;
    }

    /// <summary>Clamps the bird to stay within [0, floorY], stopping vertical velocity at either bound.</summary>
    /// <returns>True if the bird hit the floor (i.e. the game should end).</returns>
    public bool ClampToBounds(float floorY)
    {
        if (Y - Height / 2f < 0f)
        {
            Y = Height / 2f;
            VelocityY = 0f;
        }

        if (Y + Height / 2f > floorY)
        {
            Y = floorY - Height / 2f;
            VelocityY = 0f;
            return true;
        }

        return false;
    }

    public Rect Bounds => new(X - Width / 2f, Y - Height / 2f, Width, Height);
}
