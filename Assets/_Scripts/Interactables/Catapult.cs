using System;
using System.Collections.Generic;
using UnityEngine;

public class Catapult : MonoBehaviour, IInteractable
{
    [SerializeField] private CatapultAnimation shootingAnimation;
    [SerializeField] private GameObject outlineObject;
    [SerializeField] private bool animationBlocks = false;
    
    private bool _isShooting;
    private bool _animationActive;
    private Ingredient _cachedIngredient;
    
    private void Start()
    {
        GameManager.Instance.OnGameEnd += () => outlineObject.SetActive(false);
    }
    
    public void Interact(Character interactor)
    {
        if (interactor is Player player)
        {
            if (player.HandHeldIngredient != null)
            {
                var ingredient = player.HandHeldIngredient;
                if (ingredient.Type == IngredientType.Potion && !_isShooting)
                {
                    ShootPotion(player.GetIngredient());
                }
            }
        }
    }

    public void Highlight(bool shouldHighlight)
    {
        if (outlineObject != null)
            outlineObject.SetActive(shouldHighlight);
    }

    private void ShootPotion(Ingredient ingredient)
    {
        if (animationBlocks)
        {
            if (_animationActive) return;
            
            if (shootingAnimation != null)
            {
                _cachedIngredient = ingredient;
                shootingAnimation.OnPotionDelivered += ApplyPotionEffectOnAnimationEnd;
                shootingAnimation.SetPotion(ingredient.gameObject);
                shootingAnimation.StartAnimation(GameManager.Instance.Spawner.GetBossCharacter().transform.position);
                _animationActive = true;
            }
        }
        else
        {
            ApplyPotionEffect(ingredient);
            shootingAnimation.EndAnimation();
            shootingAnimation.SetPotion(ingredient.gameObject);
            shootingAnimation.StartAnimation(GameManager.Instance.Spawner.GetBossCharacter().transform.position);
        }
    }

    private void ApplyPotionEffectOnAnimationEnd()
    {
        if (_cachedIngredient != null)
        {
            ApplyPotionEffect(_cachedIngredient);
        }
        if (shootingAnimation != null)
        {
            shootingAnimation.OnPotionDelivered -= ApplyPotionEffectOnAnimationEnd;
        }
    }

    private ILifeComponent GetBossLifeComponent()
    {
        if (GameManager.Instance == null) return null;
        if (GameManager.Instance.Spawner == null) return null;
        Character boss = GameManager.Instance.Spawner.GetBossCharacter();
        
        if (boss == null) return null;

        return boss.LifeComponent;
    }
    
    
    
    private void ApplyPotionEffect(Ingredient ingredient)
    {
        ILifeComponent lifeComponent = GetBossLifeComponent();

        if (lifeComponent == null) return; // Ранний выход
        
        switch (ingredient.Config.potionType)
        {
            case PotionType.Heal:
                ApplyHeal(lifeComponent, ingredient.Config);
                break;
            case PotionType.PhysicalResIncrease:
                ApplyResistanceIncrease(lifeComponent, ingredient.Config, DamageType.Physical);
                break;
            case PotionType.FireResIncrease:
                ApplyResistanceIncrease(lifeComponent, ingredient.Config, DamageType.Fire);
                break;
            case PotionType.WaterResIncrease:
                ApplyResistanceIncrease(lifeComponent, ingredient.Config, DamageType.Water);
                break;
            case PotionType.IceResIncrease:
                ApplyResistanceIncrease(lifeComponent, ingredient.Config, DamageType.Ice);
                break;
        }
        
        Destroy(ingredient.gameObject);
        
        _animationActive = false;
        
        Debug.Log("[Catapult] Applying potion effect");
    }

    private void ApplyHeal(ILifeComponent lifeComponent, IngredientConfig config)
    {
        lifeComponent.Heal(config.amount);
    }

    private void ApplyResistanceIncrease(ILifeComponent lifeComponent, IngredientConfig config, DamageType damageType)
    {
        if (config.isInstant)
        {
            lifeComponent.StatIncrease(config.amount, damageType);
        }
        else
        {
            lifeComponent.TempStatIncrease(config.amount, damageType, config.duration);
        }
    }
    
}
