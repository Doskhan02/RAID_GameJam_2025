using System;
using UnityEngine;

public class EnemyCharacter : Character
{
    [SerializeField] private AIState currentState;
    [SerializeField] private int prefabIndex;

    private float timeBetweenDamageCounter = 0;
    
    public int PrefabIndex
    {
        get => prefabIndex;
        set => prefabIndex = value;
    }

    public override Character CharacterTarget => GameManager.Instance.Spawner.GetBossCharacter();


    public override void Update()
    {
        if (!_isInitialized) return;

        if (CharacterTarget != null && characterData != null)
        {
            currentState = Vector3.Distance(CharacterTarget.transform.position, characterData.transform.position) <=
                           characterConfig.shootingDistance ? AIState.MakingDamage : AIState.MoveToTarget;
        }
        else currentState = AIState.None;
        
        switch (currentState)
        {
            case AIState.None:
                break;

            case AIState.MoveToTarget:
                Vector3 direction = CharacterTarget.transform.position - transform.position;
                var cachedPosition = transform.position;
                
                direction.Normalize();
                MovementComponent.Move(direction);
                MovementComponent.Rotate(direction);
                
                if(!characterData.Controller.isGrounded) MovementComponent.Gravity();
                
                var speed = (cachedPosition - transform.position).magnitude / Time.deltaTime;
                
                if (characterData.Animator) 
                    characterData.Animator.SetFloat("Speed", speed);
                break;

            case AIState.MakingDamage:
                if (timeBetweenDamageCounter <= 0)
                {
                    characterData.Animator?.SetTrigger("Attack");
                    CharacterTarget.LifeComponent.SetDamage(characterConfig.damage, characterConfig.baseDamageType);
                    timeBetweenDamageCounter = characterConfig.timeBetweenDamageCounter;
                }
                if (timeBetweenDamageCounter > 0)
                    timeBetweenDamageCounter -= Time.deltaTime;
                break;
        }

        if (transform.position.y < -20)
        {
            LifeComponent.SetDamage(CharacterConfig.maxHealth, DamageType.Pure);
        }
    }
}

public enum AIState
{
    None,
    MoveToTarget,
    MakingDamage,
}
