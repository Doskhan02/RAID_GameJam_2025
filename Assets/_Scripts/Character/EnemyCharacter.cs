using UnityEngine;

public class EnemyCharacter : Character
{
    [SerializeField] private AIState currentState;

    private Character selfCharacter;

    private float timeBetweenDamageCounter = 0;

    public override Character CharacterTarget => GameManager.Instance.CharacterFactory.Player;


    public override void Initialize()
    {
        base.Initialize();
        LifeComponent = new LifeComponent();
    }


    public override void Update()
    {
        switch (currentState)
        {
            case AIState.None:
                break;

            case AIState.MoveToTarget:
                Vector3 direction = CharacterTarget.transform.position - transform.position;
                direction.Normalize();
                MovementComponent.Move(direction);
                CharacterTarget.MovementComponent.Rotate(direction);
                break;

            case AIState.MakingDamage:
                if (Vector3.Distance(CharacterTarget.transform.position, characterData.transform.position) < 3 && timeBetweenDamageCounter <= 0)
                {
                    LifeComponent.SetDamage(characterConfig.damage);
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
