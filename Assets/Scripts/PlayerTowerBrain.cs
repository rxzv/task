using UnityEngine;

public class PlayerTowerBrain : Brain
{
    private Tower _tower;

    public PlayerTowerBrain(Tower tower)
    {
        _tower = tower;
    }
    
    protected override void UpdateLogic(float deltaTime)
    {
        Vector3 inputDirection = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));

        _tower.SetRotationDirection(inputDirection);
    }
}