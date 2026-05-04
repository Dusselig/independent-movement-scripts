using System;
using _Workdata.Scripts.Player;
using UnityEngine;

public class PlayerSprint : MonoBehaviour
{
    private enum SprintSetting{Hold, Toggle}
    private enum SprintState{Walking, Sprinting}
    
    public static Action<bool> OnSprint;
    
    [Header("Sprint Settings")]
    [SerializeField] private SprintSetting sprintSetting;
    [SerializeField] private float sprintingSpeed = 9f;
    
    [Header("Headbob Settings")]
    [SerializeField] private float sprintBobSpeed = 16f;
    [SerializeField] private float sprintBobAmount = 0.1f;
    
    [Header("Sprint State")]
    [SerializeField] private SprintState sprintState;

    private void OnEnable()
    {
        OnSprint += Sprint;
    }

    private void OnDisable()
    {
        OnSprint -= Sprint;
    }
    
    private void Sprint(bool isPressed)
    {
        //TODO: Ignore Sprint when crouching -> PlayerStateScript
        
        switch (sprintSetting)
        {
            case SprintSetting.Hold:
                if (isPressed)
                {
                    SprintInitiate();
                }
                else
                {
                    SprintRelease();
                }
                break;
            
            case SprintSetting.Toggle:

                if (isPressed)
                {
                    if (sprintState == SprintState.Sprinting)
                    {
                        SprintRelease();
                        return;
                    }

                    SprintInitiate();
                }
                break;
        }
    }
    
    private void SprintInitiate()
    {
        PlayerController.OnChangeSpeed(sprintingSpeed);
        PlayerController.OnChangeHeadbob(sprintBobSpeed, sprintBobAmount, false);
        sprintState = SprintState.Sprinting;
    }

    private void SprintRelease()
    {
        PlayerController.OnChangeHeadbob(0, 0, true);
        PlayerController.OnChangeSpeed(-1);
        sprintState = SprintState.Walking;
    }
}
