using Godot;
using System;

[GlobalClass]
public partial class PortalConnection : Resource
{
	[Export]
	public string PortalA = "Game_Level2";

	[Export]
	public string SceneA = "res://Game.tscn";

	[Export]
	public string PortalB = "Level2_Game";

	[Export]
	public string SceneB = "res://Level2.tscn";
}
