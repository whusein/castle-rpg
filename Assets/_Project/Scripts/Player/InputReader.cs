using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CastleRPG.Player
{
    /// <summary>
    /// Reads the Gameplay action map from Settings/GameInput.inputactions.
    /// Keyboard, gamepad and the on-screen stick all drive the same actions,
    /// so gameplay code never checks which device is in use.
    /// </summary>
    public sealed class InputReader : MonoBehaviour
    {
        [SerializeField] private InputActionAsset actions;

        private InputAction move, attack, dodge, swap, interact, pause;

        public Vector2 Move => move != null ? move.ReadValue<Vector2>() : Vector2.zero;
        public event Action Attack, Dodge, Swap, Interact, Pause;

        private void Awake()
        {
            if (actions == null) { Debug.LogError("InputReader needs the GameInput asset.", this); enabled = false; return; }
            var map = actions.FindActionMap("Gameplay", throwIfNotFound: true);
            move = map.FindAction("Move", true);
            attack = map.FindAction("Attack", true);
            dodge = map.FindAction("Dodge", true);
            swap = map.FindAction("Swap", true);
            interact = map.FindAction("Interact", true);
            pause = map.FindAction("Pause", true);
        }

        private void OnEnable()
        {
            if (move == null) return;
            attack.performed += OnAttack;
            dodge.performed += OnDodge;
            swap.performed += OnSwap;
            interact.performed += OnInteract;
            pause.performed += OnPause;
            actions.FindActionMap("Gameplay").Enable();
        }

        private void OnDisable()
        {
            if (move == null) return;
            attack.performed -= OnAttack;
            dodge.performed -= OnDodge;
            swap.performed -= OnSwap;
            interact.performed -= OnInteract;
            pause.performed -= OnPause;
            actions.FindActionMap("Gameplay").Disable();
        }

        private void OnAttack(InputAction.CallbackContext _) => Attack?.Invoke();
        private void OnDodge(InputAction.CallbackContext _) => Dodge?.Invoke();
        private void OnSwap(InputAction.CallbackContext _) => Swap?.Invoke();
        private void OnInteract(InputAction.CallbackContext _) => Interact?.Invoke();
        private void OnPause(InputAction.CallbackContext _) => Pause?.Invoke();
    }
}
