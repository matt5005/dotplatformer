public class PassiveAttributesModifiers
{
    public PassiveAttributesModifiers(float speed, float jumpPower, float gravityScale, int health, float climbSpeed)
    {
        Speed = speed;
        JumpPower = jumpPower;
        GravityScale = gravityScale;
        Health = health;
        ClimbSpeed = climbSpeed;
    }

    public float Speed { get; }
    public float JumpPower { get; }
    public float GravityScale { get; }
    public int Health { get; }
    public float ClimbSpeed { get; }
}