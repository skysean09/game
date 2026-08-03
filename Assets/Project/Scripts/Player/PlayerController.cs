using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private IInputProvider input;
    private IRotatable rotate;
    private IMoveable move;
    private CameraController cameraZoom;
    private PlayerStats playerStats;

    private void Awake()
    {
        input = GetComponent<IInputProvider>();
        rotate = GetComponent<IRotatable>();
        move = GetComponent<IMoveable>();
        cameraZoom = GetComponent<CameraController>();
        playerStats = GetComponent<PlayerStats>();

        input.OnJump += move.Jump;
        input.OnADSPressed += playerStats.StartADS;
        input.OnADSReleased += playerStats.StopADS;
    }

    private void Update()
    {
        rotate.UpdateRotate(input.MouseDelta.x, input.MouseDelta.y);
        move.Move(input.MoveInput);
        cameraZoom.UpdateZoom(input.ScrollInput);
    }
}
