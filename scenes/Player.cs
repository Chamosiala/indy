using System;
using Godot;

public partial class Player : CharacterBody2D
{
	public const float CarSpeed = 300.0f;
	private Vector2 _frontWheelPosition;
	private Vector2 _backWheelPosition;
	private const float SteerAngle = 3.0f;
	private Vector2 _target;

	public Player()
	{
		_frontWheelPosition = new Vector2(40, 0);
		_backWheelPosition = new Vector2(-40, 0);
		_target = new Vector2(0, 0);
	}
	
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
		
		_backWheelPosition += CarSpeed * dt * Transform.X;
		_frontWheelPosition += CarSpeed * dt * Transform.X.Rotated(Mathf.DegToRad(SteerAngle) * turn);
		_target = (_backWheelPosition + _frontWheelPosition) / 2;
		Velocity = (_target - Position) / dt;

		MoveAndSlide();
		Rotation += SteerAngle * turn * dt;
		
		_backWheelPosition = Position - Transform.X * 40;
		_frontWheelPosition = Position + Transform.X * 40;
	}
}
