using System;
using UnityEngine;
using UnityEngine.Serialization;

public class Player : Character
{
    [SerializeField] private Transform objectHeldTransform;
    
    private Vector3 _moveDirection;
    private InputSystem_Actions _inputActions;
    private Ingredient _handHeldIngredient;
    private IInteractable _closestInteractable;
    
    public Ingredient HandHeldIngredient => _handHeldIngredient;
    public Transform ObjectHeldTransform => objectHeldTransform;
    
    private GameManager _gameManager;

    public override void Initialize()
    {
        base.Initialize();
        _inputActions = new InputSystem_Actions();
        _inputActions.Enable();
        _handHeldIngredient = null;
        _gameManager = GameManager.Instance;
        if(_handHeldIngredient != null) Destroy(_handHeldIngredient);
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
        if (!_gameManager.IsGameActive) return;
        
        var cachedPosition = transform.position;

        _moveDirection.x = MovementVector().x;
        _moveDirection.z = MovementVector().y;

        if (_moveDirection.magnitude > 0.1f)
        {
            MovementComponent.Move(_moveDirection);
            MovementComponent.Rotate(_moveDirection);
        }

        if (characterData.Controller != null)
        {
            if (!characterData.Controller.isGrounded) MovementComponent.Gravity();
            
            var speed = (cachedPosition - transform.position).magnitude / Time.deltaTime;
            
            if (characterData.Animator)
                characterData.Animator.SetFloat("Speed", speed);
        }

        // Проверяем interactable каждый кадр для выделения
        var currentInteractable = CheckForInteractables();

        // Обновляем выделение
        if (_closestInteractable != currentInteractable)
        {
            // Снимаем выделение со старого
            _closestInteractable?.Highlight(false);

            // Применяем к новому
            currentInteractable?.Highlight(true);

            _closestInteractable = currentInteractable;
        }

        // Обработка нажатия Interact
        if (Interact())
        {
            _closestInteractable?.Interact(this);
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
        // Safely get config — avoid accessing if null or in invalid state
        var config = CharacterConfig;
        if (config == null)
            return;

        // Optional: also check if values are valid (non-zero, etc.)
        float dist = config.interactionDistance;
        float depth = config.interactionBoxDepth;
        float width = config.interactionBoxWidth;
        float height = config.interactionBoxHeight;

        // Skip if config is "empty" or uninitialized
        if (width <= 0 || height <= 0 || depth <= 0)
            return;

        Vector3 center = transform.position + transform.forward * (dist - depth * 0.5f);
        Vector3 size = new Vector3(width, height, depth);

        Matrix4x4 oldMatrix = Gizmos.matrix;
        Gizmos.matrix = Matrix4x4.TRS(center, transform.rotation, Vector3.one);
        Gizmos.color = new Color(1, 0.5f, 0, 0.3f); // Optional: orange transparent
        Gizmos.DrawCube(Vector3.zero, size);
        Gizmos.matrix = oldMatrix;
    }

    private void OnDisable()
    {
        _inputActions.Disable();
    }

    private void OnDestroy()
    {
        _inputActions.Disable();
    }
}
