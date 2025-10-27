using System;
using System.Collections;
using UnityEngine;

public class LifeComponent : ILifeComponent
{
    private Character selfCharacter;
    private float currentHealth;
    
    private float _currentPhysicalResistance;
    private float _currentFireResistance;
    private float _currentWaterResistance;
    private float _currentIceResistance;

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
    public event Action<float, float> OnHealthChanged;

    
    public LifeComponent(float maxHealth = 50f, Character character = null)
    {
        MaxHealth = maxHealth;
        selfCharacter = character;
        Health = MaxHealth; 
        if (selfCharacter == null) return;
        _currentFireResistance = selfCharacter.CharacterConfig.fireResistance;
        _currentWaterResistance = selfCharacter.CharacterConfig.waterResistance;
        _currentIceResistance = selfCharacter.CharacterConfig.iceResistance;
        _currentPhysicalResistance = selfCharacter.CharacterConfig.physicalResistance;
    }

    public void SetDamage(float damage, DamageType projectileType)
    {
        switch (projectileType)
        {
            case DamageType.Physical:
                Health -= damage - damage * _currentPhysicalResistance;
                break;
            case DamageType.Fire:
                Health -= damage - damage * _currentFireResistance;
                break;
            case DamageType.Water:
                Health -= damage - damage * _currentWaterResistance;
                break;
            case DamageType.Ice:
                Health -= damage - damage * _currentIceResistance;
                break;
            case DamageType.Pure:
                Health -= damage;
                break;
        }
        OnHealthChanged?.Invoke(MaxHealth, Health);
        if (selfCharacter != null)
            Debug.Log("Character " + selfCharacter.name + " took damage: " + damage + ". Current Health: " + Health);
    }

    private void SetDeath()
    {
        Debug.Log("Character " + selfCharacter.name + " has died.");
        OnCharacterDeath?.Invoke(selfCharacter);
    }

    public void Heal(float amount)
    {
        Health += amount;
        OnHealthChanged?.Invoke(MaxHealth, Health);
        Debug.Log("Character " + selfCharacter.name + " was healed: " + amount + ". Current Health: " + Health);
    }

    public void TempStatIncrease(float amount, DamageType projectileType, float time)
    {
        if (selfCharacter)
        {
            selfCharacter.StartCoroutine(TempStatIncreaseCoroutine(amount, projectileType, time));
        }
    }

    public void StatIncrease(float amount, DamageType projectileType)
    {
        IncreaseStatForCurrentLife(amount, projectileType);
    }

    private IEnumerator TempStatIncreaseCoroutine(float amount, DamageType projectileType, float time)
    {
        IncreaseStatForCurrentLife(amount, projectileType);
        yield return new WaitForSeconds(time);
        IncreaseStatForCurrentLife(-amount, projectileType);
    }

    private void IncreaseStatForCurrentLife(float amount, DamageType projectileType)
    {
        switch (projectileType)
        {
            case DamageType.Physical:
                _currentPhysicalResistance += amount;
                break;
            case DamageType.Fire:
                _currentFireResistance  += amount;
                break;
            case DamageType.Water:
                _currentWaterResistance  += amount;
                break;
            case DamageType.Ice:
                _currentIceResistance  += amount;
                break;
        }
    }
}