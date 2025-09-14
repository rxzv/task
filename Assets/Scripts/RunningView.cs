using UnityEngine;

public class RunningView : MonoBehaviour
{
    [SerializeField] Character _character;
    [SerializeField] Animator _animator;
    
    private static readonly int IsRunning = Animator.StringToHash("IsRunning");

    private void Update()
    {
        Vector3 velocity = _character.CurrentVelocity;

        if (velocity.magnitude > 0.1f)
            _animator.SetBool(IsRunning, true);
        else
            _animator.SetBool(IsRunning, false);
    }
}