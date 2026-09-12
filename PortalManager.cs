using Godot;
using System;

public partial class PortalManager : Node
{
	public static PortalManager Instance { get; private set; }
	[Export]
	public PortalConnection[] Connections = Array.Empty<PortalConnection>();
	[Export]
	public string CSVPath = "res://Resources/PortalConnections.data";

	public void LoadConnectionsFromCSV(string path)
	{
		var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);

		if (file == null)
		{
			
			GlobalHelper.Log($"Failed to open CSV: {path}");
			return;
		}

		// Skip header
		file.GetCsvLine();

		var connections = new System.Collections.Generic.List<PortalConnection>();

		while (!file.EofReached())
		{
			string[] row = file.GetCsvLine();

			if (row.Length < 2)
				continue;

			PortalConnection connection = new PortalConnection
			{
				PortalName = row[0],
				SceneName = row[1]
			};

			connections.Add(connection);
		}

		Connections = connections.ToArray();

		file.Close();

		GlobalHelper.Log($"Loaded {Connections.Length} portal connections.");
	}

	public override void _Ready()
	{
		Instance = this;

		LoadConnectionsFromCSV(CSVPath);
	}
}
