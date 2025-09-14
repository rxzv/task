using UnityEngine;

namespace Assets.StrategyExample.BoostersExample.Scripts
{
    public class SpeedBooster : IBooster
    {
        private float _speedBoost;

        public SpeedBooster(float speedBoost)
        {
            _speedBoost = speedBoost;
        }

        public void Activate(GameObject user)
        {
            Mover mover = user.GetComponent<Mover>();

            mover.Speed += _speedBoost;
        }
    }
}