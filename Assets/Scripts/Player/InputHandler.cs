using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour, IInputProvider
{
    public Vector2 MouseDelta { get; private set; }
    public Vector2 MoveInput { get; private set; }
    public System.Action OnJump { get; set; }

    private PlayerAction actions;

    void Awake()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        actions = new PlayerAction();

        actions.Player.Move.performed += ctx => MoveInput = ctx.ReadValue<Vector2>();
        actions.Player.Move.canceled += ctx => MoveInput = Vector2.zero;

        actions.Player.Look.performed += ctx => MouseDelta = ctx.ReadValue<Vector2>();
        actions.Player.Look.canceled += ctx => MouseDelta = Vector2.zero;

        actions.Player.Jump.started += ctx => OnJump?.Invoke();
    }

    void Update()
    {
        // Look은 마우스 정지 시 0으로 즉각 반응해야 하므로 Update에서 직접 읽기
        MouseDelta = actions.Player.Look.ReadValue<Vector2>();
    }

    void OnEnable() => actions.Enable();
    void OnDisable() => actions.Disable();
}
