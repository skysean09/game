using UnityEngine;

public interface IInputProvider
{
    public Vector2 MouseDelta { get; }
    public Vector2 MoveInput { get; }
    public System.Action OnJump { get; set; }
}
