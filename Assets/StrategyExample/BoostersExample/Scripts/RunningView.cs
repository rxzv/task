using UnityEngine;

namespace Assets.StrategyExample.BoostersExample.Scripts
{
    public class RunningView : MonoBehaviour
    {
        private readonly int IsRunningKey = Animator.StringToHash("IsRunning");

        [SerializeField] private Animator _animator;
        [SerializeField] private Mover _mover;

        private void Update()
        {
            if (_mover.Velocity.magnitude > 0)
                _animator.SetBool(IsRunningKey, true);
            else
                _animator.SetBool(IsRunningKey, false);
        }
    }
}