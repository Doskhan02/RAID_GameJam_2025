using System;
using UnityEngine;

public interface IInteractable
{
    public event Action OnInteraction;
    public void Interact(Character interactor);
}
