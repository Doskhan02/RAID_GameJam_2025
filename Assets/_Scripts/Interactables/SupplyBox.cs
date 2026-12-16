using System;
using UnityEngine;

public class SupplyBox : MonoBehaviour, IInteractable
{
    [SerializeField] private Ingredient ingredient;
    [SerializeField] private GameObject outlineObject;
    
    private void Start()
    {
        GameManager.Instance.OnGameEnd += () => outlineObject.SetActive(false);
    }
    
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

    public void Highlight(bool shouldHighlight)
    {
        if (outlineObject != null)
            outlineObject.SetActive(shouldHighlight);
    }
}
