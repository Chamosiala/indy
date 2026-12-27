using Godot;
using System;

public partial class WoodEnemy : CharacterBody2D
{
	public const float Speed = 300.0f;
	public const float JumpVelocity = -400.0f;
	public const float CarSpeed = 600.0f;
	private Vector2 _frontWheelPosition;
	private Vector2 _backWheelPosition;
	private const float SteerAngle = 3.0f;
	private Vector2 _target;

	// Export the node directly (no NodePath or GetNode needed)
	[Export]
	public NavigationAgent2D NavAgent { get; set; }

	public WoodEnemy()
	{
		_frontWheelPosition = new Vector2(40, 0);
		_backWheelPosition = new Vector2(-40, 0);
		_target = Vector2.Zero;
	}

	public override void _PhysicsProcess(double delta)
	{
		// Safety check in case you forgot to assign it in the Inspector
		if (NavAgent == null) return;

		var nextPathPosition = NavAgent.GetNextPathPosition();
		var direction = Position.DirectionTo(nextPathPosition);
		MoveCar((float)delta, direction);
	}
	
	private void MoveCar(float dt, Vector2 direction)
	{
		GD.Print("i am moving :)");
		GD.Print(direction);
		_backWheelPosition += CarSpeed * dt * Transform.X;
		_frontWheelPosition += CarSpeed * dt * direction;
		_target = (_backWheelPosition + _frontWheelPosition) / 2;
		Velocity = (_target - Position) / dt;
		MoveAndSlide();

		Rotation += direction.Angle();
	}
}
