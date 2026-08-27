using UnityEngine;

public class InputHandler : MonoBehaviour, IInputProvider
{
    [Header("Key Bindings")]
    [SerializeField] private KeyCode dashKey = KeyCode.LeftShift;
    [SerializeField] private KeyCode jumpKey = KeyCode.Space;
    [SerializeField] private KeyCode attackKey = KeyCode.Mouse0;
    [SerializeField] private KeyCode adsKey = KeyCode.Mouse1;

    public Vector2 MouseDelta { get; private set; }
    public Vector2 MoveInput { get; private set; }
    public float ScrollInput { get; private set; }

    public System.Action OnAttack { get; set; }
    public System.Action OnJump { get; set; }
    public System.Action OnADSPressed { get; set; }
    public System.Action OnADSReleased { get; set; }
    public System.Action OnDash { get; set; }

    private void Start()
    {
        SetCursorLock(true);
    }

    private void Update()
    {
        // 커서 토글 (Esc로 해제, 화면 클릭 시 다시 잠금)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SetCursorLock(false);
        }
        else if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
        {
            SetCursorLock(true);
        }

        // 1. 축/델타 입력 수집
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        MoveInput = new Vector2(moveX, moveY).normalized;

        float mouseX = Input.GetAxisRaw("Mouse X");
        float mouseY = Input.GetAxisRaw("Mouse Y");
        MouseDelta = new Vector2(mouseX, mouseY);

        ScrollInput = Input.GetAxis("Mouse ScrollWheel");

        // 2. 공격 입력
        if (Input.GetKey(attackKey))
        {
            OnAttack?.Invoke();
        }

        // 3. 점프 입력
        if (Input.GetKeyDown(jumpKey))
        {
            OnJump?.Invoke();
        }

        // 4. 조준(ADS) 입력
        if (Input.GetKeyDown(adsKey))
        {
            OnADSPressed?.Invoke();
        }
        else if (Input.GetKeyUp(adsKey))
        {
            OnADSReleased?.Invoke();
        }

        // 5. 대시 입력
        if (Input.GetKeyDown(dashKey))
        {
            OnDash?.Invoke();
        }
    }

    private void SetCursorLock(bool isLocked)
    {
        Cursor.lockState = isLocked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !isLocked;
    }
}