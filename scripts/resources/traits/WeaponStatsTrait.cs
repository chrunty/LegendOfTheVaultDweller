using System;
using Godot;

[GlobalClass, Icon("res://addons/at-icons/node/tag.svg")]
public partial class WeaponStatsTrait : ItemTrait
{
    [Export] public int MinDamage { get; private set; } = 1;
    [Export] public int MaxDamage { get; private set; } = 10;
    [Export] public float AttackSpeed { get; private set; } = 1.0f;
    [Export] public float Range { get; private set; } = 1.0f;
    [Export] public int StrengthRequirement { get; private set; } = 3;
    [Export] public bool TwoHanded { get; private set; } = false;
    [Export] public bool Automatic { get; private set; } = false;
    
    public bool IsEquipped { get; private set; } = false;

    
    public int CalculateDamage()
    {
        Random rand = new();
        int damage = rand.Next(MinDamage, MaxDamage + 1);
        return damage;
    }


    public void SetEquipped(bool state) => IsEquipped =  true;
}