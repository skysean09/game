using UnityEngine;

public interface IInputProvider
{
    public Vector2 MouseDelta { get; }
    public Vector2 MoveInput { get; }

    public float ScrollInput { get; }

    public System.Action OnAttack { get; set; }
    public System.Action OnJump { get; set; }
    public System.Action OnADSPressed { get; set; }
    public System.Action OnADSReleased { get; set; }
    public System.Action OnDash { get; set; } // 대시 액션 추가
}