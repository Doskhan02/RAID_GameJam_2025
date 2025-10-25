using System;
using UnityEngine;

public class TrashCan : MonoBehaviour, IInteractable
{
    public event Action OnInteraction;
    public void Interact(Character interactor)
    {
        if (interactor is not Player player) return;
        
        if (player.HandHeldIngredient != null)
        {
            Destroy(player.GetIngredient().gameObject);
        }
    }
}
