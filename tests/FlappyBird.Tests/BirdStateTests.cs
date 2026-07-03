using FlappyBird.Core;

namespace FlappyBird.Tests;

public class BirdStateTests
{
    private static BirdState CreateBird(float startY = 100f) =>
        new(x: 50f, startY: startY, gravity: 900f, jumpVelocity: -300f, maxFallSpeed: 400f);

    [Fact]
    public void Update_AppliesGravity_BirdFallsOverTime()
    {
        var bird = CreateBird();

        bird.Update(0.1f);

        Assert.True(bird.Y > 100f);
        Assert.True(bird.VelocityY > 0f);
    }

    [Fact]
    public void Jump_SetsUpwardVelocity()
    {
        var bird = CreateBird();

        bird.Jump();

        Assert.Equal(-300f, bird.VelocityY);
    }

    [Fact]
    public void Update_NeverExceedsMaxFallSpeed()
    {
        var bird = CreateBird();

        for (int i = 0; i < 100; i++)
        {
            bird.Update(0.1f);
        }

        Assert.Equal(400f, bird.VelocityY);
    }

    [Fact]
    public void ClampToBounds_StopsAtCeiling_WithoutEndingGame()
    {
        var bird = CreateBird(startY: 5f);
        bird.Jump();
        bird.Update(0.1f);

        bool hitFloor = bird.ClampToBounds(floorY: 456f);

        Assert.False(hitFloor);
        Assert.Equal(0f, bird.VelocityY);
        Assert.Equal(BirdState.Height / 2f, bird.Y);
    }

    [Fact]
    public void ClampToBounds_ReturnsTrue_WhenBirdReachesFloor()
    {
        var bird = CreateBird(startY: 450f);
        bird.Update(1f);

        bool hitFloor = bird.ClampToBounds(floorY: 456f);

        Assert.True(hitFloor);
        Assert.Equal(0f, bird.VelocityY);
    }
}
