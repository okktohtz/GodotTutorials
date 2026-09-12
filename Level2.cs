using Godot;
using System;

public partial class Level2 : Node2D
{
	public override void _Ready()
	{

		var connections = PortalManager.Instance.Connections;
		
		Marker2D spawnPoint = GetNode<Marker2D>("SpawnPoint");

		Player1 player = GetNode<Player1>("Player1");

		player.GlobalPosition = spawnPoint.GlobalPosition;

		GlobalHelper.Log(
			$"Player spawned at {player.GlobalPosition}"
		);

	}
}
