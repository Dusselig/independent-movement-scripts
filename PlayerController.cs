using System;
using UnityEngine;

namespace _Workdata.Scripts.Player
{
    public class PlayerController : MonoBehaviour
    {
        #region Static Variables

        public static Action<float, float, bool> OnChangeHeight;
        public static Action<float> OnChangeSpeed;
        public static Action<float, float, bool> OnChangeHeadbob;
    
        #endregion
    
        #region Inspector Variables
        [Header("Movement Settings")]
        [SerializeField] private float walkingSpeed = 5f;
        [SerializeField] private float acceleration = 10f;
        [SerializeField] private float deceleration = 12f;
    
        [Header("Jump Settings")]
        [SerializeField] private float jumpHeight = 1.6f;
        [SerializeField] private float timeToJumpApex = 0.45f;
        [SerializeField] private float timeToFall = 0.30f;

        [Header("Ground Settings")]
        [SerializeField] private float groundStickForce = 4f;
        [SerializeField] private float groundCheckDistance = 0.6f;
        [SerializeField] private LayerMask groundMask = 1;
        [SerializeField] private LayerMask slopeMask;
        [SerializeField] private float coyoteTime = 0.2f;
        public float CoyoteTime => coyoteTime;

        [Header("Slide Settings")]
        [SerializeField] private bool slideOnSlope = true;
        [SerializeField] private float slideAcceleration = 6f;
        [SerializeField] private float maxSlideSpeed = 5f;
        [SerializeField] private float slideDeceleration = 8f;
        [SerializeField] private float steepSlopeDownForce = 8f;

    
        [Header("Headbob Settings")]
        [SerializeField] private float walkBobSpeed = 12f;
        [SerializeField] private float walkBobAmount = 0.05f;
    
        [Header("Look Settings")] 
        [SerializeField] private float standingHeight = 1.7f;
        [SerializeField] private float cameraStandingHeight = 1.6f;
    
        [SerializeField] private float lookHorizontalSensitivity = 8f;
        [SerializeField] private float lookVerticalSensitivity = 6f;
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private Vector2 minMaxXRotation = new Vector2(-85f, 85f);
    
        [SerializeField] private bool invertY;

        #endregion
    
        #region Private Variables
    
        private PlayerControlInput _playerControlInput;
        private CharacterController _characterController;
    
        private Vector3 _moveVelocity;
        private Vector3 _targetMoveDirection;
        private Vector2 _lookInput;
        private Vector2 _moveInput;
    
        private RaycastHit _groundHit;
        private RaycastHit _slopeHit;
    
        private Vector3 _slideVelocity;

        private float _verticalVelocity;
        private float _upwardGravity;
        private float _downwardGravity;
        private float _jumpVelocity;
        private float _xRotation;
        private float _currentSpeed;
        private float _currentSlideSpeed;
        private float _currentBobSpeed;
        private float _currentBobAmount;
        private float _defaultHeadbobYPos;
        private float _headbobTimer;
    
        private bool _isGrounded;
        public bool IsGrounded => _isGrounded;

        private bool _isOnSlope;
        private bool _isOnSteepSlope;
    
        #endregion

        #region Unity Events
    
        private void Awake()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        
            _playerControlInput = GetComponent<PlayerControlInput>();
            _characterController = GetComponent<CharacterController>();
        
            _defaultHeadbobYPos = cameraPivot.localPosition.y;
        
            _currentSpeed = walkingSpeed;
            _currentBobAmount = walkBobAmount;
            _currentBobSpeed = walkBobSpeed;
        
            CalculateJumpValues();
        }
    
        private void OnEnable()
        {
            OnChangeHeight += HandleHeight;
            OnChangeSpeed += HandleSpeed;
            OnChangeHeadbob += SetHeadBobSettings;
        }

        private void Start()
        {
            HandleHeight(standingHeight, cameraStandingHeight);
        }

        private void Update()
        {
            ReadInputs();

            CheckGround();
            HandleMovement();
            HandleSlide();
            HandleVerticalMovement();
            ApplyMovement();

            HandleLook();
            HandleHeadbob();
        }

        private void OnDisable()
        {
            OnChangeHeight -= HandleHeight;
            OnChangeSpeed -= HandleSpeed;
            OnChangeHeadbob -= SetHeadBobSettings;
        }

        #endregion
    
        #region Input Methods
        private void ReadInputs()
        {
            _lookInput = _playerControlInput.LookInput;
            _moveInput = _playerControlInput.MoveInput;
        }

        #endregion
    
        #region Handling Methods
    
