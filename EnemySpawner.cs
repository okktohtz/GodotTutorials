using Godot;
using System;

public partial class EnemySpawner : Node2D
{
	
	[Export]
	public PackedScene EnemyScene;

	[Export]
	public float SpawnInterval = 2.0f;

	private float spawnTimer = 0.0f;
	private int currentEnemyCount = 0;
	private WaveManager waveManager;
	private Node2D player;
	[Export]
	public float MinimumSpawnDistance = 500.0f;
	[Export]
	public Rect2 SpawnArea = new Rect2(-576, -324, 1152, 648);
	private bool waveActive = false;
	public override void _Ready()
	{
		waveManager = GetTree().GetFirstNodeInGroup("wave_manager") as WaveManager;

		if (waveManager == null)
		{
			GlobalHelper.Log("WaveManager not found!");
		}

		player = GetTree().GetFirstNodeInGroup("player") as Node2D;

		if (player == null)
		{
			GlobalHelper.Log("Player not found!");
		}

		if (waveManager != null)
		{
			waveManager.WaveStarted += OnWaveStarted;
		}
	}

	public override void _Process(double delta)
	{
		if (waveManager == null)
			return;

		spawnTimer += (float)delta;

		if (waveActive &&
			spawnTimer >= SpawnInterval &&
			currentEnemyCount < waveManager.EnemiesToSpawn)
		{
			SpawnEnemy();
			spawnTimer = 0.0f;
		}

	}

	private void SpawnEnemy()
	{
		Vector2? spawnPosition = GetRandomSpawnPosition();

		if (spawnPosition == null)
		{
			return;
		}

		Node2D enemy = EnemyScene.Instantiate<Node2D>();

		GlobalHelper.Log($"Spawned object type: {enemy.GetType()}");

		AddChild(enemy);

		enemy.GlobalPosition = spawnPosition.Value;

		waveManager?.RegisterEnemy();

		currentEnemyCount++;

		GlobalHelper.Log(
			$"Enemy spawned! Current enemies: {currentEnemyCount}"
		);

		GlobalHelper.Log(
			$"Enemy spawned at position: {spawnPosition}"
		);
	}

	private Vector2? GetRandomSpawnPosition()
	{
		Vector2 playerPosition = player.GlobalPosition;

		for (int attempt = 0; attempt < 100; attempt++)
		{
			float randomX = (float)GD.RandRange(
				SpawnArea.Position.X,
				SpawnArea.End.X
			);

			float randomY = (float)GD.RandRange(
				SpawnArea.Position.Y,
				SpawnArea.End.Y
			);

			Vector2 randomPosition =
				GlobalPosition + new Vector2(randomX, randomY);

			float distance =
				playerPosition.DistanceTo(randomPosition);

			if (distance >= MinimumSpawnDistance)
			{
				return randomPosition;
			}
		}

		GlobalHelper.Log(
            "Could not find valid enemy spawn position."
		);

		return null;
	}

	private async void OnWaveStarted(int waveNumber, int enemiesToSpawn)
	{
		currentEnemyCount = 0;
		spawnTimer = 0.0f;

		GlobalHelper.Log(
			$"EnemySpawner: Wave {waveNumber} started. " +
			$"Spawning {enemiesToSpawn} enemies."
		);

		await ToSignal(
			GetTree().CreateTimer(0.6f),
			SceneTreeTimer.SignalName.Timeout
		);

		waveActive = true;
	}

}
