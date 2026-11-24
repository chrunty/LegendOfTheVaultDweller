using Godot;
using Godot.Collections;

[GlobalClass, Icon("res://addons/at-icons/node/box_wireframe.svg")]
public partial class ItemData : Resource
{
	// TODO: Finish working on ItemData system.
	[ExportCategory("Item Data")]
	[Export] public StringName Id { get; private set; } = "new_item";
	[Export] public string DisplayName { get; private set; } = "New Item";
	[Export(PropertyHint.MultilineText)] public string Description { get; private set; } = "New Description";
	[Export] public Texture2D Icon { get; private set; } = null;
	[Export] public PackedScene WorldScene { get; private set; } = null;
	[Export] public PackedScene HeldScene { get; private set; } = null;
	[Export] public Array<ItemTrait> Traits { get; private set; } = [];
	[Export] public int MaxStack { get; private set; } = 1;
	[Export] public float Weight { get; private set; } = 1f;
	[Export] public float Value { get; private set; } = 10f;


	public T GetTrait<T>() where T : ItemTrait
	{
		foreach (var trait in Traits)
		{
			if (trait is T match)
				return match;
		}
		return null;
	}
}
