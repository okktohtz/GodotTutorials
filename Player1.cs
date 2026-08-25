using Godot;
using System;
using Tutorial2;

public partial class Player1 : CharacterBody2D, IDamageable
{
	[Export]
	public float Speed = 150.0f;
    [Export]
    public float AttackCooldown = 0.5f;
    private double attackCooldownRemaining = 0.0;
    private int health = 10;
	private Vector2 spawnPosition;
	private PlayerState CurrentState = PlayerState.Normal;
    private bool isFlashing = false;
    private Vector2 facingDirection = Vector2.Right;
    [Export]
    public int AttackDamage = 30;
    [Export]
    public float AttackDuration = 0.2f;
    private double attackDurationRemaining = 0.0;
    [Export]
    public float AttackHitDelay = 0.1f;
    private bool attackHitApplied = false;
    private double attackHitDelayRemaining = 0.0;
    private AnimationPlayer animationPlayer;
    public override void _PhysicsProcess(double delta)
	{
        if (CurrentState == PlayerState.Attacking &&
                            !attackHitApplied)
        {
            attackHitDelayRemaining -= delta;

            if (attackHitDelayRemaining <= 0)
            {
                PerformAttackHit();

                attackHitApplied = true;
            }
        }


        if (attackCooldownRemaining > 0)
        {
            attackCooldownRemaining -= delta;
        }

        if (attackDurationRemaining > 0)
        {
            attackDurationRemaining -= delta;

            if (attackDurationRemaining <= 0 &&
                CurrentState == PlayerState.Attacking)
            {
                CurrentState = PlayerState.Normal;

                GlobalHelper.Log(
                    "Player state: Attacking -> Normal"
                );
            }
        }

        Vector2 direction = Input.GetVector(
			"ui_left",
			"ui_right",
			"ui_up",
            "ui_down"
		);

        if (direction != Vector2.Zero)
        {
            if (facingDirection != direction)
            {
                facingDirection = direction;

                GlobalHelper.Log(
                    $"Facing Direction : {facingDirection}"
                );
            }
        }

        UpdateAttackArea();

        Velocity = direction * Speed;

		MoveAndSlide();

        if (Input.IsActionJustPressed("ui_accept"))
        {
            Attack();
        }

    }

    private void PerformAttackHit()
    {
        GlobalHelper.Log("Player attack HIT!");

        Godot.Collections.Array<Area2D> areas =
            GetNode<Area2D>("AttackArea").GetOverlappingAreas();

        foreach (Area2D area in areas)
        {
            if (area is IDamageable damageable)
            {
                GlobalHelper.Log(
                    $"Player attacked: {area.Name}"
                );

                damageable.TakeDamage(AttackDamage);
            }
        }
    }

    public void TakeDamage(int damage)
	{
		if (CurrentState == PlayerState.Dead)
		{
			GlobalHelper.Log("Damage ignored - Player is dead");
			return;
		}

		if (CurrentState == PlayerState.Invincible)
		{
			GlobalHelper.Log("Damage ignored - Player is invincible");
			return;
		}

		health -= damage;

        if (health < 0)
        {
            health = 0;
        }

        GlobalHelper.Log("Player HP: " + health);

		CurrentState = PlayerState.Invincible;

		GlobalHelper.Log("Player is now invincible");

		GetNode<Timer>("DamageCoolDown").Start();

		GlobalHelper.Log("Damage cooldown started");

        GetNode<Timer>("InvincibilityFlashTimer").Start();


        if (health <= 0)
		{
			Die();
		}
	}

	private async void Die()
	{
		CurrentState = PlayerState.Dead;

		GlobalHelper.Log("Player died!");

		await ToSignal(
			GetTree().CreateTimer(2.0),
			SceneTreeTimer.SignalName.Timeout
		);

		Respawn();
	}

	private void Respawn()
	{
		Position = spawnPosition;
		health = 100;

		CurrentState = PlayerState.Respawning;

		GlobalHelper.Log("Player respawned!");

		CurrentState = PlayerState.Normal;

		GlobalHelper.Log("Player state changed to Normal");
	}

	public override void _Ready()
	{
		spawnPosition = Position;

        animationPlayer = GetNode<AnimationPlayer>("Attack");

        GlobalHelper.Log($"Player's added : {animationPlayer}");

        GlobalHelper.Log($"Player's Spawn: {spawnPosition}");
	}

	private void OnDamageCooldownTimeout()
	{
        CurrentState = PlayerState.Normal;

        GetNode<Timer>("InvincibilityFlashTimer").Stop();

        isFlashing = false;
        Modulate = new Color(1, 1, 1, 1);

        GlobalHelper.Log("Damage cooldown ended - Player is vulnerable");
    }

    private void OnInvincibilityFlashTimerTimeout()
    {
        isFlashing = !isFlashing;

        Modulate = isFlashing
            ? new Color(1, 1, 1, 0.3f)
            : new Color(1, 1, 1, 1);
    }

    private void Attack()
    {
        if (CurrentState == PlayerState.Dead ||
            CurrentState == PlayerState.Respawning)
        {
            GlobalHelper.Log(
                $"Attack ignored - Player state: {CurrentState}"
            );

            return;
        }

        if (attackCooldownRemaining > 0)
            return;

        attackCooldownRemaining = AttackCooldown;

        CurrentState = PlayerState.Attacking;
        attackDurationRemaining = AttackDuration;

        GlobalHelper.Log("Player state: Attacking");
        GlobalHelper.Log("Player attacks!");

        attackHitDelayRemaining = AttackHitDelay;

        attackHitApplied = false;
        animationPlayer.Play("Attack");
        GlobalHelper.Log("Player state: Attacking");
        GlobalHelper.Log("Player attack started!");

    }

    private void UpdateAttackArea()
    {
        Area2D attackArea = GetNode<Area2D>("AttackArea");

        attackArea.Position = facingDirection * 40.0f;
    }

}
