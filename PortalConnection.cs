using Godot;
using System;

[GlobalClass]
public partial class PortalConnection : Resource
{
	[Export]
	public string PortalName { get; set; }

	[Export]
	public string SceneName { get; set; }
}
