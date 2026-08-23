using Godot;
using System;
using Tutorial2;

public partial class Enemy : Area2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
		GlobalHelper.Log("Enemy Ready!");
	}

	private void OnBodyEntered(Node2D body)
	{
		GlobalHelper.Log($"Enemy detected: {body.Name}");

		if (body is IDamageable damageable)
		{
			damageable.TakeDamage(10);
		}
	}
}
