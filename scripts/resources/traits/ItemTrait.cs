using Godot;

[GlobalClass, Icon("res://addons/at-icons/node/tag.svg")]
public partial class ItemTrait : Resource
{
	public virtual bool HasState => false;
    public virtual void InitState(ItemState state) {}
}