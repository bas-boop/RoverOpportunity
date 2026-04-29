using UnityEngine;

namespace Framework.CameraSystem
{
    public class TargetFollower : MonoBehaviour
    {
        [SerializeField] private Transform followTarget;

        private void Update()
        {
            Vector3 targetPosition = followTarget.position;
            targetPosition.z = transform.position.z;
            transform.position = targetPosition;
        }
    }
}