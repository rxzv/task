using UnityEngine;

namespace Assets.StrategyExample.BoostersExample.Scripts
{
    public class Mover : MonoBehaviour
    {
        private string HorizontalAxisName = "Horizontal";
        private string VerticalAxisName = "Vertical";

        [SerializeField] private float _speed;
        [SerializeField] private float _rotationSpeed;

        [SerializeField] private CharacterController _characterController;

        private float _deadZone = 0.1f;

        public Vector3 Velocity { get; private set; }

        public float Speed
        {
            get => _speed;
            set
            {
                if (value < 0)
                {
                    Debug.LogError("speed < 0");
                    return;
                }

                _speed = value;
            }
        }

        private void Update()
        {
            Vector3 input = new Vector3(Input.GetAxisRaw(HorizontalAxisName), 0, Input.GetAxisRaw(VerticalAxisName));
            Vector3 normalizedInput = input.normalized;

            Velocity = normalizedInput * _speed;

            if (input.magnitude <= _deadZone)
                return;

            ProcessMoveTo(Velocity);

            ProcessRotateTo(normalizedInput);
        }

        private void ProcessMoveTo(Vector3 velocity)
        {
            _characterController.Move(velocity * Time.deltaTime);
        }

        private void ProcessRotateTo(Vector3 direction)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            float step = _rotationSpeed * Time.deltaTime;

            transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRotation, step);
        }
    }
}