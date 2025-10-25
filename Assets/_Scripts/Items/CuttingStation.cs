using System;
using System.Collections;
using UnityEngine;

public class CuttingStation : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform ingredientTransform;
    private bool _isCutting;
    private int _cuttingProgress;
    private int _targetCutAmount;
    private Ingredient _currentIngredient;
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
                    SetIngredient(player.GetIngredient());
                }
            }
            else
            {
                GiveIngredient(player);
            }
        }
    }

    private void SetIngredient(Ingredient ingredient)
    {
        _isCutting = true;
        _cuttingProgress = 0;
        _targetCutAmount = ingredient.Config.chopAmount;
        ingredient.transform.SetParent(ingredientTransform);
        ingredient.transform.localPosition = Vector3.zero;
        _currentIngredient = ingredient;
    }

    private void Cut()
    {
        _cuttingProgress++;
        if (_cuttingProgress >= _targetCutAmount)
        {
            var cutItem = Instantiate(_currentIngredient.Config.resultingIngredient, ingredientTransform);
            Destroy(_currentIngredient.gameObject);
            _currentIngredient = cutItem;
            _isCutting = false;
        }

        Debug.Log("cut");
    }

    private void GiveIngredient(Player player)
    {
        if (player.HandHeldIngredient != null || _currentIngredient == null) return;
        if (_cuttingProgress < _targetCutAmount)
        {
            Cut();
            return;
        }
        
        player.SetIngredientOwner(_currentIngredient);
        _currentIngredient.transform.SetParent(player.ObjectHeldTransform);
        _currentIngredient.transform.localPosition = Vector3.zero;
    }
}
