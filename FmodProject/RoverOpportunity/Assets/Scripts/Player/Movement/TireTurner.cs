using UnityEngine;

namespace Player.Movement
{
    public sealed class TireTurner : MonoBehaviour
    {
        [SerializeField] private Driver driver;
        [SerializeField] private float turnStrength = 1;
        [SerializeField] private float driftTurnStrength = 2;

        private void Update()
        {
            float turn = driver.GetSteerInput() * (driver.GetIsDrifting() ? driftTurnStrength : turnStrength);
            transform.localRotation = Quaternion.Euler(0, 0, turn);
        }
    }
}