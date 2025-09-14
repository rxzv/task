using UnityEngine;

public class PlayerRotateBrain : Brain
{
    private IDirectionalRotatable _rotatable;

    public PlayerRotateBrain(IDirectionalRotatable rotatable)
    {
        _rotatable = rotatable;
    }
    
    protected override void UpdateLogic(float deltaTime)
    {
        Vector3 inputDirection = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));

        _rotatable.SetRotationDirection(inputDirection);
    }
}