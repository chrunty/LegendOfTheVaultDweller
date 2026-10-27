using Godot;

[GlobalClass, Icon("res://addons/at-icons/node/tag.svg")]
public partial class ConditionTrait : ItemTrait
{
	[Export] public int MaxCondition { get; private set; } = 100;
}
