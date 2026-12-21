using Godot;
using System;

public partial class FinishLine : Area2D
{

	// TODO: move, thank you
	public int Score = 0;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnBodyEntered(Node2D body){
		if (body.Name == "Player") {
			var player = body as CharacterBody2D;
			if(player.Position > Position){
				Score++;
			} else {
				Score--;
			}
			GD.Print("Score", Score);
			if(Score >= 3){
				GD.Print("WIN");
			}
		}
	}
}
