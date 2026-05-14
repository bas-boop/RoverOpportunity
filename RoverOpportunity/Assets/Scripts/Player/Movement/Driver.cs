using UnityEngine;

namespace Player.Movement
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class Driver : MonoBehaviour
    {
        private const float SQUARED = 2f;
        private const float STEERING_DEAD_ZONE = 0.5f;
        
        [Header("Speed")]
        [SerializeField] private float speed = 10;
        [SerializeField] private float topSpeed = 12;
        [SerializeField] private float minimumSpeed = 1;
        [SerializeField] private float idleStopSpeed = 0.1f;
        
        [Header("Not speed")]
        [SerializeField] private float turningForce = 120f;
        [SerializeField] private float lateralFriction = 8f;

        private Rigidbody2D _rigidbody2D;

        private bool _canDrive = true;
        private bool _isForceTurning;
        private bool _isDrifting;
        private float _steerInput;
        private float _throttleInput;

        private void Awake() => _rigidbody2D = GetComponent<Rigidbody2D>();

        private void FixedUpdate()
        {
            if (!_canDrive)
            {
                _steerInput = 0;
                _throttleInput = 0;
            }
            
            ApplySteering();
            ApplyThrottle();
            
            if (_isDrifting)
                ClampVelocityToForwardHemisphere(); // prevent velocity flipping past 90°
            else
                KillLateralVelocity();
            
            float forwardSpeed = Vector2.Dot(_rigidbody2D.linearVelocity, transform.up);
            float lateralSpeed = Vector2.Dot(_rigidbody2D.linearVelocity, transform.right);
            float velocityAngle = Vector2.SignedAngle(transform.up, _rigidbody2D.linearVelocity);

            Debug.Log($"fwd={forwardSpeed:F2} | lat={lateralSpeed:F2} | angle={velocityAngle:F1}° | drifting={_isDrifting} | speed={_rigidbody2D.linearVelocity.magnitude:F2}");
        }
        
        public void SetInput(Vector2 input) => _steerInput = input.x;
        
        public void SetThrottle(float gas, float brake)
        {
            _throttleInput = gas - brake;
            _isForceTurning = gas > 0 && brake > 0;
        }

        public void SetDrift(bool target) => _isDrifting = target;

        public void SetCanDrive(bool target) => _canDrive = target;

        private void ApplySteering()
        {
            float forwardSpeed = Vector2.Dot(_rigidbody2D.linearVelocity, transform.up);
            float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / SQUARED);

            if (_isForceTurning)
            {
                float forceTurn = -_steerInput * turningForce * Time.fixedDeltaTime;
                _rigidbody2D.MoveRotation(_rigidbody2D.rotation + forceTurn);
                return;
            }

            if (_isDrifting
                && Mathf.Abs(forwardSpeed) < 0.5f)
                return;

            float drift = _isDrifting ? 1f : speedFactor;
            float turnSpeed = -_steerInput * drift * Time.fixedDeltaTime;

            float direction = forwardSpeed switch
            {
                > STEERING_DEAD_ZONE => 1f,
                < -STEERING_DEAD_ZONE => -1f,
                _ => 0f
            };

            float turn = turnSpeed * turningForce * direction;

            _rigidbody2D.MoveRotation(_rigidbody2D.rotation + turn);
        }

        private void ApplyThrottle()
        {
            Vector2 forward = transform.up;
            _rigidbody2D.AddForce(forward * (_throttleInput * speed), ForceMode2D.Force);

            if (_rigidbody2D.linearVelocity.magnitude > topSpeed)
            {
                _rigidbody2D.linearVelocity = _rigidbody2D.linearVelocity.normalized * topSpeed;
                return;
            }

            float stopThreshold = Mathf.Approximately(_throttleInput, 0f) ? minimumSpeed : idleStopSpeed;

            if (_rigidbody2D.linearVelocity.magnitude < stopThreshold)
                _rigidbody2D.linearVelocity = Vector2.zero;
        }

        private void KillLateralVelocity()
        {
            Vector2 right = transform.right;
            float lateralSpeed = Vector2.Dot(_rigidbody2D.linearVelocity, right);

            float correction = lateralSpeed * lateralFriction * Time.fixedDeltaTime;
            correction = Mathf.Clamp(correction, -Mathf.Abs(lateralSpeed), Mathf.Abs(lateralSpeed));

            _rigidbody2D.linearVelocity -= right * correction;
        }

        private void ClampVelocityToForwardHemisphere()
        {
            float forwardSpeed = Vector2.Dot(_rigidbody2D.linearVelocity, transform.up);

            if (forwardSpeed < 0f)
            {
                Vector2 right = transform.right;
                float lateralSpeed = Vector2.Dot(_rigidbody2D.linearVelocity, right);
                _rigidbody2D.linearVelocity = right * lateralSpeed;
            }
        }
    }
}