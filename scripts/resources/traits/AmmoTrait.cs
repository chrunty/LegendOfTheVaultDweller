using Godot;

[GlobalClass, Icon("res://addons/at-icons/node/tag.svg")]
public partial class AmmoTrait : ItemTrait
{
	[Export] public float DamageModifier { get; private set; } = 1.0f;
	[Export] public float ArmorClassModifier { get; private set; } = 0.0f;
	[Export] public float DamageResistanceMultiplier { get; private set; } = 1.0f;
	[Export] public PackedScene ProjectileScene { get; private set;} = null;
	[Export] public ArrayMesh ProjectileMesh { get; private set; } = null;
	[Export] public PackedScene ImpactEffectScene { get; private set; } = null;
	[Export] public float InitialSpeed { get; private set; } = 800f;
	[Export] public float LifeTime { get; private set; } = 3f;
}
