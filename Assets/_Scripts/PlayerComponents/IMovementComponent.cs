using UnityEngine;

public interface IMovementComponent 
{
    public void Move(Vector3 movementDirection);
    public void Rotate(Vector3 rotationDirection);

    public void Gravity();
}
