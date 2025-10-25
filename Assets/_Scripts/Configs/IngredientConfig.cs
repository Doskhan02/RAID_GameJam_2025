using UnityEngine;

[CreateAssetMenu(fileName = "IngredientConfig", menuName = "Scriptable Objects/IngredientConfig")]
public class IngredientConfig : ScriptableObject
{
    public int chopAmount;
    public Ingredient resultingIngredient;
}
