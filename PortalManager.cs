using Godot;
using System;

public partial class PortalManager : Node
{
	[Export]
	public PortalConnection[] Connections = Array.Empty<PortalConnection>();
}
