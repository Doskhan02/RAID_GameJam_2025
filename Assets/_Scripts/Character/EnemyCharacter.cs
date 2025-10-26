using System;
using UnityEngine;

public class EnemyCharacter : Character
{
    [SerializeField] private AIState currentState;

    private float timeBetweenDamageCounter = 0;

    public override Character CharacterTarget => GameManager.Instance.CharacterFactory.Boss;


    public override void Update()
    {
        currentState = Vector3.Distance(CharacterTarget.transform.position, characterData.transform.position) <=
                       characterConfig.shootingDistance ? AIState.MakingDamage : AIState.MoveToTarget;
        switch (currentState)
        {
            case AIState.None:
                break;

            case AIState.MoveToTarget:
                Vector3 direction = CharacterTarget.transform.position - transform.position;
                direction.Normalize();
                MovementComponent.Move(direction);
                MovementComponent.Rotate(direction);
                break;

            case AIState.MakingDamage:
                if (timeBetweenDamageCounter <= 0)
                {
                    CharacterTarget.LifeComponent.SetDamage(characterConfig.damage, characterConfig.baseDamageType);
                    timeBetweenDamageCounter = characterConfig.timeBetweenDamageCounter;
                }
                if (timeBetweenDamageCounter > 0)
                    timeBetweenDamageCounter -= Time.deltaTime;
                break;
        }
    }
}

public enum AIState
{
    None,
    MoveToTarget,
    MakingDamage,
}
