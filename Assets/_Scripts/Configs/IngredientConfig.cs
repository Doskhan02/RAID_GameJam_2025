using UnityEngine;

[CreateAssetMenu(fileName = "IngredientConfig", menuName = "Scriptable Objects/IngredientConfig")]
public class IngredientConfig : ScriptableObject
{
    public IngredientName name;
    [Header("Chopable")]
    public int chopAmount;
    public Ingredient resultingIngredient;
    
    [Header("Mixable")]
    public IngredientName[] mixableIngredients;
    public Ingredient[] resultingIngredients;

    [Header("Groundable")] public float defaultGroundPerClick;
}

public enum IngredientName
{
    None,
    Mint,
    Blood,
}
