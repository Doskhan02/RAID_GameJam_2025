using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Character : MonoBehaviour
{
    [SerializeField]
    private CharacterType characterType;

    [SerializeField]
    protected CharacterData characterData;
    [SerializeField]
    protected CharacterConfig characterConfig;

    public virtual Character CharacterTarget {  get; }
    public CharacterType CharacterType => characterType;
    public CharacterData CharacterData => characterData;
    public CharacterConfig CharacterConfig => characterConfig;
    protected IMovementComponent MovementComponent;
    public ILifeComponent LifeComponent;
    
    protected bool _isInitialized = false;

    public virtual void Initialize()
    {
        MovementComponent = new PlayerMovementComponent(characterConfig, characterData);
        LifeComponent = new LifeComponent(CharacterConfig.maxHealth, this);
        _isInitialized = true;
    }

    public abstract void Update();

    public virtual void DeInitialize()
    {
        _isInitialized = false;
        MovementComponent = null;
        LifeComponent = null;
    }
}

public enum CharacterType
{
    None = 0,
    Player = 1,
    EnemyCharacter = 2,
    AllyCharacter = 3
}