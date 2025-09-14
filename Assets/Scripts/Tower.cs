using UnityEngine;

public class Tower : MonoBehaviour, IDirectionalRotatable
{
    private DirectionRotator _rotator;
    
    [SerializeField] private float rotationSpeed;
    
    public Quaternion CurrentRotation => _rotator.CurrentRotation;

    private void Awake()
    {
        _rotator = new DirectionRotator(transform, rotationSpeed);
    }

    private void Update()
    {
        _rotator.Update(Time.deltaTime);
    }

    public void SetRotationDirection(Vector3 inputDirection) => _rotator.SetInputDirection(inputDirection);
}