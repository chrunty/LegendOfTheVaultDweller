using Godot;

[GlobalClass, Icon("res://addons/at-icons/node/tag.svg")]
public partial class ConditionTrait : ItemTrait
{
	[Export] public float MaxCondition { get; private set; } = 100;
	
	
	public override bool HasState => true;
    public override void InitState(ItemState item) => item.Condition = MaxCondition;

	public void SetCondition(ItemState item, float cnd)
	{
		if (cnd <= 0 || cnd > MaxCondition)
			item.Condition = MaxCondition;
		else if (cnd > 0 || cnd <= MaxCondition)
			item.Condition = cnd;
	}

	public void Damage(ItemState item, float amount)
	{
		if (item.Condition == 0)
			return;

		item.Condition -= amount;
		if (item.Condition < 0)
			item.Condition = 0;
	}

	public void Repair(ItemState item, float amount)
	{
		if (item.Condition == MaxCondition)
			return;

		item.Condition += amount;
		if (item.Condition > MaxCondition)
			item.Condition = MaxCondition;
	}

	public bool IsBroken(ItemState item) => item.Condition == 0;
}
