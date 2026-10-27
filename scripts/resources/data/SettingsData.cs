using Godot;

[GlobalClass, Icon("res://addons/at-icons/node/cog.svg")]
public partial class SettingsData : Resource
{
	[ExportGroup("Camera Values")]
	[Export] public float MouseSensitivity  { get; private set; } = 0.003f;
	[Export] public float MaxPitch  { get; private set; } = 60f;
	[Export] public float MinPitch  { get; private set; } = -55f;
	[Export] public float FirstPersonFov { get; private set; } = 65f;
	[Export] public float ThirdPersonFov { get; private set; } = 55f;
}
