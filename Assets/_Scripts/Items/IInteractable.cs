using System;
using UnityEngine;

public interface IInteractable
{
    public void Interact(Character interactor);
    public void Highlight(bool shouldHighlight);
}
