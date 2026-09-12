using Godot;
using System;

public partial class Portal : Area2D
{
	[Export]
	public string TargetScene = "res://Level2.tscn";
	[Export]
	public string PortalID = "";
	public override void _Ready()
	{
		var connections = PortalManager.Instance.Connections;

		foreach (var connection in connections)
		{
			GlobalHelper.Log(
				$"{connection.PortalName} -> {connection.SceneName}"
			);
		}

		BodyEntered += OnBodyEntered;

		if (string.IsNullOrEmpty(TargetScene))
		{
			GlobalHelper.Log("Portal has no TargetScene assigned!");
			return;
		}
	}

	private void OnBodyEntered(Node2D body)
	{
		GlobalHelper.Log($"Portal detected: {body.Name}");

		if (body is Player1 player)
		{
			GetTree().ChangeSceneToFile(TargetScene);
		}	

	}
}
