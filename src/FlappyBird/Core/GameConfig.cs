namespace FlappyBird.Core;

public sealed record GameConfig(
    float ScreenWidth = 288f,
    float ScreenHeight = 512f,
    float GroundHeight = 56f,
    float Gravity = 900f,
    float JumpVelocity = -300f,
    float MaxFallSpeed = 400f,
    float PipeSpeed = 100f,
    float PipeGapHeight = 130f,
    float PipeSpawnInterval = 1.5f,
    float PipeGapMargin = 40f
)
{
    public float FloorY => ScreenHeight - GroundHeight;
    public float BirdStartX => ScreenWidth * 0.3f;
    public float BirdStartY => ScreenHeight / 2f;
}
