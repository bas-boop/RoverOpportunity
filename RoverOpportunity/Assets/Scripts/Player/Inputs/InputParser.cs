using UnityEngine;
using UnityEngine.InputSystem;

using Player.Movement;

namespace Player.Inputs
{
    [RequireComponent(typeof(PlayerInput))]
    [RequireComponent(typeof(Driver))]
    public sealed class InputParser : MonoBehaviour
    {
        [SerializeField] private Driver driver;
        
        private PlayerInput _playerInput;
        private InputActionAsset _inputActionAsset;
        
        private void Awake() => Init();

        private void Update()
        {
            Vector2 moveInput = _inputActionAsset["Move"].ReadValue<Vector2>();
            float gasInput = _inputActionAsset["Gas"].ReadValue<float>();
            float brakeInput = _inputActionAsset["Brake"].ReadValue<float>();
            
            driver.SetInput(moveInput);
            driver.SetThrottle(gasInput, brakeInput);
        }

        private void OnEnable() => AddListeners();

        private void OnDisable() => RemoveListeners();

        private void Init()
        {
            _playerInput = GetComponent<PlayerInput>();
            _inputActionAsset = _playerInput.actions;

            if (!driver)
                driver = GetComponent<Driver>();
        }

        private void AddListeners()
        {
            _inputActionAsset["Test"].performed += TestInput;
            
        }

        private void RemoveListeners()
        {
            _inputActionAsset["Test"].performed -= TestInput;
        }
        
        #region Context

        private void TestInput(InputAction.CallbackContext context) => Debug.Log("test");

        #endregion
    }
}
