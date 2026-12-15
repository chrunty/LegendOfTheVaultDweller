using Godot;

[GlobalClass, Icon("res://addons/at-icons/node3d/heart.svg")]
public partial class HealthHitBoxRig : BaseRig
{
	[Export] private Area3D[] bodyParts = [];
	public float MaxHealth { get; private set; } = 100;
	public float CurrentHealth
	{
		get => _currentHealth;
		private set
		{
			_currentHealth = value;
			if (_currentHealth <= 0f)
				_currentHealth = 0f;
			else if (_currentHealth > MaxHealth)
				_currentHealth = MaxHealth;
		}
	}
	public bool IsDead => CurrentHealth <= 0f;

	private float _currentHealth = 100f;


	public void SetHealth(float maxHealth, float currentHealth)
	{
		MaxHealth = maxHealth;
		CurrentHealth = currentHealth;
		EventBus.Instance.EmitSignal(EventBus.SignalName.HealthUpdated, CurrentHealth, MaxHealth);
	}

	public void Damage(float damage)
	{
		if (IsDead)
			return;

		CurrentHealth -= damage;
		EventBus.Instance.EmitSignal(EventBus.SignalName.HealthUpdated, CurrentHealth, MaxHealth);

		if (IsDead)
			EventBus.Instance.EmitSignal(EventBus.SignalName.PlayerDied);
	}

	public void Heal(float healAmount)
	{
		if (IsDead)
		{
			EventBus.Instance.EmitSignal(EventBus.SignalName.PlayerDied);
			return;
		}

		CurrentHealth += healAmount;
		EventBus.Instance.EmitSignal(EventBus.SignalName.HealthUpdated, CurrentHealth, MaxHealth);
	}

	public void Revive(float healthAmount = 1f)
	{
		if (!IsDead)
			return;

		CurrentHealth = healthAmount;
		EventBus.Instance.EmitSignal(EventBus.SignalName.HealthUpdated, CurrentHealth, MaxHealth);
	}

	public void ResetHealth()
	{
		CurrentHealth = MaxHealth;
		EventBus.Instance.EmitSignal(EventBus.SignalName.HealthUpdated, CurrentHealth, MaxHealth);
	}
}
