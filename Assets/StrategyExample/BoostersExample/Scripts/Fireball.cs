using UnityEngine;

namespace Assets.StrategyExample.BoostersExample.Scripts
{
    public class Fireball : MonoBehaviour
    {
        [SerializeField] private Rigidbody _rigidbody;

        public void Launch(Vector3 force)
        {
            _rigidbody.AddForce(force, ForceMode.Impulse);
        }
    }
}