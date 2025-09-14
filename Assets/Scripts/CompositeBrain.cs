public class CompositeBrain : Brain
{
    private Brain[] _controllers;
    
    public CompositeBrain(params Brain[] controllers)
    {
        _controllers  = controllers;
    }

    public override void Enable()
    {
        base.Enable();
        
        foreach (Brain controller in _controllers)
            controller.Enable();
    }
    public override void Disable()
    {
        base.Disable();
        
        foreach (Brain controller in _controllers)
            controller.Disable();
    }

    protected override void UpdateLogic(float deltaTime)
    {
        foreach (Brain controller in _controllers)
            controller.Update(deltaTime);
    }
}