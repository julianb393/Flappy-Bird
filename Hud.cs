using Godot;
using System;

public partial class Hud : CanvasLayer
{
	private Label _scoreLabel;
    private Label _startMessage;
    private Label _gameOverLabel;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_scoreLabel = GetNode<Label>("Control/ScoreLabel");
        _startMessage = GetNode<Label>("Control/IntroLabel");
        _gameOverLabel = GetNode<Label>("Control/GameOverLabel");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void StartGame()
    {
        _startMessage.Hide();
        _scoreLabel.Show();
        UpdateScore(0);
    }

    public void UpdateScore(int score)
    {
        _scoreLabel.Text = score.ToString();
    }

    public void ShowGameOver()
    {
        _gameOverLabel.Show();
    }
}
