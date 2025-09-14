using UnityEngine;

namespace Assets.StrategyExample.BoostersExample.Scripts
{
    public class BoosterInteractor : MonoBehaviour
    {
        [SerializeField] private BoosterUser _boosterUser;

        private void OnTriggerEnter(Collider other)
        {
            IBoosterLoot boosterLoot = other.GetComponent<IBoosterLoot>();

            if (boosterLoot != null)
                _boosterUser.SetupBooster(boosterLoot.Collect());
        }
    }
}