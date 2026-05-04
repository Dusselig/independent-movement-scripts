using System;
using _Workdata.Scripts;
using _Workdata.Scripts.Player;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerCrouch : MonoBehaviour
{
    private enum CrouchSetting{Hold, Toggle}
    private enum CrouchState {Standing, Crouching}

    public static Action<bool> OnCrouch;
    
    #region Inspector Variables
    [Header("Crouch Setting")]
    [SerializeField] private CrouchSetting crouchSetting;

    [SerializeField] private float cameraCrouchingHeight = .9f;
    [SerializeField] private float crouchingHeight = 1f;
    [SerializeField] private float crouchingSpeed = 2f;
    
    [Header("Headbob Settings")]
    [SerializeField] private float crouchBobSpeed = 8f;
    [SerializeField] private float crouchBobAmount = 0.025f;
    
    [Header("Crouch State")]
    [SerializeField] private CrouchState crouchState;
    
    [Header("Crouch VFX")]
    [SerializeField] private Volume crouchVolume;
    [SerializeField] private float crouchVolumeWeight = .75f;
    #endregion

    #region Unity Events

    private void OnEnable()
    {
        OnCrouch += Crouch;
    }

    private void OnDisable()
    {
        OnCrouch -= Crouch;
    }
    
    #endregion
    
    #region Handler Methods

    private void Crouch(bool isPressed)
    {
        switch (crouchSetting)
        {
            case CrouchSetting.Hold:
                if (isPressed)
                {
                   CrouchInitiate();
                   return;
                }
                CrouchRelease();
                
                break;
            
            case CrouchSetting.Toggle:
                if (!isPressed) return;

                if (crouchState == CrouchState.Crouching)
                {
                    CrouchRelease();
                    return;
                }
                CrouchInitiate();
                break;
        }
    }

    private void CrouchInitiate()
    {
        PlayerController.OnChangeHeight(crouchingHeight, cameraCrouchingHeight, false);
        PlayerController.OnChangeHeadbob(crouchBobSpeed, crouchBobAmount, false);
        
        PlayerController.OnChangeSpeed(crouchingSpeed);

        GlobalVolumeManager.OnVolumeChanged(crouchVolume, crouchVolumeWeight);
        
        crouchState = CrouchState.Crouching;
    }

    private void CrouchRelease()
    {
        PlayerController.OnChangeHeight(0, 0, true);
        PlayerController.OnChangeHeadbob(0, 0, true);
        
        PlayerController.OnChangeSpeed(-1);
        
        GlobalVolumeManager.OnVolumeReset();
        
        crouchState = CrouchState.Standing;
    }
    
    #endregion
    
}
