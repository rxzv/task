using UnityEngine;

namespace Assets.StrategyExample.BoostersExample.Scripts
{
    public class SpeedBoosterLoot : MonoBehaviour, IBoosterLoot
    {
        [SerializeField] private float _speedBoost;

        public IBooster Collect()
        {
            Debug.Log("SpeedBoosterLoot collected");
            Destroy(gameObject);
            return new SpeedBooster(_speedBoost);
        }
    }
}