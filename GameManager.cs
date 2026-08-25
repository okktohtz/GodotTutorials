using Godot;
using System;
using Tutorial2;

public partial class GameManager : Node
{
	public GameState CurrentState { get; private set; }
	private const string MAIN_MENU_SCENE = "res://MainMenu.tscn";
	private const string GAME_SCENE = "res://Game.tscn";
	private const string GAME_OVER_SCENE = "res://GameOver.tscn";
	private const string VICTORY_SCENE = "res://Victory.tscn";
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		CurrentState = GameState.MainMenu;

		GlobalHelper.Log($"Game State: {CurrentState}");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void ChangeState(GameState newState)
	{
		GlobalHelper.Log($"Game State: {CurrentState} -> {newState}");

		CurrentState = newState;
	}

	public void StartGame()
	{
		ChangeState(GameState.Playing);

		GetTree().ChangeSceneToFile(GAME_SCENE);
	}

	public void GameOver()
	{
		ChangeState(GameState.GameOver);

		GetTree().ChangeSceneToFile(GAME_OVER_SCENE);
	}

	public void Victory()
	{
		ChangeState(GameState.Victory);

		GetTree().ChangeSceneToFile(VICTORY_SCENE);
	}

	public void GoToMainMenu()
	{
		ChangeState(GameState.MainMenu);

		GetTree().ChangeSceneToFile(MAIN_MENU_SCENE);
	}

}
