using Godot;
using System;

public partial class EnemySpawner : Node2D
{
	[Export]
	public int MaxEnemies = 3;
	
	[Export]
	public PackedScene EnemyScene;

	[Export]
	public float SpawnInterval = 2.0f;

	private float spawnTimer = 0.0f;
	private int currentEnemyCount = 0;

	public override void _Process(double delta)
	{
		spawnTimer += (float)delta;

		if (spawnTimer >= SpawnInterval && currentEnemyCount < MaxEnemies)
		{
			SpawnEnemy();
			spawnTimer = 0.0f;
		}
	}

	private void SpawnEnemy()
	{
		int spawnPointNumber = currentEnemyCount + 1;

		Node2D point = GetNode<Node2D>(
			$"SpawnPoint{spawnPointNumber}"
		);

		Node2D enemy = EnemyScene.Instantiate<Node2D>();

		GlobalHelper.Log($"Spawned object type: {enemy.GetType()}");

		AddChild(enemy);

		enemy.GlobalPosition = point.GlobalPosition;

		currentEnemyCount++;

		GlobalHelper.Log($"Enemy spawned! Current enemies: {currentEnemyCount}");

		GlobalHelper.Log($"Enemy spawned at SpawnPoint{spawnPointNumber}");
	}

}
