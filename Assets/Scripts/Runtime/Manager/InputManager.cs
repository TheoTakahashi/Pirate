using Game.Runtime.Core;
using R3;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Runtime.Manager
{
    public class InputManager : MonoBehaviour, IUpdatable
    {
        public static InputManager Instance { get; private set; }

        InputSystem_Actions _input;

        public UpdateOrder UpdateOrder => UpdateOrder.Early;

        public readonly Subject<Unit> JumpPerformed = new();
        public readonly Subject<Unit> SprintPerformed = new();
        public readonly Subject<Unit> InteractPerformed = new();
        public readonly Subject<Unit> EscapePerformed = new();

        public Vector2 Move { get; private set; }
        public Vector2 Look { get; private set; }
        public Vector2 CursorPosition { get; private set; }
        public bool Jump { get; private set; }
        public bool JumpHeld => _input.Player.Jump.IsPressed();
        public bool Attack { get; private set; }
        public bool LeftClick { get; private set; }
        public bool RightPress { get; private set; }
        public float Wheel { get; private set; }

        public void Construct(UpdateManager update)
        {
            Instance = this;

            _input = new();
            _input.Enable();

            _input.Player.Jump.performed += OnJumpPerformed;
            _input.Player.Sprint.performed += OnSprintPerformed;
            _input.Player.Interact.performed += OnInteractPerformed;
            _input.UI.Escape.performed += OnEscapePerformed;

            update.Register(this);
        }

        public void SetGameplayInputEnabled(bool enabled)
        {
            if (enabled)
            {
                _input.Player.Enable();
                return;
            }

            _input.Player.Disable();
            Move = Vector2.zero;
            Look = Vector2.zero;
            Jump = false;
            Attack = false;
            LeftClick = false;
        }

        public void OnUpdate(float deltaTime)
        {
            Move = _input.Player.Move.ReadValue<Vector2>();
            Look = _input.Player.Look.ReadValue<Vector2>();
            CursorPosition = _input.UI.Point.ReadValue<Vector2>();
            Jump = _input.Player.Jump.WasPressedThisFrame();
            Attack = _input.Player.Attack.WasPressedThisFrame();
            LeftClick = _input.Player.LeftClick.WasPerformedThisFrame();
            RightPress = _input.UI.RightClick.IsPressed();
            Wheel = _input.UI.ScrollWheel.ReadValue<Vector2>().y;
        }

        public static bool HasMoveInput(Vector2 moveInput) => moveInput.sqrMagnitude > 0.00000001f;

        void OnJumpPerformed(InputAction.CallbackContext ctx) => JumpPerformed.OnNext(Unit.Default);

        void OnSprintPerformed(InputAction.CallbackContext ctx) => SprintPerformed.OnNext(Unit.Default);

        void OnInteractPerformed(InputAction.CallbackContext ctx) => InteractPerformed.OnNext(Unit.Default);

        void OnEscapePerformed(InputAction.CallbackContext ctx) => EscapePerformed.OnNext(Unit.Default);

        void OnDestroy()
        {
            _input.Player.Jump.performed -= OnJumpPerformed;
            _input.Player.Sprint.performed -= OnSprintPerformed;
            _input.Player.Interact.performed -= OnInteractPerformed;
            _input.UI.Escape.performed -= OnEscapePerformed;
            _input.Disable();
            _input.Dispose();
            JumpPerformed.Dispose();
            SprintPerformed.Dispose();
            InteractPerformed.Dispose();
            EscapePerformed.Dispose();
        }
    }
}
