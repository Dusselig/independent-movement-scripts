using System;
using _Workdata.Scripts.Player;
using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    public static Action OnJump;
    
    [Header("Jump Settings")]
    [SerializeField] private float jumpBufferTime = 0.15f;

    private PlayerController _playerController;

    private float _lastJumpPressedTime = -999f;
    private float _lastGroundedTime = -999f;

    private void Awake()
    {
        _playerController = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        OnJump += BufferJumpInput;
    }

    private void Update()
    {
        TrackGroundedTime();
    }
    
    private void OnDisable()
    {
        OnJump -= BufferJumpInput;
    }
    
    private void TrackGroundedTime()
    {
        if (_playerController.IsGrounded)
        {
            _lastGroundedTime = Time.time;
        }
    }
    private void BufferJumpInput()
    {
        _lastJumpPressedTime = Time.time;
        TryJump();
    }

    private void TryJump()
    {
        bool hasBufferedJump = Time.time <= _lastJumpPressedTime + jumpBufferTime;
        bool hasCoyoteWindow = Time.time <= _lastGroundedTime + _playerController.CoyoteTime;

        if (!hasBufferedJump) return;
        if (!hasCoyoteWindow) return;
        if (!_playerController.IsGrounded) return;
        
        _playerController.Jump();

        _lastJumpPressedTime = -999f;
        _lastGroundedTime = -999f;
    }
}
