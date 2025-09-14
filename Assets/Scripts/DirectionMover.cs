using UnityEngine;

public class DirectionMover
{
    private readonly CharacterController _characterController;
    
    private readonly float _moveSpeed;
    
    private Vector3 _currentDirection;

    public DirectionMover(CharacterController characterController, float moveSpeed)
    {
        _characterController = characterController;
        _moveSpeed = moveSpeed;
    }
    
    public Vector3 CurrentVelocity => _currentDirection.normalized * _moveSpeed;
    
    public void SetInputDirection(Vector3 direction) =>  _currentDirection = direction;
    
    public void Update(float deltaTime) =>  _characterController.Move(_currentDirection * deltaTime);
}