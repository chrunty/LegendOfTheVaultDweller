using System;
using Godot;

[GlobalClass, Icon("res://addons/at-icons/node/cog.svg")]
public partial class CharacterData : Resource
{
	[ExportGroup("Character Values")]
	[Export] public StringName Id { get; private set; } = "player";
	[Export] public string Name = "NPC";
	[Export] public float MaxHealth { get; private set; } = 100f;

	[ExportGroup("Movement Values")]
	[Export] public float MoveSpeed { get; private set; } = 5.0f;
	[Export] public float Acceleration { get; private set; } = 45.0f;
	[Export] public float Deceleration { get; private set; } = 45.0f;
	[Export] public float CrouchMultiplier  { get; private set; } = 0.75f;
	[Export] public float SprintMultiplier  { get; private set; } = 1.25f;
	[Export] public float CrouchTransitionSpeed  { get; private set; } = 10.0f;
	[Export] public float JumpForce  { get; private set; } = 4.5f;
	[Export] public float RagdollMultiplier  { get; private set; } = 0.95f;
	[Export] public float HolsterTimeInSeconds { get; private set; } = 0.5f;

	public float CurrentHealth { get; private set; } = -1;
	public bool IsDead { get; private set; } = false;
	

	public void InitInstance(float currentHealth = -1) => CurrentHealth = currentHealth;

	public void SetCurrentHealth(float currentHealth)
	{
		if (currentHealth == -1)
			CurrentHealth = MaxHealth;
		else
			CurrentHealth = currentHealth;
	}

	public void Damage(float amount)
	{
		CurrentHealth -= amount;
		if (CurrentHealth <= 0)
			IsDead = true;
	}

	public void Heal(float amount)
	{
		CurrentHealth += amount;
		if (CurrentHealth > MaxHealth)
			CurrentHealth = MaxHealth;
	}
}
