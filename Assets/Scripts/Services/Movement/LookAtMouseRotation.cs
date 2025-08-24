using UnityEngine;

public class LookAtMouseRotation : IRotation
{
    private Transform _transform;
    private float _speed;

    public LookAtMouseRotation(Transform transform, float rotationSpeed)
    {
        _transform = transform;
        _speed = rotationSpeed;
    }
    
    public void RotateTowards(Vector3 targetPosition)
    {
        Vector3 direction = targetPosition - _transform.position;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(direction);
            _transform.rotation = Quaternion.Slerp(_transform.rotation, targetRot, Time.deltaTime * _speed);
        }
    }
}