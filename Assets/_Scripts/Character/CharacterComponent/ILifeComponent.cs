using System;

public interface ILifeComponent
{
    public event Action<Character> OnCharacterDeath;
    public event Action<float, float> OnHealthChanged;

    float MaxHealth { get; }
    float Health { get; }

    public void SetDamage(float damage, DamageType projectileType);
    public void Heal(float amount);
    public void TempStatIncrease(float amount, DamageType projectileType, float time);
    public void StatIncrease(float amount, DamageType projectileType);
    
}

public enum DamageType
{
    Pure,
    Physical,
    Fire,
    Water,
    Ice
}
