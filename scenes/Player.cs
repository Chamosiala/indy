using System;
using Godot;

public partial class Player : CharacterBody2D
{
	public const float Speed = 30.0f;


	private float MoveTowards(float current, float target, float maxDelta)
	{
		var diff = target - current;
		if (Math.Abs(diff) <= maxDelta)
			return target;
		return current + Math.Sign(diff) * maxDelta;
	}   

	public override void _PhysicsProcess(double delta)
	{		
		var dt = (float)delta;

		
		var turn = Input.GetAxis("ui_left", "ui_right");
		var forward = Input.GetAxis("ui_up", "ui_down");
		var angular_velocity = MoveTowards(turn * 3.0f, 0, dt);
		var linear_velocity = MoveTowards(forward * 50.0f, 0, dt);

		// Turn we decide the direction vector
		Rotation += angular_velocity;
		
		Velocity += Transform.X * linear_velocity * dt;
		MoveAndSlide();
	}
}
