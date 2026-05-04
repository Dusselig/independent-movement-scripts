using System;
using _Workdata.Scripts.Interactions;
using UnityEngine;

namespace _Workdata.Scripts.Player.Interactions
{
    public class PlayerInteraction : MonoBehaviour
    {
        public static Action<BaseInteractable> SetInteraction;
        public static Action OnInteract;
    
        private BaseInteractable _currentInteractable;

        private void OnEnable()
        {
            SetInteraction += SetInteractable;
            OnInteract += Interact;
        }

        private void OnDisable()
        {
            SetInteraction -= SetInteractable;
            OnInteract -= Interact;
        }

        private void SetInteractable(BaseInteractable baseInteractable)
        {
            _currentInteractable = baseInteractable;
        }

        private void Interact()
        {
            print("Check");
            if (!_currentInteractable) return;
            print("Interact");
            _currentInteractable.Interact();
        }
    }
}
