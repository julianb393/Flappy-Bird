using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class Pipes : Node2D
{
	private readonly (float Min, float Max) _spawnRange = (-125f, 90f);

	private Vector2 _screenSize;


	private List<PipePair> _pipes;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_screenSize = GetViewportRect().Size;
		_pipes = GetChildren().OfType<PipePair>().ToList();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		foreach (PipePair pipe in _pipes)
		{
			if (pipe.Position.X <= -60f)
			{
				var newGap = (float)GD.RandRange(_spawnRange.Min, _spawnRange.Max);
				pipe.Position = new Vector2(_screenSize.X + 180f, newGap);
			}
		}
	}

	public void setPipesProcessing(bool flag) 
	{
		_pipes.ForEach(pipe => pipe.SetProcess(flag));
	}


}
