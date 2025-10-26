using System;
using UnityEngine;

public class LifeComponent : ILifeComponent
{
    private Character selfCharacter;
    private float currentHealth;

    public float MaxHealth { get; private set; } = 50f; 

    public float Health
    {
        get => currentHealth;
        private set
        {
            currentHealth = value;
            if (currentHealth > MaxHealth)
                currentHealth = MaxHealth;
            if (currentHealth <= 0)
            {
                currentHealth = 0;
                SetDeath();
            }
        }
    }

    public event Action<Character> OnCharacterDeath;

    
    public LifeComponent(float maxHealth = 50f, Character character = null)
    {
        MaxHealth = maxHealth;
        selfCharacter = character;
        Health = MaxHealth; 
    }

    public void SetDamage(float damage, DamageType projectileType)
    {
        switch (projectileType)
        {
            case DamageType.Physical:
                Health -= damage - damage * selfCharacter.CharacterConfig.physicalResistance;
                break;
            case DamageType.Fire:
                Health -= damage - damage * selfCharacter.CharacterConfig.fireResistance;
                break;
            case DamageType.Water:
                Health -= damage - damage * selfCharacter.CharacterConfig.waterResistance;
                break;
            case DamageType.Ice:
                Health -= damage - damage * selfCharacter.CharacterConfig.iceResistance;
                break;
            case DamageType.Pure:
                Health -= damage;
                break;
        }
        Debug.Log("Character " + selfCharacter.name + " took damage: " + damage + ". Current Health: " + Health);
    }

    private void SetDeath()
    {
        Debug.Log("Character " + selfCharacter.name + " has died.");
        OnCharacterDeath?.Invoke(selfCharacter);
    }
}