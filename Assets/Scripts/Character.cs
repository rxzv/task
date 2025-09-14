using UnityEngine;

public class Character : MonoBehaviour, IDirectionalMovable, IDirectionalRotatable
{
    private DirectionMover _mover;
    private DirectionRotator _rotator;
    private PlayerCharacterBrain _brain;
    
    [SerializeField] private float moveSpeed;
    [SerializeField] private float rotationSpeed;
    
    public Vector3 CurrentVelocity => _mover.CurrentVelocity;
    
    public Quaternion CurrentRotation => _rotator.CurrentRotation;

    private void Awake()
    {
        _mover = new DirectionMover(GetComponent<CharacterController>(), moveSpeed);
        _rotator = new DirectionRotator(transform, rotationSpeed);
    }

    private void Update()
    {
        _mover.Update(Time.deltaTime);
        _rotator.Update(Time.deltaTime);
    }

    public void SetMoveDirection(Vector3 inputDirection) => _mover.SetInputDirection(inputDirection);

    public void SetRotationDirection(Vector3 inputDirection) => _rotator.SetInputDirection(inputDirection);
}