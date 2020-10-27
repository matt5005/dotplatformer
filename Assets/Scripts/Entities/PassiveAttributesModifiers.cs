public class PassiveAttributesModifiers
{
    public PassiveAttributesModifiers(float speed, float climbSpeed, float jumpPower, float gravityScale, float durability, float strength)
    {
        Speed = speed;
        JumpPower = jumpPower;
        GravityScale = gravityScale;
        Durability = durability;
        Strength = strength;
        ClimbSpeed = climbSpeed;
    }

    public float Speed { get; }
    public float JumpPower { get; }
    public float GravityScale { get; }
    public float Durability { get; }
    public float Strength { get; }
    public float ClimbSpeed { get; }
}