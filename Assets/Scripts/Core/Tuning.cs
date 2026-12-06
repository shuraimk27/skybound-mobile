namespace Skybound
{
    /// <summary>
    /// Every gameplay number that a designer might want to touch lives here.
    /// Units are Unity world units (1 unit = 1 tile) and seconds.
    /// </summary>
    public static class Tuning
    {
        // Player movement.
        public const float MoveSpeed = 7.2f;
        public const float GroundAcceleration = 95f;
        public const float AirAcceleration = 48f;
        public const float GroundFriction = 110f;
        public const float JumpVelocity = 13.8f;
        public const float GravityScale = 3.7f;
        public const float MaxFallSpeed = 24f;
        public const float CoyoteTime = 0.10f;
        public const float JumpBufferTime = 0.12f;
        public const float JumpCutMultiplier = 0.5f;
        public const float StompBounce = 11.5f;
        public const float HurtInvulnerability = 1.3f;
        public const float HurtKnockbackX = 7f;
        public const float HurtKnockbackY = 8.5f;

        // Game rules.
        public const int StartingLives = 3;
        public const int CoinScore = 10;
        public const int StompScore = 15;
        public const float RespawnDelay = 0.55f;
        public const float LevelClearDelay = 1.1f;

        // Enemies.
        public const float PatrolSpeed = 2.2f;
        public const float ChaseSpeed = 3.9f;
        public const float ChaseSightRange = 6.5f;
        public const float ChaseVerticalRange = 2.6f;
        public const float ChaseMemory = 3.5f;

        // Rendering.
        public const int TargetFrameRate = 60;
        public const float CameraSize = 6.2f;
        public const float CameraLookAhead = 1.6f;
    }
}
