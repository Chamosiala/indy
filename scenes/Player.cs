using Godot;

public partial class Player : RigidBody2D
{
	public const float Speed = 300.0f;
	public const float JumpVelocity = -400.0f;

	public override void _PhysicsProcess(double delta)
	{
		if (Input.IsActionPressed("ui_left"))
		{
			SetAngularVelocity(AngularVelocity - 100);
		}
		else if (Input.IsActionPressed("ui_right"))
		{
			SetAngularVelocity(AngularVelocity + 100);
		}
		else
		{
			SetAngularVelocity(AngularVelocity);
		}
	}
}
