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


    public override void _Ready()
	{
		
	}

	public void SetHealth(float maxHealth, float currentHealth)
	{
		MaxHealth = maxHealth;
		CurrentHealth = currentHealth;
	}

	public void Damage(float damage)
	{
		if (IsDead)
			return;

		CurrentHealth -= damage;
	}

	public void Heal(float healAmount)
	{
		if (IsDead)
			return;

		CurrentHealth += healAmount;
	}

	public void Revive(float healthAmount = 1f)
	{
		if (!IsDead)
			return;

		CurrentHealth = healthAmount;
	}

	public void ResetHealth()
	{
		CurrentHealth = MaxHealth;
	}
}
