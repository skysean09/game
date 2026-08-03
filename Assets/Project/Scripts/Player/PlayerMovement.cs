using UnityEngine;

public class PlayerMovement : MonoBehaviour, IMoveable
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpHeight = 2f;
    [SerializeField] private float gravity = -15f;

    private CharacterController controller;
    private Vector3 velocity;
    private Vector2 currentInput;
    private bool isGrounded;
    private EffectContainer effectContainer;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        effectContainer = GetComponent<EffectContainer>();
    }

    public void Move(Vector2 input) => currentInput = input;

    private void Update()
    {
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // 작은 음수로 설정하여 땅에 붙어 있도록 함
        }

        velocity.y += gravity * Time.deltaTime;

        Vector3 moveDir = transform.right * currentInput.x + transform.forward * currentInput.y;

        float finalSpeed = effectContainer.GetTotalMultiplier(EffectType.MoveSpeed, moveSpeed);

        Vector3 finalMove = (moveDir * finalSpeed) + velocity;
        controller.Move(finalMove * Time.deltaTime);
    }

    public void Jump()
    {
        if (isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }
}
