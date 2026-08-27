using Godot;
using System;

public partial class PortalDatabase : Resource
{
	[Export]
	public PortalConnection[] Connections = Array.Empty<PortalConnection>();
}
