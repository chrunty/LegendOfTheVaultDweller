using Godot;

[GlobalClass, Icon("res://addons/at-icons/node/tag.svg")]
public partial class ConditionTrait : ItemTrait
{
	[Export] public float MaxCondition { get; private set; } = 100;
	
	public float CurrentCondition { get; private set; } = -1;
	public bool IsBroken { get; private set; } = false;


	public void InitInstance(float cnd = -1) => SetCurrentCondition(cnd);

	public void SetCurrentCondition(float cnd)
	{
		if (cnd == -1)
			CurrentCondition = MaxCondition;
		else
			CurrentCondition = cnd;
	}

	public void Damage(float amount)
	{
		CurrentCondition -= amount;
		if (CurrentCondition <= 0)
			IsBroken = true;
	}

	public void Repair(float amount)
	{
		CurrentCondition += amount;
		if (CurrentCondition > MaxCondition)
			CurrentCondition = MaxCondition;
	}
}
