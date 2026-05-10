using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

using Framework.ButtonPromptSystem;
using Framework.Equipment;
using Player.Movement;

namespace Player.Inputs
{
    [RequireComponent(typeof(PlayerInput))]
    [RequireComponent(typeof(Driver))]
    [RequireComponent(typeof(ItemHolder))]
    public sealed class InputParser : MonoBehaviour
    {
        [SerializeField] private Driver driver;
        [SerializeField] private ItemHolder itemHolder;
        [SerializeField] private ButtonPrompConnector buttonPrompConnector;

        [Space(20)]
        [SerializeField] private UnityEvent onTest = new();
        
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
            
            if (!itemHolder)
                itemHolder = GetComponent<ItemHolder>();
        }

        private void AddListeners()
        {
            _inputActionAsset["Test"].performed += TestInput;
            _inputActionAsset["Main"].performed += MainInput;
            _inputActionAsset["Secondary"].performed += SecondaryInput;
        }

        private void RemoveListeners()
        {
            _inputActionAsset["Test"].performed -= TestInput;
            _inputActionAsset["Main"].performed -= MainInput;
            _inputActionAsset["Secondary"].performed += SecondaryInput;
        }
        
        #region Context

        private void TestInput(InputAction.CallbackContext context) => onTest?.Invoke();
        
        private void MainInput(InputAction.CallbackContext context) => buttonPrompConnector.CallButtonPrompt(PromptPriority.HIGH);

        private void SecondaryInput(InputAction.CallbackContext context) => buttonPrompConnector.CallButtonPrompt(PromptPriority.MEDIUM);

        #endregion
    }
}
