using UnityEngine;

namespace Player.Movement
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class Driver : MonoBehaviour
    {
        [SerializeField] private float speed = 10f;
        [SerializeField] private float turningForce = 120f;
        [SerializeField] private float lateralFriction = 8f;

        private Rigidbody2D _rigidbody2D;

        private float _steerInput;
        private float _throttleInput;

        private void Awake() => _rigidbody2D = GetComponent<Rigidbody2D>();

        private void FixedUpdate()
        {
            ApplySteering();
            ApplyThrottle();
            KillLateralVelocity();
        }
        
        public void SetInput(Vector2 input) => _steerInput = input.x;
        
        public void SetThrottle(float gas, float brake) => _throttleInput = gas - brake;

        private void ApplySteering()
        {
            float forwardSpeed = Vector2.Dot(_rigidbody2D.linearVelocity, transform.up);
            float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 2f);
            float turn = -_steerInput * turningForce * speedFactor * Time.fixedDeltaTime;
            
            _rigidbody2D.MoveRotation(_rigidbody2D.rotation + turn);
        }

        private void ApplyThrottle()
        {
            Vector2 forward = transform.up;
            _rigidbody2D.AddForce(forward * (_throttleInput * speed), ForceMode2D.Force);
        }

        private void KillLateralVelocity()
        {
            Vector2 right = transform.right;
            float lateralSpeed = Vector2.Dot(_rigidbody2D.linearVelocity, right);

            _rigidbody2D.linearVelocity -= right * (lateralSpeed * lateralFriction * Time.fixedDeltaTime);
        }
    }
}