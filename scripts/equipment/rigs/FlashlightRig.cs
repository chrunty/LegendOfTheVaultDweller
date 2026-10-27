using Godot;
using Godot.Collections;

[GlobalClass, Icon("res://addons/at-icons/node3d/torch.svg")]
public partial class FlashlightRig : BaseRig, ITool
{
	[Export] private Array<Light3D> lights = [];

	private bool IsOn = false;


	public void Action()
	{
		IsOn = !IsOn;
		SetLightVisibility(IsOn);
	}

	private void SetLightVisibility(bool active)
	{
		foreach (Light3D light in lights)
		{
			light.Visible = active;
		}
	}
}
