using System;
using UnityEngine;

public class SupplyBox : MonoBehaviour, IInteractable
{
    [SerializeField] private Ingredient ingredient;
    
    public event Action OnInteraction;
    
    public void Interact(Character interactor)
    {
        if (interactor is Player player)
        {
            if (player.HandHeldIngredient == null)
            {
                var go = Instantiate(ingredient);
                player.SetIngredientOwner(go);
                go.Initialize(player);
            }
        }
    }
}
