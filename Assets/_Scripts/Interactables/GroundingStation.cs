using System;
using UnityEngine;
using UnityEngine.UI;

public class GroundingStation : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform ingredientTransform;
    private bool _isGrounding;
    private float _currentProgress;
    private float _currentGroundPerClick;
    
    [SerializeField] private Image progressBar;
    [SerializeField] private GameObject outlineObject;
    
    private Ingredient _currentIngredient;
    
    private void Start()
    {
        GameManager.Instance.OnGameEnd += OnGameEnd;
    }

    private void OnGameEnd()
    {
        _isGrounding = false;
        progressBar.fillAmount = 0;
        outlineObject.SetActive(false);
        if(_currentIngredient != null) Destroy(_currentIngredient.gameObject);
    }
    
    public void Interact(Character interactor)
    {
        if (interactor is not Player player) return;
        
        if (player.HandHeldIngredient != null)
        {
            var ingredient = player.HandHeldIngredient;
            if (ingredient.Type == IngredientType.Groundable)
            {
                SetIngredient(player.GetIngredient());
            }
        }
        else if(_currentIngredient != null)
        {
            Ground(player);
        }
    }

    public void Highlight(bool shouldHighlight)
    {
        if (outlineObject != null)
            outlineObject.SetActive(shouldHighlight);
    }

    private void SetIngredient(Ingredient ingredient)
    {
        _isGrounding = true;
        _currentProgress = 0;
        progressBar.fillAmount = 0;
        _currentGroundPerClick = ingredient.Config.defaultGroundPerClick;
        ingredient.transform.SetParent(ingredientTransform);
        ingredient.transform.localPosition = Vector3.zero;
        _currentIngredient = ingredient;
    }

    private void Ground(Player player)
    {
        _currentProgress += _currentGroundPerClick;
        Debug.Log("_currentProgress");
        if (_currentProgress >= 1)
        {
            var cutItem = Instantiate(_currentIngredient.Config.resultingIngredient, ingredientTransform);
            Destroy(_currentIngredient.gameObject);
            _currentIngredient = cutItem;
            _isGrounding = false;
            player.SetIngredientOwner(_currentIngredient);
            _currentIngredient.transform.SetParent(player.ObjectHeldTransform);
            _currentIngredient.transform.localPosition = Vector3.zero;
        }
    }

    private void Update()
    {
        if (_isGrounding)
        {
            _currentProgress -= 0.3f *  Time.deltaTime;
            if (_currentProgress <= 0) _currentProgress = 0;
            progressBar.fillAmount = _currentProgress;
        }
    }
}
