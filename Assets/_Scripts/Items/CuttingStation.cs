using System;
using System.Collections;
using UnityEngine;

public class CuttingStation : MonoBehaviour, IInteractable
{
    private float _currentChopingProgress;
    private bool _isCutting;
    private float _cuttingProgress;
    public event Action OnInteraction;
    public void Interact(Character interactor)
    {
        if (interactor is Player player)
        {
            if (player.HandHeldIngredient != null)
            {
                var ingredient = player.HandHeldIngredient;
                if (ingredient.Type == IngredientType.Choppable && !_isCutting)
                {
                    StartCoroutine(Choping(ingredient));
                }
            }
        }
    }

    private IEnumerator Choping(int chopAmount)
    {
        
    }
}
