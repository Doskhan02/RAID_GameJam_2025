using System;
using UnityEngine;

public class TrashCan : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject outlineObject;
    public void Interact(Character interactor)
    {
        if (interactor is not Player player) return;
        
        if (player.HandHeldIngredient != null)
        {
            Destroy(player.GetIngredient().gameObject);
        }
    }
    public void Highlight(bool shouldHighlight)
    {
        if (outlineObject != null)
            outlineObject.SetActive(shouldHighlight);
    }
}
