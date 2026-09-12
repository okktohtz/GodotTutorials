using Godot;
using System;

public partial class MainMenu : Control
{
	private Button startButton;
	private Button quitButton;
	private const string GAME_SCENE = "res://Game.tscn";
	GameManager gameManager;
	public override void _Ready()
	{
		var connections = PortalManager.Instance.Connections;

		foreach (var connection in connections)
		{
			GlobalHelper.Log(
				$"{connection.PortalName} -> {connection.SceneName}"
			);
		}

		gameManager = GetNode<GameManager>("/root/GameManager");
		GlobalHelper.Log($"Current State: {gameManager.CurrentState}");
		startButton = GetNode<Button>("MenuContainer/StartButton");
		quitButton = GetNode<Button>("MenuContainer/QuitButton");

		startButton.Pressed += StartGame;
		quitButton.Pressed += QuitGame;
	}

	private void StartGame()
	{
		GlobalHelper.Log("Loading game scene...");
		gameManager.StartGame();
	}

	private void QuitGame()
	{
		GlobalHelper.Log("Quitting game...");
		GetTree().Quit();
	}

}
