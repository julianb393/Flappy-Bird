using Godot;
using System;

public partial class Main : Node2D
{
	[Export]
	public float BackgroundSpeed { get; set; } = 30f;

	[Export]
	public float GroundSpeed { get; set; } = 150f;

	private GameState _state;
	private Player _player;
    private Parallax2D _background;
    private Parallax2D _ground;
	private Pipes _pipes;
	private Hud _hud;
	private int _score;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_player = GetNode<Player>("Player");
		_background = GetNode<Parallax2D>("Background");
		_ground = GetNode<Parallax2D>("Ground/Parallax2D");
		_pipes = GetNode<Pipes>("Pipes");
		_state = GameState.Ready;
		_player.SetProcess(false);
		_pipes.setPipesProcessing(false);
		_hud = GetNode<Hud>("HUD");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		switch(_state) {
			case GameState.Ready:
				if (Input.IsActionJustPressed("flap"))
                	StartGame();
            	break;

			case GameState.Running:
				break;

			case GameState.GameOver:
				if (Input.IsActionJustPressed("flap"))
                	RestartGame();
            	break;
		}
	}

	private void StartGame()
	{
		_state = GameState.Running;
		_background.Autoscroll = new Vector2(-BackgroundSpeed, 0);
    	_ground.Autoscroll = new Vector2(-GroundSpeed, 0);
		_player.SetProcess(true);
		_player.Flap();
		_pipes.setPipesProcessing(true);
		_hud.StartGame();
	}

	private void GameOver()
	{
		if (_state != GameState.Running) return;

		_state = GameState.GameOver;
		_player.SetProcess(false);
		_background.Autoscroll = Vector2.Zero;
    	_ground.Autoscroll = Vector2.Zero;
		_pipes.setPipesProcessing(false);
		_hud.ShowGameOver();
	}

	private void RestartGame()
	{
		GetTree().ReloadCurrentScene();
	}

	private void OnPipePairScored() {
		_score += 1;
		_hud.UpdateScore(_score);
		GetNode<AudioStreamPlayer2D>("ScoreAudio").Play();
	}

	private enum GameState
	{
		Ready,
		Running,
		GameOver
	}
}
