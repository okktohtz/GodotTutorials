using Godot;
using System;

public partial class WaveManager : Node
{
	[Signal]
	public delegate void WaveStartedEventHandler(int waveNumber, int enemiesToSpawn);
	[Signal]
	public delegate void EnemiesChangedEventHandler(
	int enemiesRemaining
	);
	[Signal]
	public delegate void WaveCountdownEventHandler(
		float secondsRemaining
	);
	[Export]
	public int TotalWaves = 3;
	private int currentWave = 0;
	private int aliveEnemies = 0;
	private int[] enemiesPerWave = { 1, 2, 3 };
	public int CurrentWave => currentWave;
	public int EnemiesToSpawn
	{
		get
		{
			if (currentWave <= 0 || currentWave > enemiesPerWave.Length)
				return 0;

			return enemiesPerWave[currentWave - 1];
		}
	}

	[Export]
	public float WaveDelay = 2.0f;
	private GameManager gameManager;
	private void StartWave()
	{
		if (currentWave >= TotalWaves)
			return;

		currentWave++;

		int enemiesToSpawn = enemiesPerWave[currentWave - 1];
		GlobalHelper.Log($"Starting Wave {currentWave}");
		GlobalHelper.Log($"Enemies to spawn: {enemiesToSpawn}");

		EmitSignal(
			SignalName.WaveStarted,
			currentWave,
			enemiesToSpawn
		);

	}
	public override void _Ready()
	{
		gameManager = GetNode<GameManager>("/root/GameManager");

		if (gameManager == null)
		{
			GlobalHelper.Log("GameManager not found!");
		}

		StartWave();
	}
	public void RegisterEnemy()
	{
		aliveEnemies++;

		GlobalHelper.Log($"Enemy registered. Alive enemies: {aliveEnemies}");

		EmitSignal(
			SignalName.EnemiesChanged,
			aliveEnemies
		);

	}
	public void EnemyDied()
	{
		if (aliveEnemies <= 0)
			return;

		aliveEnemies--;

		GlobalHelper.Log($"Enemy died. Alive enemies: {aliveEnemies}");

		EmitSignal(
			SignalName.EnemiesChanged,
			aliveEnemies
		);

		CheckWaveComplete();
	}
	private async void CheckWaveComplete()
	{
		if (aliveEnemies > 0)
			return;

		GlobalHelper.Log($"Wave {currentWave} complete!");

		if (currentWave >= TotalWaves)
		{
			GlobalHelper.Log("All waves complete!");
			if (gameManager != null)
			{
				gameManager.Victory();
			}
			return;
		}

		GlobalHelper.Log($"Next wave starting in {WaveDelay} seconds...");

		float remainingTime = WaveDelay;

		while (remainingTime > 0)
		{
			EmitSignal(
				SignalName.WaveCountdown,
				remainingTime
			);

			await ToSignal(
				GetTree().CreateTimer(1.0f),
				SceneTreeTimer.SignalName.Timeout
			);

			remainingTime -= 1.0f;
		}

		StartWave();
	}
}
