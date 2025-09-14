using UnityEngine;

namespace Assets.StrategyExample.BoostersExample.Scripts
{
    public interface IBooster
    {
        void Activate(GameObject user);
    }
}