        private void HandleMovement()
        {
            Vector3 inputDirection = transform.right * _moveInput.x + transform.forward * _moveInput.y;
            inputDirection = Vector3.ClampMagnitude(inputDirection, 1f);

            float targetSpeed = inputDirection.sqrMagnitude > 0.01f ? _currentSpeed : 0f;
            Vector3 desiredVelocity = inputDirection * targetSpeed;

            float smoothRate = targetSpeed > 0f ? acceleration : deceleration;
            _moveVelocity = Vector3.Lerp(_moveVelocity, desiredVelocity, smoothRate * Time.deltaTime);
        }
        private void HandleSlide()
        {
            _slideVelocity = Vector3.zero;

            bool hasSlopeBelow = CheckForSlopeBelow();
            if (!hasSlopeBelow)
            {
                _currentSlideSpeed = Mathf.MoveTowards(_currentSlideSpeed, 0f, slideDeceleration * Time.deltaTime);
                return;
            }

            float slopeAngle = Vector3.Angle(_groundHit.normal, Vector3.up);
            bool isSteepSlope = slopeAngle > _characterController.slopeLimit;

            if (!slideOnSlope || !isSteepSlope)
            {
                _currentSlideSpeed = Mathf.MoveTowards(_currentSlideSpeed, 0f, slideDeceleration * Time.deltaTime);
                return;
            }

            _currentSlideSpeed += slideAcceleration * Time.deltaTime;
            _currentSlideSpeed = Mathf.Clamp(_currentSlideSpeed, 0f, maxSlideSpeed);

            Vector3 slideDirection = Vector3.ProjectOnPlane(Vector3.down, _groundHit.normal).normalized;
            _slideVelocity = slideDirection * _currentSlideSpeed;
        }
    
        private void HandleVerticalMovement()
        {
            if (_isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -groundStickForce;
            }

            float currentGravity = _verticalVelocity > 0f ? _upwardGravity : _downwardGravity;
            _verticalVelocity -= currentGravity * Time.deltaTime;
        }
    
        private void ApplyMovement()
        {
            Vector3 finalMove = _moveVelocity + _slideVelocity;
            finalMove.y = _verticalVelocity;
            _characterController.Move(finalMove * Time.deltaTime);
        }
    
        private void HandleLook()
        {
            float mouseX = _lookInput.x * lookHorizontalSensitivity;
            float mouseY = (invertY ? -1 : 1) * _lookInput.y * lookVerticalSensitivity; 
        
            _xRotation -= mouseY;
            _xRotation = Mathf.Clamp(_xRotation, minMaxXRotation.x, minMaxXRotation.y);
        
            cameraPivot.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
            transform.Rotate(Vector3.up * mouseX);
        }
    
        public void Jump()
        {
            _verticalVelocity = _jumpVelocity;
        }
    
        private void HandleHeight(float height, float cameraHeight, bool isStanding = false)
        {
            if (isStanding)
            {
                height = standingHeight;
                cameraHeight = cameraStandingHeight;
            }
        
            _characterController.center = new Vector3(0, height / 2, 0);
            _characterController.height = height;
        
            cameraPivot.localPosition = new Vector3(0, cameraHeight, 0);
            _defaultHeadbobYPos = cameraHeight;

        }

        private void HandleSpeed(float speed)
        {
            if(Mathf.Approximately(speed, -1)) speed = walkingSpeed;
        
            _currentSpeed = speed;
        }

        private void HandleHeadbob()
        {
            bool isMoving = _moveInput.sqrMagnitude > 0.01f && _isGrounded;

            float targetY = _defaultHeadbobYPos;

            if (isMoving)
            {
                _headbobTimer += Time.deltaTime * _currentBobSpeed;
                targetY += Mathf.Sin(_headbobTimer) * _currentBobAmount;

                if (_headbobTimer > Mathf.PI * 2f)
                {
                    _headbobTimer -= Mathf.PI * 2f;
                }
            }

            Vector3 pos = cameraPivot.localPosition;
            pos.y = Mathf.Lerp(pos.y, targetY, Time.deltaTime * 10f);
            cameraPivot.localPosition = pos;
        }

        private void SetHeadBobSettings(float speed, float amount, bool isStanding)
        {
            if (isStanding)
            {
                speed = walkBobSpeed;
                amount = walkBobAmount;
            }
            _currentBobSpeed = speed;
            _currentBobAmount = amount;
        }

        #endregion

        #region Calculations

        private void CalculateJumpValues()
        {
            _jumpVelocity = (2f * jumpHeight) / timeToJumpApex;
            _upwardGravity = (2f * jumpHeight) / (timeToJumpApex * timeToJumpApex);
            _downwardGravity = (2f * jumpHeight) / (timeToFall * timeToFall);
        }

        #endregion
    
    
        #region Ground Methods
    
        private void CheckGround()
        {
            _isGrounded = CheckForGroundBelow();

            _isOnSlope = CheckForSlopeBelow();

            if (_isOnSlope)
            {
                float slopeAngle = Vector3.Angle(_slopeHit.normal, Vector3.up);
                _isOnSteepSlope = slopeAngle > _characterController.slopeLimit;
            }
            else
            {
                _isOnSteepSlope = false;
            }
        }
    
        private bool CheckForGroundBelow()
        {
            return Physics.SphereCast(
                transform.position + Vector3.up * 0.2f,
                0.15f,
                Vector3.down,
                out _groundHit,
                groundCheckDistance,
                groundMask,
                QueryTriggerInteraction.Ignore);
        }
    
        private bool CheckForSlopeBelow()
        {
            Debug.DrawRay(transform.position + Vector3.up * 0.1f, Vector3.down * groundCheckDistance);
            return Physics.SphereCast(
                transform.position + Vector3.up * 0.1f,
                0.10f,
                Vector3.down,
                out _groundHit,
                groundCheckDistance,
                slopeMask,
                QueryTriggerInteraction.Ignore);
        }
    
        #endregion
    }
}
