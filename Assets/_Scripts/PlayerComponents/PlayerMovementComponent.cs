using UnityEngine;

public class PlayerMovementComponent : IMovementComponent
{
    private float _defaultSpeed;
    private readonly float _currentSpeed;
    private readonly float _rotateSmooth;
    
    private readonly CharacterController _controller;
    private readonly Transform _transform;
    
    public PlayerMovementComponent(CharacterConfig config, CharacterData data)
    {
        _currentSpeed = _defaultSpeed = config.speed;
        _controller = data.Controller;
        _transform = data.CharacterTransform;
        _rotateSmooth = config.rotateSmooth;
    }

    public void Move(Vector3 movementDirection)
    {
        float targetAngle = Mathf.Atan2(movementDirection.x, movementDirection.z) * Mathf.Rad2Deg;
        Vector3 move = Quaternion.Euler(0, targetAngle, 0) * Vector3.forward;
        
        _controller.Move(move * (_currentSpeed * Time.deltaTime));
    }

    public void Rotate(Vector3 rotationDirection)
    {
        float smooth = _rotateSmooth;
        float targetAngle = Mathf.Atan2(rotationDirection.x, rotationDirection.z) * Mathf.Rad2Deg;
        float angle = Mathf.SmoothDampAngle(_transform.eulerAngles.y, targetAngle, ref smooth, smooth);

        Quaternion rotate = Quaternion.Euler(0, angle, 0);
        _transform.rotation = rotate;
    }

    public void Gravity()
    {
        _controller.Move(_transform.up * -9.8f * Time.deltaTime);
    }
}