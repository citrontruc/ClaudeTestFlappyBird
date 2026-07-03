using FlappyBird.Core;

namespace FlappyBird.Tests;

public class PipePairTests
{
    [Fact]
    public void Update_MovesPipeLeft()
    {
        var pipe = new PipePair(x: 200f, gapCenterY: 200f, gapHeight: 100f);

        pipe.Update(deltaTime: 1f, scrollSpeed: 50f);

        Assert.Equal(150f, pipe.X);
    }

    [Fact]
    public void IsOffScreen_TrueOncePipeFullyPassesLeftEdge()
    {
        var pipe = new PipePair(x: -PipePair.Width - 1f, gapCenterY: 200f, gapHeight: 100f);

        Assert.True(pipe.IsOffScreen);
    }

    [Fact]
    public void TopAndBottomRects_LeaveExactlyTheGapUncovered()
    {
        var pipe = new PipePair(x: 0f, gapCenterY: 200f, gapHeight: 100f);
        float floorY = 456f;

        Rect top = pipe.TopRect;
        Rect bottom = pipe.BottomRect(floorY);

        Assert.Equal(150f, top.Bottom);
        Assert.Equal(250f, bottom.Top);
        Assert.Equal(floorY, bottom.Bottom);
    }

    [Fact]
    public void CollidesWith_TrueWhenBirdOverlapsTopPipe()
    {
        var pipe = new PipePair(x: 0f, gapCenterY: 200f, gapHeight: 100f);
        var birdInTopPipe = new Rect(0f, 0f, 10f, 10f);

        Assert.True(pipe.CollidesWith(birdInTopPipe, floorY: 456f));
    }

    [Fact]
    public void CollidesWith_FalseWhenBirdIsInTheGap()
    {
        var pipe = new PipePair(x: 0f, gapCenterY: 200f, gapHeight: 100f);
        var birdInGap = new Rect(0f, 195f, 10f, 10f);

        Assert.False(pipe.CollidesWith(birdInGap, floorY: 456f));
    }
}
