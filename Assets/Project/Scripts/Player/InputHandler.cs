using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour, IInputProvider
{
    public Vector2 MouseDelta { get; private set; }
    public Vector2 MoveInput { get; private set; }
    public float ScrollInput { get; private set; }


    public System.Action OnJump { get; set; }
    public System.Action OnADSPressed { get; set; }
    public System.Action OnADSReleased { get; set; }
    public System.Action OnAttack { get; set; }



    private PlayerAction actions;

    void Awake()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        actions = new PlayerAction();

        actions.Player.Move.performed += ctx => MoveInput = ctx.ReadValue<Vector2>();
        actions.Player.Move.canceled += ctx => MoveInput = Vector2.zero;

        actions.Player.Jump.started += ctx => OnJump?.Invoke();
        actions.Player.Attack.started += ctx => OnAttack?.Invoke();

        actions.Player.ADS.performed += ctx => OnADSPressed?.Invoke();
        actions.Player.ADS.canceled += ctx => OnADSReleased?.Invoke();
    }

    void Update()
    {
        // Look은 마우스 정지 시 0으로 즉각 반응해야 하므로 Update에서 직접 읽기
        MouseDelta = actions.Player.Look.ReadValue<Vector2>();

        Vector2 scrollVector = actions.Player.Scroll.ReadValue<Vector2>();
        ScrollInput = scrollVector.y;
    }

    void OnEnable() {actions?.Enable(); }
    void OnDisable() => actions?.Disable();
}
