using UnityEngine;

[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Scriptable Objects/PlayerConfig")]
public class CharacterConfig : ScriptableObject
{
    public float speed;
    public float rotateSmooth;
    public float maxHealth;
    public float damage;
    public float shootingDistance;
    public float timeBetweenDamageCounter;
    public float interactionDistance;
    public float interactionBoxWidth;
    public float interactionBoxHeight;
    public float interactionBoxDepth;

    public float physicalResistance;
    public float fireResistance;
    public float waterResistance;
    public float iceResistance;
    
    public DamageType baseDamageType;
    public int score;
}
