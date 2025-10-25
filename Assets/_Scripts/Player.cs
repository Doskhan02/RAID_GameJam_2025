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

    public Ingredient GetIngredient()
    {
        Ingredient result = _handHeldIngredient;
        _handHeldIngredient = null;
        return result;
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
        return _inputActions.Player.Interact.WasPressedThisFrame();
    }
    

    public override void Update()
    {
        if (!_isInitialized) return;
        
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
        // Получаем направление "вперед" от игрока
        Vector3 forwardDirection = transform.forward;


        // Центр бокса: находится на расстоянии interactionDistance впереди игрока
        Vector3 boxCenter = playerPosition + forwardDirection * CharacterConfig.interactionDistance;

        // Определение размеров бокса (half-extents)
        Vector3 boxHalfExtents = new Vector3(
            CharacterConfig.interactionBoxWidth * 0.5f,
            CharacterConfig.interactionBoxHeight * 0.5f,
            CharacterConfig.interactionBoxDepth * 0.5f
        );

        // Ориентация бокса (совпадает с ориентацией трансформа игрока)
        Quaternion boxOrientation = transform.rotation;

        // Используем Physics.OverlapBox для получения коллайдеров в боксе
        Collider[] hitColliders = Physics.OverlapBox(boxCenter, boxHalfExtents, boxOrientation);

        IInteractable closestInteractable = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider col in hitColliders)
        {
            // Проверяем, что объект реализует IInteractable
            IInteractable interactable = col.GetComponent<IInteractable>();
            if (interactable == null) continue;

            // Вычисляем расстояние от игрока до центра коллайдера
            float distance = Vector3.Distance(playerPosition, col.bounds.center);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestInteractable = interactable;
            }
        }

        // Возвращаем ближайший объект или null
        if (closestInteractable != null)
        {
            Debug.Log($"Found closest interactable via BoxOverlap: {closestInteractable.GetType().Name} at distance {closestDistance}");
        }

        return closestInteractable;
    }


    private void OnDrawGizmosSelected() 
    {
        Vector3 center = transform.position + transform.forward * (CharacterConfig.interactionDistance - CharacterConfig.interactionBoxDepth * 0.5f);
        Vector3 size = new Vector3(CharacterConfig.interactionBoxWidth, CharacterConfig.interactionBoxHeight, CharacterConfig.interactionBoxDepth);
        Matrix4x4 oldGizmosMatrix = Gizmos.matrix;
        Gizmos.matrix = Matrix4x4.TRS(center, transform.rotation, Vector3.one);
        //Gizmos.color = closestInteractable != null ? new Color(0, 1, 0, 0.5f) : new Color(1, 0, 0, 0.5f); // Прозрачный цвет
        Gizmos.DrawCube(Vector3.zero, size);
        Gizmos.matrix = oldGizmosMatrix;
    }

}
