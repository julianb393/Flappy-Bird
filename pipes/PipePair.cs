using Godot;
using System;

public partial class PipePair : Node2D
{
	[Signal]
	public delegate void ScoredEventHandler();

	[Export]
    public float Speed { get; set; } = 150f;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Position += Vector2.Left * Speed * (float)delta;
        if (Position.X < -100f)
        {
            QueueFree();
        }
	}

	private void OnScoreAreaEntered(Area2D area) 
	{
    	EmitSignal(SignalName.Scored);
	}
}
