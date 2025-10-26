using System;

public interface ILifeComponent
{
    public event Action<Character> OnCharacterDeath;

    float MaxHealth { get; }
    float Health { get; }

    public void SetDamage(float damage, DamageType projectileType);
}

public enum DamageType
{
    Pure,
    Physical,
    Fire,
    Water,
    Ice
}
