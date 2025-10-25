using UnityEngine;
using UnityEngine.Serialization;

public class Player : Character
{
    [SerializeField] private Transform objectHeldTransform;
    private bool _isInitialized;
    
    private IMovementComponent _movementComponent;
    private Vector3 _moveDirection;
    private InputSystem_Actions _inputActions;
    private Ingredient _handHeldIngredient;
    private IInteractable _closestInteractable;
    
    public Ingredient HandHeldIngredient => _handHeldIngredient;
    public Transform ObjectHeldTransform => objectHeldTransform;

    public override void Initialize()
    {
        _movementComponent = new PlayerMovementComponent(characterConfig, characterData);
        _inputActions = new InputSystem_Actions();
        _inputActions.Enable();
        _handHeldIngredient = null;
        _isInitialized = true;
    }

    public void SetIngredientOwner(Ingredient ingredient)
    {
        if (_handHeldIngredient == null)
        {
            _handHeldIngredient = ingredient;
        }
    }

    private void Start()
    {
        Initialize();
    }
    
    private Vector2 MovementVector()
    {
        return _inputActions.Player.Move.ReadValue<Vector2>();
    }

    private bool Interact()
    {
        return _inputActions.Player.Interact.IsPressed();
    }

    public bool IsCutting()
    {
        return _inputActions.Player.Jump.WasCompletedThisFrame();
    }

    public override void Update()
    {
        if (!_isInitialized) return;
        if (_isOccupied) return;
        
        _moveDirection.x = MovementVector().x;
        _moveDirection.z = MovementVector().y;
        
        // Only move if there's significant input
        if (_moveDirection.magnitude > 0.1f)
        {
            _movementComponent.Move(_moveDirection);
            _movementComponent.Rotate(_moveDirection);
        }
        if (characterData.Animator) characterData.Animator.SetBool("IsWalking", _moveDirection.magnitude > 0.1f);
        if (Interact())
        {
            var interactable = CheckForInteractables();
            if (interactable != null)
            {
                interactable.Interact(this);
            }
        }
        
    }

    private IInteractable CheckForInteractables()
    {
        // Получаем позицию игрока
        Vector3 playerPosition = transform.position;
        // Получаем направление "вперед" от игрока (обычно это transform.forward)
        Vector3 forwardDirection = transform.forward;
        
        Vector3 sphereCenter = playerPosition + forwardDirection * (CharacterConfig.interactionDistance * 0.7f);

        Collider[] hitColliders = Physics.OverlapSphere(sphereCenter, CharacterConfig.interactionDistance * 0.3f);
        IInteractable closestInteractable = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider col in hitColliders)
        {
            // Проверяем, что объект реализует IInteractable
            IInteractable interactable = col.GetComponent<IInteractable>();
            if (interactable == null) continue;

            // Проверяем угол: находится ли объект в "передней" зоне
            Vector3 directionToCollider = (col.bounds.center - playerPosition).normalized; // Используем центр bounds для более точного направления
            float angle = Vector3.Angle(forwardDirection, directionToCollider);

            if (angle <= CharacterConfig.interactionAngle * 0.5f) // Угол от центра вперед, поэтому делим угол пополам
            {
                float distance = Vector3.Distance(playerPosition, col.bounds.center);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestInteractable = interactable;
                }
            }
        }

        // Рисуем гизмо зоны проверки (только в редакторе, когда объект выбран)
        #if UNITY_EDITOR
        // Рисуем конус угла обзора (упрощенно, как сектор)
        // Это не стандартный гизмо, но можно нарисовать лучи по краям угла
        Vector3 leftDirection = Quaternion.Euler(0, -CharacterConfig.interactionAngle * 0.5f, 0) * forwardDirection;
        Vector3 rightDirection = Quaternion.Euler(0, CharacterConfig.interactionAngle * 0.5f, 0) * forwardDirection;
        Debug.DrawRay(playerPosition, leftDirection * CharacterConfig.interactionDistance, Color.yellow);
        Debug.DrawRay(playerPosition, rightDirection * CharacterConfig.interactionDistance, Color.yellow);
        // Рисуем сферу для приблизительной визуализации зоны
        //UnityEditor.Handles.color = new Color(0, 1, 1, 0.1f); // Прозрачный бирюзовый
        //UnityEditor.Handles.DrawSolidArc(playerPosition, Vector3.up, leftDirection, CharacterConfig.interactionAngle, CharacterConfig.interactionDistance * 0.7f);
        #endif

        // Если нужен визуальный гизмо сферы
        Debug.DrawRay(playerPosition, forwardDirection * CharacterConfig.interactionDistance, closestInteractable != null ? Color.green : Color.red);

        // Пример: визуализация центра сферы (где ищем)
        Debug.DrawRay(sphereCenter, Vector3.up * 0.1f, Color.cyan); // Маленький луч вверх от центра сферы

        // Возвращаем ближайший объект или null
        if (closestInteractable != null)
        {
            Debug.Log($"Found closest interactable: {closestInteractable.GetType().Name} at distance {closestDistance}");
        }
        return closestInteractable; // Раскомментируйте, если хотите возвращать
    }

}
