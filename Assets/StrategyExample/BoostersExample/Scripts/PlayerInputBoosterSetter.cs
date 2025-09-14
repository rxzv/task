using UnityEngine;

namespace Assets.StrategyExample.BoostersExample.Scripts
{
    public class PlayerInputBoosterSetter : MonoBehaviour
    {
        [SerializeField] private BoosterUser _boosterUser;

        [SerializeField] private float _speedBoost;

        [SerializeField] private Fireball _fireballPrefab;
        [SerializeField] private float _fireballForce;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                _boosterUser.SetupBooster(new SpeedBooster(_speedBoost));
                Debug.Log("Selected speedBooster");
            }

            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                _boosterUser.SetupBooster(new FireballBooster(_fireballPrefab, _fireballForce));
                Debug.Log("Selected fireballBooster");
            }
        }
    }
}