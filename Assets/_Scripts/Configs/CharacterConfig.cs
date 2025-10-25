using UnityEngine;

[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Scriptable Objects/PlayerConfig")]
public class CharacterConfig : ScriptableObject
{
    public float speed;
    public float maxHealth;
    public float damage;
    public float timeBetweenDamageCounter;
    public float interactionDistance;
    public float interactionAngle;
    public float interactionBoxWidth;
    public float interactionBoxHeight;
    public float interactionBoxDepth;
}
