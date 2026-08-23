using Godot;
using System;
using Tutorial2;

public partial class Enemy : Area2D
{
	[Export]
	public float Speed = 50.0f;
	[Export]
	public float AttackRange = 40.0f;
	private Player1 player;
	private Timer attackTimer;

	// Called when the node enters the scene tree for the first time.
	private static int NextEnemyId = 1;
	private int EnemyId;
	public override void _Ready()
	{
		attackTimer = GetNode<Timer>("AttackTimer");

		EnemyId = NextEnemyId++;
		BodyEntered += OnBodyEntered;
		player = GetTree().GetFirstNodeInGroup("player") as Player1;
		GlobalHelper.Log($"Enemy {EnemyId} Ready!");

		if (player != null)
		{
			GlobalHelper.Log($"Enemy {EnemyId} found Player!");
		}
		else
		{
			GlobalHelper.Log($"Enemy {EnemyId} could NOT find Player!");
		}
	}

	private void OnBodyEntered(Node2D body)
	{
		GlobalHelper.Log($"Enemy detected: {body.Name}");

		if (body is IDamageable damageable)
		{
			damageable.TakeDamage(10);
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (player == null)
			return;

		float distance = GlobalPosition.DistanceTo(
			player.GlobalPosition
		);

		if (distance > AttackRange)
		{
			Vector2 direction = GlobalPosition.DirectionTo(
				player.GlobalPosition
			);

			GlobalPosition += direction * Speed * (float)delta;
		}
		else
		{
			Attack();
		}

		GlobalHelper.Log(
			$"Enemy {EnemyId} | {Name} | Position: {GlobalPosition} | Distance: {distance}"
		);
	}

	private void Attack()
	{
		if (!attackTimer.IsStopped())
			return;

		GlobalHelper.Log($"Enemy {EnemyId} attacking player!");

		if (player is IDamageable damageable)
		{
			damageable.TakeDamage(10);
		}

		attackTimer.Start();
	}

}
