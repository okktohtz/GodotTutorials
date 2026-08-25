using Godot;
using System;

public partial class GameOver : Control
{
	private Button restartButton;
	private Button mainMenuButton;
	private const string GAME_SCENE = "res://Game.tscn";
	private const string MAIN_MENU_SCENE = "res://MainMenu.tscn";
	private GameManager gameManager;
	public override void _Ready()
	{
		gameManager = GetNode<GameManager>("/root/GameManager");
		GlobalHelper.Log($"Game State: {gameManager.CurrentState}");
		restartButton = GetNode<Button>("ButtonContainer/RestartButton");
		mainMenuButton = GetNode<Button>("ButtonContainer/MainMenuButton");

		restartButton.Pressed += RestartGame;
		mainMenuButton.Pressed += GoToMainMenu;
	}
	private void RestartGame()
	{
		GlobalHelper.Log("Restarting game...");
		gameManager.StartGame();
	}

	private void GoToMainMenu()
	{
		GlobalHelper.Log("Returning to main menu...");
		gameManager.GoToMainMenu();
	}
}
