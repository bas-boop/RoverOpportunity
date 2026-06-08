using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Player.Inputs
{
    [RequireComponent(typeof(PlayerInput))]
    public sealed class SingleButtonInput : MonoBehaviour
    {
        [SerializeField] private UnityEvent onPress = new();

        private PlayerInput _playerInput;
        private InputActionAsset _inputActionAsset;

        private void Awake() => Init();

        private void OnEnable() => _inputActionAsset["TheButton"].performed += OnPerformed;

        private void OnDisable() => _inputActionAsset["TheButton"].performed -= OnPerformed;
        
        private void Init()
        {
            _playerInput = GetComponent<PlayerInput>();
            _inputActionAsset = _playerInput.actions;
        }

        private void OnPerformed(InputAction.CallbackContext context) => onPress?.Invoke();
    }
}