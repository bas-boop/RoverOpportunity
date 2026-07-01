using UnityEngine;

using Framework.Audio;
using Player.Upgrades;

namespace Player.Movement
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class Driver : MonoBehaviour
    {
        private const string DRIFT_UPGRADE = "Drift";
        private const float SQUARED = 2f;

        [Header("Audio")]
        [SerializeField] private GlobalParamSetterInstance engineParamSetter;
        [SerializeField] private GlobalParamSetterInstance steerParamSetter;
        [SerializeField] private SoundEffectInvoker driftEffectInvoker;
        
        [Header("Speed")]
        [SerializeField] private float speed = 10;
        [SerializeField] private float topSpeed = 12;
        [SerializeField] private float minimumSpeed = 1;
        [SerializeField] private float idleStopSpeed = 0.1f;
        
        [Header("Not speed")]
        [SerializeField] private float turningForce = 120f;
        [SerializeField] private float lateralFriction = 8f;

        [Header("Drifting")]
        [SerializeField] private float driftLateralFriction = 1.5f;
        [SerializeField] private float driftTurningMultiplier = 1.8f;
        [SerializeField] private float driftTopSpeedMultiplier = 1.15f;

        private Rigidbody2D _rigidbody2D;

        private bool _canDrive = true;
        private bool _isForceTurning;
        private bool _isDrifting;
        private bool _hasDrift;
        private float _steerInput;
        private float _throttleInput;
        private float _currentTopSpeed;
        private float _currentTurningForce;
        private float _acceleration = 1;

        private void Awake()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
            _currentTopSpeed = topSpeed;
            _currentTurningForce = turningForce;
            
            if (UpgradeHolder.GetMechanicUpgradeData(DRIFT_UPGRADE))
                _hasDrift = true;
        }

        private void FixedUpdate()
        {
            if (!_canDrive)
            {
                _steerInput = 0;
                _throttleInput = 0;
            }
            
            ApplySteering();
            ApplyThrottle();
            KillLateralVelocity();
            UpdateAudio();
        }
        
        public void SetInput(Vector2 input) => _steerInput = input.x;

		public float GetSteerInput() => _steerInput;
        
        public void SetThrottle(float gas, float brake)
        {
            _throttleInput = (gas - brake) * _acceleration;
            _isForceTurning = gas > 0 && brake > 0;
        }

        public void SetCanDrive(bool target) => _canDrive = target;

        public void SetIsDrifting(bool target)
        {
            _isDrifting = target && _hasDrift;

            if (_isDrifting)
                driftEffectInvoker.SoftPlay();
            else
                driftEffectInvoker.Stop();
        }

        public bool GetIsDrifting() => _isDrifting;

        public float GetCurrentSpeed() => _rigidbody2D.linearVelocity.magnitude;

        public void IncreaseTopSpeed(float amount) => _currentTopSpeed += amount;
        
        public void IncreaseSteering(float amount) => _currentTurningForce += amount;

        public void IncreaseAcceleration(float amount) => _acceleration += amount;

        public void StopAllMovement()
        {
            _rigidbody2D.linearVelocity = Vector2.zero;
            _rigidbody2D.angularVelocity = 0;
            enabled = false;
            engineParamSetter.Set(0);
            steerParamSetter.Set(50);
            driftEffectInvoker.Stop();
        }
        
        private void ApplySteering()
        {
            float forwardSpeed = Vector2.Dot(_rigidbody2D.linearVelocity, transform.up);
            float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / SQUARED);

            if (_isForceTurning)
            {
                float forceTurn = -_steerInput * _currentTurningForce * Time.fixedDeltaTime;
                _rigidbody2D.MoveRotation(_rigidbody2D.rotation + forceTurn);
                return;
            }

            float activeTurningForce = _isDrifting
                ? _currentTurningForce * driftTurningMultiplier
                : _currentTurningForce;

            float turnSpeed = -_steerInput * speedFactor * Time.fixedDeltaTime;
            float turn = forwardSpeed switch
            {
                > 0 => turnSpeed * activeTurningForce,
                < 0 => turnSpeed * -activeTurningForce,
                _ => 0
            };

            _rigidbody2D.MoveRotation(_rigidbody2D.rotation + turn);
        }

        private void ApplyThrottle()
        {
            Vector2 forward = transform.up;

            _rigidbody2D.AddForce(forward * (_throttleInput * speed), ForceMode2D.Force);

            if (_rigidbody2D.linearVelocity.magnitude > _currentTopSpeed)
            {
                _rigidbody2D.linearVelocity = _rigidbody2D.linearVelocity.normalized * _currentTopSpeed;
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
            float activeFriction = _isDrifting ? driftLateralFriction : lateralFriction;
            _rigidbody2D.linearVelocity -= right * (lateralSpeed * activeFriction * Time.fixedDeltaTime);
        }

        private void UpdateAudio()
        {
            engineParamSetter.Set((_rigidbody2D.linearVelocity.magnitude / _currentTopSpeed) * 100);
            steerParamSetter.Set((_steerInput * 50) + 50);
        }
    }
}