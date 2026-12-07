using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossCharacter : Character
{
    [SerializeField] private AIState currentState;
    
    [SerializeField] private Transform shootingPlace;
    [SerializeField] private Projectile projectilePrefab;
    
    private Character selfCharacter;

    private float timeBetweenDamageCounter = 0;
    
    public override Character CharacterTarget 
    { 
        get 
        { 
            Character target = null;
            float minDistance = float.MaxValue;
            List<Character> list = GameManager.Instance.CharacterFactory.ActiveCharacters;
            for (int i = 0; i < list.Count; i++) 
            {
                if (list[i].CharacterType != CharacterType.EnemyCharacter)
                    continue;
                float distanceBetween = Vector3.Distance(list[i].transform.position, transform.position);
                if (distanceBetween < minDistance)
                {
                    target = list[i];
                    minDistance = distanceBetween;
                }
            }

            return target;
        } 
    }

    // Update is called once per frame
    public override void Update()
    {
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
                if(CharacterTarget == null) return;
                var atDistance = Vector3.Distance(CharacterTarget.transform.position, characterData.transform.position)
                                 < characterConfig.shootingDistance;
                if (atDistance && timeBetweenDamageCounter <= 0)
                {
                    var projectile = Instantiate(projectilePrefab, shootingPlace.position, Quaternion.identity);
                    projectile.Initialize(CharacterTarget.transform, ProjectileType.FireShot, characterConfig.damage);
                    characterData.Animator?.SetTrigger("Attack");
                    timeBetweenDamageCounter = characterConfig.timeBetweenDamageCounter;
                }
                if (timeBetweenDamageCounter > 0)
                    timeBetweenDamageCounter -= Time.deltaTime;
                break;
        }
    }
}
