using UnityEngine;

public class DirectionRotator
{
    private readonly Transform _transform;
    
    private readonly float _rotateSpeed;
    
    private Vector3 _currentDirection;

    public DirectionRotator(Transform transform,  float rotateSpeed)
    {
        _transform = transform;
        _rotateSpeed = rotateSpeed;
    }
    
    public Quaternion CurrentRotation => _transform.rotation;
    
    public void SetInputDirection(Vector3 direction) =>  _currentDirection = direction;

    public void Update(float deltaTime)
    {
        if (_currentDirection.magnitude < 0.05f)
            return;
        
        Quaternion lookRotate = Quaternion.LookRotation(_currentDirection.normalized);
        
        float step =  _rotateSpeed * deltaTime;
        
        _transform.rotation = Quaternion.RotateTowards(CurrentRotation, lookRotate, step);
    }
}