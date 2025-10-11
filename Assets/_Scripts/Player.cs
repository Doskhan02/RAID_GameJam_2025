using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private bool _isInitialized;
    [SerializeField] private PlayerConfig config;
    [SerializeField] private PlayerData data;
    
    private IMovementComponent _movementComponent;
    private Vector3 _moveDirection;
    private InputSystem_Actions _inputActions;

    private void Start()
    {
        if (config == null)
        {
            Debug.LogError("[Player] PlayerConfig is null");
            return;
        }

        if (data == null)
        {
            Debug.LogError("[Player] PlayerData is null");
            return;
        }
        _movementComponent = new MovementComponent(config, data);
        _inputActions = new InputSystem_Actions();
        _inputActions.Enable();
        _isInitialized = true;
    }
    
    private Vector2 MovementVector()
    {
        return _inputActions.Player.Move.ReadValue<Vector2>();
    }

    private void Update()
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
        data.Animator.SetBool("IsWalking", _moveDirection.magnitude > 0.1f);
    }
}
