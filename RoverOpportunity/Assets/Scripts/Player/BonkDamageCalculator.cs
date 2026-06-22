using System.Collections;
using UnityEngine;
using UnityEngine.Events;

using Framework.Audio;
using Gameplay;
using Player.Movement;

namespace Player
{
    public sealed class BonkDamageCalculator : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Health health;
        [SerializeField] private Driver driver;
        [SerializeField] private GlobalParamSetterInstance globalParamSetter;
        
        [Header("Settings")]
        [SerializeField] private float damageThreshold = 3;
        [SerializeField] private float damageMultiplier = 1;
        [SerializeField, Range(0, 1)] private float velocityCheckDelay = 0.1f;

        [Header("Events")]
        [SerializeField] private UnityEvent onDamage = new();

        public void Bonk() => StartCoroutine(BonkRoutine());

        private IEnumerator BonkRoutine()
        {
            float speedAtImpact = driver.GetCurrentSpeed();
            yield return new WaitForSeconds(velocityCheckDelay);
            float speedAfterImpact = driver.GetCurrentSpeed();
            int bonkDamage = CalculateDamage(speedAtImpact, speedAfterImpact);
            
            if (bonkDamage > 0)
            {
                globalParamSetter.Set(bonkDamage);
                health.TakeDamage(bonkDamage);
                onDamage?.Invoke();
            }
        }

        private int CalculateDamage(float before, float after)
        {
            float diff = before - after;
            return diff >= damageThreshold ? Mathf.FloorToInt(Mathf.Abs(diff * damageMultiplier)) : 0;
        }
    }
}