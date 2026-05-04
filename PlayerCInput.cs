using _Workdata.Scripts.Player.Interactions;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Workdata.Scripts.Player
{
    public class PlayerControlInput : MonoBehaviour
    {
        #region Input References
    
        private InputSystem_Actions _inputActions;
        private InputAction _moveAction;
        private InputAction _interactAction;
        private InputAction _lookAction;
        private InputAction _crouchAction;
        private InputAction _sprintAction;
        private InputAction _jumpAction;
    
        #endregion
    
        #region Private Variables
    
        private Vector2 _moveInput;
        public Vector2 MoveInput => _moveInput;
    
        private Vector2 _lookInput; 
        public Vector2 LookInput => _lookInput;
        #endregion
    
        #region Unity Events
        private void Awake()
        {
            _inputActions = new InputSystem_Actions();
            _moveAction = _inputActions.Player.Move;
        
            _interactAction = _inputActions.Player.Interact;
            _lookAction = _inputActions.Player.Look;
        
            _crouchAction = _inputActions.Player.Crouch;
        
            _sprintAction = _inputActions.Player.Sprint;
        
            _jumpAction = _inputActions.Player.Jump; 
        }

        private void OnEnable()
        {
            EnableInput();
            SubscribeInputs();
        }

        private void OnDisable()
        {
            DisableInput();
            UnsubscribeInputs();
        }
        #endregion

        #region Input Subscriptions
        private void SubscribeInputs()
        {
            _moveAction.performed += Move;
            _moveAction.canceled += Move;
        
            _interactAction.performed += Interact;

            _lookAction.performed += Look;
            _lookAction.canceled += Look;
        
            _crouchAction.performed += Crouch;
            _crouchAction.canceled += Crouch;
        
            _sprintAction.performed += Sprint;
            _sprintAction.canceled += Sprint;

            _jumpAction.performed += Jump;
            _jumpAction.canceled += Jump;
        }
    
        private void UnsubscribeInputs()
        {
            _moveAction.performed -= Move;
            _moveAction.canceled -= Move;
        
            _interactAction.performed -= Interact;
        
            _lookAction.performed -= Look;
            _lookAction.canceled -= Look;
        
            _crouchAction.performed -= Crouch;
            _crouchAction.canceled -= Crouch;
        
            _sprintAction.performed -= Sprint;
            _sprintAction.canceled -= Sprint;
        
            _jumpAction.performed -= Jump;
            _jumpAction.canceled -= Jump;
        }

        public void EnableInput()
        {
            _inputActions.Enable();
        }
    
        public void DisableInput()
        {
            _inputActions.Disable();
        }
        #endregion
    
        #region Input Methods
        private void Move(InputAction.CallbackContext ctx)
        {
            _moveInput = ctx.ReadValue<Vector2>();
        }
    
        private void Interact(InputAction.CallbackContext ctx)
        {
            PlayerInteraction.OnInteract?.Invoke();
        }

        private void Look(InputAction.CallbackContext ctx)
        {
            _lookInput = ctx.ReadValue<Vector2>();
        }

        private void Crouch(InputAction.CallbackContext ctx)
        {
            PlayerCrouch.OnCrouch?.Invoke(ctx.performed);
        }
    
        private void Sprint(InputAction.CallbackContext ctx)
        {
            PlayerSprint.OnSprint?.Invoke(ctx.performed);
        }

        private void Jump(InputAction.CallbackContext ctx)
        {
            PlayerJump.OnJump?.Invoke();
        }
        #endregion
    }
}
