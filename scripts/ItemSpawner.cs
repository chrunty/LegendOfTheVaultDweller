using Godot;

[GlobalClass, Icon("res://addons/at-icons/node3d/arrow_down_from_line.svg")]
public partial class ItemSpawner : Node3D
{
	[Export] public ItemData ItemData { get; private set; } = null;
	[Export] public float SpawnInterval { get; private set; } = 0.5f;
	[Export] private bool active = true;


	public override void _Ready()
	{
		StartSpawning();
	}

	private async void StartSpawning()
	{
		while (active)
		{
			await ToSignal(GetTree().CreateTimer(SpawnInterval), "timeout");
			SpawnItem();
		}
	}

	private void SpawnItem()
	{
		if (ItemData == null)
			return;

		Node3D item = ItemData.WorldScene.Instantiate() as Node3D;
		if (item != null)
		{
			Vector3 rotation = new Vector3(
				(float)GD.RandRange(0, Mathf.Tau),
				(float)GD.RandRange(0, Mathf.Tau),
				(float)GD.RandRange(0, Mathf.Tau)
			);
			item.Rotation = rotation;
			AddChild(item);
		}
	}
}
