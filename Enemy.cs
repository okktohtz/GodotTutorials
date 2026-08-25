using Godot;
using System;
using Tutorial2;

public partial class Enemy : Area2D,IDamageable
{
	[Export]
	public float Speed = 50.0f;
	[Export]
	public float AttackRange = 40.0f;
	private Player1 player;
	private Timer attackTimer;
	private EnemyState currentState = EnemyState.Idle;
	[Export]
	public int MaxHealth = 30;
	[Export]
	public float KnockbackForce = 200.0f;

	[Export]
	public float KnockbackDuration = 0.2f;

	private Vector2 knockbackVelocity = Vector2.Zero;
	private double knockbackTime = 0.0;

	private int health;

	// Called when the node enters the scene tree for the first time.
	private static int NextEnemyId = 1;
	private int EnemyId;
	private AnimationPlayer animationPlayer;
	[Export]
	public float AttackDuration = 0.2f;
	[Export]
	public float AttackHitDelay = 0.1f;
	private double attackDurationRemaining = 0.0;
	private double attackHitDelayRemaining = 0.0;
	private bool attackHitApplied = false;
	private bool isDead = false;
	private WaveManager waveManager;
	public override void _Ready()
	{
		waveManager = GetTree().GetFirstNodeInGroup("wave_manager") as WaveManager;

		if (waveManager == null)
		{
			GlobalHelper.Log("WaveManager not found!");
		}

		animationPlayer =
		GetNode<AnimationPlayer>("AnimationPlayer");

		GlobalHelper.Log($"Enemy {animationPlayer} Ready!");

		health = MaxHealth;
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


		if (currentState == EnemyState.Dead)
			return;

		if (currentState == EnemyState.Attacking)
		{
			attackDurationRemaining -= delta;

			if (!attackHitApplied)
			{
				attackHitDelayRemaining -= delta;

				if (attackHitDelayRemaining <= 0)
				{
					PerformAttackHit();

					attackHitApplied = true;
				}
			}

			if (attackDurationRemaining <= 0)
			{
				ChangeState(EnemyState.Chasing);
			}

			return;
		}

		if (knockbackTime > 0)
		{
			GlobalPosition += knockbackVelocity * (float)delta;

			knockbackTime -= delta;

			return;
		}

		if (player == null)
			return;

		float distance = GlobalPosition.DistanceTo(
			player.GlobalPosition
		);

		if (distance > AttackRange)
		{
			ChangeState(EnemyState.Chasing);

			Vector2 direction = GlobalPosition.DirectionTo(
				player.GlobalPosition
			);

			GlobalPosition += direction * Speed * (float)delta;
		}
		else
		{
			GlobalHelper.Log(
			  $"Enemy {EnemyId} | {currentState} | {Name} | Position: {GlobalPosition} | Distance: {distance}"
			);

			ChangeState(EnemyState.Attacking);

			Attack();
		}


	}

	private void Attack()
	{
		if (!attackTimer.IsStopped())
			return;

		GlobalHelper.Log($"Enemy {EnemyId} attacking player!");

		attackDurationRemaining = AttackDuration;
		attackHitDelayRemaining = AttackHitDelay;

		attackHitApplied = false;

		animationPlayer.Play("attack");

		attackTimer.Start();
	
	}

	private void PerformAttackHit()
	{
		GlobalHelper.Log(
			$"Enemy {EnemyId} attack HIT!"
		);

		if (player is IDamageable damageable)
		{
			damageable.TakeDamage(10);
		}
	}

	private void ChangeState(EnemyState newState)
	{
		if (currentState == newState)
			return;

		GlobalHelper.Log($"Enemy state: {currentState} -> {newState}");

		currentState = newState;
	}

	public void TakeDamage(int damage)
	{
		if (currentState == EnemyState.Dead)
			return;

		health -= damage;

		GlobalHelper.Log(
			$"Enemy {EnemyId} took {damage} damage! HP: {health}"
		);

		if (health <= 0)
		{
			Die();
			return;
		}

		ApplyKnockback();
	}

	private async void Die()
	{
		if (isDead)
			return;

		ChangeState(EnemyState.Dead);

		GlobalHelper.Log($"Enemy {EnemyId} died!");

		GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred(
			CollisionShape2D.PropertyName.Disabled,
			true
		);

		animationPlayer.Play("death");

		await ToSignal(
			GetTree().CreateTimer(0.3),
			SceneTreeTimer.SignalName.Timeout
		);

		isDead = true;

		waveManager?.EnemyDied();

		QueueFree();
	}

	private void ApplyKnockback()
	{
		if (player == null)
			return;

		Vector2 knockbackDirection =
			player.GlobalPosition.DirectionTo(GlobalPosition);

		knockbackVelocity = knockbackDirection * KnockbackForce;
		knockbackTime = KnockbackDuration;

		ChangeState(EnemyState.Knockback);

		GlobalHelper.Log(
			$"Enemy {EnemyId} knocked back!"
		);
	}

}
