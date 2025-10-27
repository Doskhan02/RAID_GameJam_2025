using System;
using UnityEngine;

public class Table : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform ingredientTransform;
    [SerializeField] private GameObject outlineObject;
    
    private Ingredient _currentIngredient;
    
    private void Start()
    {
        GameManager.Instance.OnGameEnd += OnGameEnd;
    }

    private void OnGameEnd()
    {
        outlineObject.SetActive(false);
        if(_currentIngredient != null) Destroy(_currentIngredient.gameObject);
    }
    
    public void Interact(Character interactor)
    {
        if (interactor is Player player)
        {
            if (player.HandHeldIngredient != null)
            {
                var ingredient = player.HandHeldIngredient;
                if (_currentIngredient == null)
                {
                    SetIngredient(player.GetIngredient());
                }
                else
                {
                    // Заменяем: игрок получает то, что на столе, и кладёт своё
                    var old = _currentIngredient;
                    _currentIngredient = null;
                    
                    // Кладём новый
                    SetIngredient(player.GetIngredient());

                    // Отдаем старый ингредиент игроку
                    player.SetIngredientOwner(old);
                    old.transform.SetParent(player.ObjectHeldTransform);
                    old.transform.localPosition = Vector3.zero;
                }
            }
            else if (_currentIngredient != null)
            {
                GiveIngredient(player);
            }
        }
    }

    public void Highlight(bool shouldHighlight)
    {
        if (outlineObject != null)
            outlineObject.SetActive(shouldHighlight);
    }

    private void SetIngredient(Ingredient ingredient)
    {
        ingredient.transform.SetParent(ingredientTransform);
        ingredient.transform.localPosition = Vector3.zero;
        _currentIngredient = ingredient;
    }

    private void GiveIngredient(Player player)
    {
        player.SetIngredientOwner(_currentIngredient);
        _currentIngredient.transform.SetParent(player.ObjectHeldTransform);
        _currentIngredient.transform.localPosition = Vector3.zero;
        _currentIngredient = null;
    }
}
