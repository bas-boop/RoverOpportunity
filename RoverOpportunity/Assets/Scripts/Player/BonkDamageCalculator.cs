using System.Collections;
using UnityEngine;

using Framework.Audio;
using Gameplay;
using Player.Movement;

namespace Player
{
    public sealed class BonkDamageCalculator : MonoBehaviour
    {
        [SerializeField] private float damageThreshold = 3;
        [SerializeField] private float damageMultiplier = 1;
        [SerializeField, Range(0, 1)] private float velocityCheckDelay = 0.1f;

        [SerializeField] private Health health;
        [SerializeField] private Driver driver;
        [SerializeField] private GlobalParamSetterInstance globalParamSetter;

        public void Bonk() => StartCoroutine(BonkRoutine());

        private IEnumerator BonkRoutine()
        {
            float speedAtImpact = driver.GetCurrentSpeed();
            yield return new WaitForSeconds(velocityCheckDelay);
            float speedAfterImpact = driver.GetCurrentSpeed();
            int bonkDamage = CalculateDamage(speedAtImpact, speedAfterImpact);

            globalParamSetter.Set(bonkDamage);

            if (bonkDamage > 0)
                health.TakeDamage(bonkDamage);
        }

        private int CalculateDamage(float before, float after)
        {
            float diff = before - after;
            Debug.Log($"{diff}");
            return diff >= damageThreshold ? Mathf.FloorToInt(Mathf.Abs(diff * damageMultiplier)) : 0;
        }
    }
}