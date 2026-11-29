using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Cauldron : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject outlineObject;
    [SerializeField] private float mixTime;
    [SerializeField] private Ingredient fallbackMix;
    [SerializeField] private Image progressBar;
    [SerializeField] private GameObject indicator;
    private readonly List<Ingredient> _currentIngredientMix = new();
    private bool _isMixing = false;
    private Ingredient _resultingIngredient;

    private void Start()
    {
        if(GameManager.Instance == null) return;
        GameManager.Instance.OnGameStart += () => indicator.SetActive(true);
        GameManager.Instance.OnGameEnd += OnGameEnd;
        indicator.SetActive(false);
    }

    private void OnGameEnd()
    {
        indicator.SetActive(false);
        outlineObject.SetActive(false);
        _resultingIngredient = null;
        _isMixing = false;
        foreach (var ingredient in _currentIngredientMix)
        {
            Destroy(ingredient.gameObject);
        }
        _currentIngredientMix.Clear();
    }

    public void Interact(Character interactor)
    {
        if (_isMixing) return;
        if (interactor is not Player player) return;
        
        if (player.HandHeldIngredient != null)
        {
            var ingredient = player.HandHeldIngredient;
            if (ingredient.Type == IngredientType.Mixable)
            {
                AddToMix(player.GetIngredient());
            }

            if (ingredient.Type == IngredientType.PotionBase)
            {
                GetMixing(player );
            }
        }
    }

    public void Highlight(bool shouldHighlight)
    {
        if (outlineObject != null)
            outlineObject.SetActive(shouldHighlight);
    }

    private void GetMixing(Player player)
    {
        if (_resultingIngredient == null)  return;
        Destroy(player.GetIngredient().gameObject);
        var go = Instantiate(_resultingIngredient, player.ObjectHeldTransform);
        player.SetIngredientOwner(go);
        go.transform.localPosition = Vector3.zero;
        _resultingIngredient = null;
        progressBar.fillAmount = 0f;
    }

    private void AddToMix(Ingredient ingredient)
    {
        if(_currentIngredientMix.Contains(ingredient) || _currentIngredientMix.Count >= 2) return;
        ingredient.transform.SetParent(transform);
        ingredient.transform.localPosition = Vector3.zero;
        _currentIngredientMix.Add(ingredient);
        if (_currentIngredientMix.Count == 2)
        {
            ShowResultingMix();
            StartCoroutine(Brew());
        }
    }

    private void ShowResultingMix()
    {
        var ing1 = _currentIngredientMix[0];
        var ing2 = _currentIngredientMix[1];

        _resultingIngredient = FindResult(ing1, ing2) ?? FindResult(ing2, ing1) ?? fallbackMix;

        if (_resultingIngredient == fallbackMix)
        {
            Debug.LogWarning("No valid mix found, using fallback.");
        }
    }

    private Ingredient FindResult(Ingredient source, Ingredient target)
    {
        for (int i = 0; i < source.Config.mixableIngredients.Length; i++)
        {
            if (source.Config.mixableIngredients[i] == target.Config.ingredientName)
            {
                return source.Config.resultingIngredients[i];
            }
        }
        return null;
    }

    private IEnumerator Brew()
    {
        _isMixing = true;
        foreach (var ingredient in _currentIngredientMix)
        {
            Destroy(ingredient.gameObject);
            yield return null;
        }
        _currentIngredientMix.Clear();
        float timer = 0f; // Сколько времени прошло
        float totalTime = mixTime; // Общее время варки

        while (timer < totalTime)
        {
            timer += Time.deltaTime; // Увеличиваем прошедшее время
            float remainingTime = totalTime - timer; // Оставшееся время

            progressBar.fillAmount = timer / totalTime;
            yield return null;
        }

        // Убедимся, что прогресс-бар полностью заполнен в конце
        progressBar.fillAmount = 1f;
        
        _isMixing = false;
    }
}
