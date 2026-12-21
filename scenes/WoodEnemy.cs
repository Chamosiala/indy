using Godot;
using System;

public partial class WoodEnemy : CharacterBody2D
{
	public const float Speed = 300.0f;
	public const float JumpVelocity = -400.0f;

    [Export]
    public NodePath NavAgentPath;

    private NavigationAgent2D navAgent;

	public override void _Ready()
    {
        navAgent = GetNode<NavigationAgent2D>(NavAgentPath);
	}

	public override void _PhysicsProcess(double delta)
	{
		MoveAndSlide();
	}
}
