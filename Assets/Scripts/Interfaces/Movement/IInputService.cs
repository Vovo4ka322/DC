using UnityEngine;

public interface IInputService
{
    public Vector2 GetMovementInput();
    
    public Vector3 GetMouseWorldPosition();
}