using UnityEngine;

public class Ingredient : MonoBehaviour
{
    [SerializeField] private IngredientType type;
    [SerializeField] private IngredientConfig config;
    
    public IngredientConfig Config => config;
    public IngredientType Type => type;

    private void Start()
    {
        GameManager.Instance.OnGameEnd += () => Destroy(gameObject);
    }
    
    public void Initialize(Player owner)
    {
        transform.SetParent(owner.ObjectHeldTransform);
        transform.localPosition = Vector3.zero;
        switch (type)
        {
            case IngredientType.Choppable:
                break;
            case IngredientType.Cookable:
                break;
            case IngredientType.Groundable:
                break;
            case IngredientType.Mixable:
                break;
            case IngredientType.PotionBase:
                break;
            case IngredientType.Potion:
                break;
        }
    }
}

public enum IngredientType
{
    None,
    Choppable,
    Cookable,
    Groundable,
    Mixable,
    PotionBase,
    Potion,
}
