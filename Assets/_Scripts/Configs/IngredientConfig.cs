using UnityEngine;

[CreateAssetMenu(fileName = "IngredientConfig", menuName = "Scriptable Objects/IngredientConfig")]
public class IngredientConfig : ScriptableObject
{
    public IngredientName ingredientName;
    [Header("Chopable")]
    public int chopAmount;
    public Ingredient resultingIngredient;
    
    [Header("Mixable")]
    public IngredientName[] mixableIngredients;
    public Ingredient[] resultingIngredients;

    [Header("Groundable")] public float defaultGroundPerClick;

    [Header("Potion")] 
    public bool isInstant;
    public PotionType potionType;
    public float amount;
    public float duration;
}

public enum IngredientName
{
    None,
    Mint,
    Blood,
}

public enum PotionType
{
    None = 0,
    Heal,
    FireResIncrease,
    PhysicalResIncrease,
    WaterResIncrease,
    IceResIncrease,
}
