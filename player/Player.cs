using Godot;
using System;

public partial class Player : Area2D
{
	[Export]
    public float FlapStrength { get; set; } = 300f;

    private float _velocityY = 0f;

	[Signal]
	public delegate void DiedEventHandler();

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Show();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		_velocityY += Gravity * (float)delta;

		if (Input.IsActionJustPressed("flap")) {
			Flap();
		}
		Position += new Vector2(0, _velocityY * (float)delta);

		float targetRotation = Mathf.Clamp(_velocityY * 0.1f, -30f, 75f);
		RotationDegrees = Mathf.Lerp(
			RotationDegrees,
			targetRotation,
			1f - Mathf.Exp(-10f * (float)delta)
		);
	}

	public void Flap() 
	{
		_velocityY = -FlapStrength;
		var animation = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		animation.Frame = 0;
		animation.Play("flap");
		GetNode<AudioStreamPlayer2D>("FlapAudio").Play();
	}

	private void OnAreaEntered(Area2D area) {
		GetNode<AudioStreamPlayer2D>("DieAudio").Play();
		EmitSignal(SignalName.Died);
	}
}
