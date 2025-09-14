using UnityEngine;

namespace Assets.StrategyExample.BoostersExample.Scripts
{
    public class FireballBooster : IBooster
    {
        private Fireball _fireballPrefab;
        private float _force;

        public FireballBooster(Fireball fireballPrefab, float force)
        {
            _fireballPrefab = fireballPrefab;
            _force = force;
        }

        public void Activate(GameObject user)
        {
            Vector3 spawnPosition = user.transform.position + Vector3.up;

            Fireball fireball = Object.Instantiate(_fireballPrefab, spawnPosition, Quaternion.identity);
            fireball.Launch(user.transform.forward * _force);
        }
    }
}