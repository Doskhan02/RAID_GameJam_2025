using System;
using UnityEngine;

public class Catapult : MonoBehaviour, IInteractable
{
    private void Start()
    {
        GameManager.Instance.OnGameEnd += OnGameEnd;
    }
    
    public event Action OnInteractSuccess;

    private void OnGameEnd()
    {
        outlineObject.SetActive(false);
    }

    [SerializeField] private GameObject outlineObject;
    private bool _isShooting;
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
                    OnInteractSuccess?.Invoke();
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
        ILifeComponent lifeComponent = GameManager.Instance?.CharacterFactory?.Boss?.LifeComponent;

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
