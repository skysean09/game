using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private IInputProvider input;

    private IRotatable rotate;
    private IMoveable move;

    private void Awake()
    {
        input = GetComponent<IInputProvider>();

        rotate = GetComponent<IRotatable>();
        move = GetComponent<IMoveable>();
        input.OnJump += move.Jump;
    }

    private void Update()
    {
        rotate.UpdateRotate(input.MouseDelta.x, input.MouseDelta.y);
        move.Move(input.MoveInput);
    }
}
