using UnityEngine;

public class BrainExample : MonoBehaviour
{
    [SerializeField] private Character _character;
    [SerializeField] private Character _characterNPC;
    [SerializeField] private Tower _tower;
    
    private Brain _characterBrain;
    private Brain _characterNPCBrain;
    private Brain _towerBrain;

    private void Awake()
    {
        _characterBrain = new CompositeBrain(
            new PlayerRotateBrain(_character), 
            new PlayerMoveBrain(_character));
        _characterBrain.Enable();
        
        _characterNPCBrain = new RandomAICharacterBrain(_characterNPC, 1f);
        _characterNPCBrain.Enable();
        
        _towerBrain = new RandomAIRotateBrain(_tower, 1f);
        _towerBrain.Enable();
    }

    private void Update()
    {
        _characterBrain.Update(Time.deltaTime);
        _characterNPCBrain.Update(Time.deltaTime);
        _towerBrain.Update(Time.deltaTime);
    }
}