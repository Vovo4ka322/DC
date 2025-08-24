using UnityEngine;

public class RigidbodyMovement : IMovement
{
    private float _speed;
    private Rigidbody _rigidbody;

    public RigidbodyMovement(float movementSpeed, Rigidbody rigidbody)
    {
        _speed = movementSpeed;
        _rigidbody = rigidbody;
    }
    
    public void Move(Vector2 direction)
    {
        Vector3 move = new Vector3(direction.x, 0, direction.y) * _speed * Time.fixedDeltaTime;
        _rigidbody.MovePosition(_rigidbody.position + move);
    }
}