using UnityEngine;

namespace Assets.StrategyExample.BoostersExample.Scripts
{
    public class BoosterUser : MonoBehaviour
    {
        private IBooster _booster;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (_booster == null)
                {
                    Debug.Log("There is no active booster");
                    return;
                }

                _booster.Activate(gameObject);
            }
        }

        public void SetupBooster(IBooster booster)
        {
            _booster = booster;
        }
    }
}