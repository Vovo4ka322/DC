using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _movementSpeed;
    [SerializeField] private Transform _transform;
    
    private IInputService _inputService;
    private IMovement _movement;
    private IRotation _rotation;

    private void Awake()
    {
        _movement = new RigidbodyMovement(_movementSpeed, _rigidbody);
        _rotation = new LookAtMouseRotation(_transform, _rotationSpeed);
        _inputService = new KeyboardMouseInputService(Camera.main);
    }

    private void Update()
    {
        Vector3 mousePos = _inputService.GetMouseWorldPosition();
        _rotation.RotateTowards(mousePos);
    }

    private void FixedUpdate()
    {
        Vector2 moveInput = _inputService.GetMovementInput();
        _movement.Move(moveInput);
    }
}