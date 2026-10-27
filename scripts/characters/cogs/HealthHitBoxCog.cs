using Godot;

[GlobalClass, Icon("res://addons/at-icons/node3d/heart.svg")]
public partial class HealthHitBoxCog : Area3D
{
	[ExportCategory("Needs to be Area3D")]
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
