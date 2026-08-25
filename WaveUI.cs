using Godot;
using System;

public partial class WaveUI : CanvasLayer
{
	private WaveManager waveManager;

	private Label waveLabel;
	private Label enemiesLabel;
	private Label countdownLabel;
	private AnimationPlayer animationPlayer;
	private Label waveStartLabel;
	public override void _Ready()
	{
		waveStartLabel =
			GetNode<Label>(
				"../WaveStartLabel"
			);

		animationPlayer =
			GetNode<AnimationPlayer>(
                "../AnimationPlayer"
			);
		
		waveManager =
			GetTree().GetFirstNodeInGroup("wave_manager")
			as WaveManager;

		waveLabel =
			GetNode<Label>(
                "WavePanel/WaveContainer/WaveLabel"
			);

		enemiesLabel =
			GetNode<Label>(
                "WavePanel/WaveContainer/EnemiesLabel"
			);

		countdownLabel =
			GetNode<Label>(
			"WavePanel/WaveContainer/CountdownLabel"
		);

		if (waveManager == null)
		{
			GlobalHelper.Log("WaveManager not found!");
			return;
		}

		waveManager.WaveStarted += OnWaveStarted;
		waveManager.EnemiesChanged += OnEnemiesChanged;
		waveManager.WaveCountdown += OnWaveCountdown;

		UpdateUI();
		countdownLabel.Visible = false;
	}

	private void OnWaveStarted(
	int waveNumber,
	int enemiesToSpawn)
	{
		waveLabel.Text =
			$"WAVE {waveNumber} / {waveManager.TotalWaves}";

		enemiesLabel.Text =
			$"Enemies Remaining: {enemiesToSpawn}";

		countdownLabel.Visible = false;
	}

	private void OnEnemiesChanged(
	int enemiesRemaining)
	{
		enemiesLabel.Text =
			$"Enemies Remaining: {enemiesRemaining}";
	}

	private void UpdateUI()
	{
		waveLabel.Text =
			$"WAVE {waveManager.CurrentWave} / {waveManager.TotalWaves}";

		enemiesLabel.Text =
			$"Enemies Remaining: 0";
	}

	private void OnWaveCountdown(
	float secondsRemaining)
	{
		countdownLabel.Visible = true;

		countdownLabel.Text =
			$"NEXT WAVE IN: {Mathf.Ceil(secondsRemaining)}";
	}

}
