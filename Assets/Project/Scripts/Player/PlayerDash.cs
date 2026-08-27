using System.Collections;
using UnityEngine;

public class PlayerDash : MonoBehaviour
{
    [Header("Dash Settings")]
    [SerializeField] private float dashDistance = 7f;
    [SerializeField] private float dashDuration = 0.08f;
    [SerializeField] private float dashCooldown = 3f;
    [SerializeField] private LayerMask obstacleLayer;

    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    private CharacterController characterController;
    private IInputProvider inputProvider;
    private float lastDashTime = -999f;
    private bool isDashing;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        inputProvider = GetComponent<IInputProvider>();

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    private void OnEnable()
    {
        if (inputProvider != null)
        {
            inputProvider.OnDash += TryDash;
        }
    }

    private void OnDisable()
    {
        if (inputProvider != null)
        {
            inputProvider.OnDash -= TryDash;
        }
    }

    public void TryDash()
    {
        if (isDashing || Time.time < lastDashTime + dashCooldown) return;

        StartCoroutine(DashRoutine());
    }

    private IEnumerator DashRoutine()
    {
        isDashing = true;
        lastDashTime = Time.time;

        // 카메라 시선 수평 방향 계산 (수직 각도 배제)
        Vector3 dashDirection = cameraTransform.forward;
        dashDirection.y = 0f;
        dashDirection.Normalize();

        if (dashDirection == Vector3.zero)
        {
            dashDirection = transform.forward;
        }

        // 벽 뚫기 방지: 장애물 거리 감지
        float targetDistance = dashDistance;
        float radius = characterController != null ? characterController.radius : 0.5f;

        if (Physics.SphereCast(transform.position, radius, dashDirection, out RaycastHit hit, dashDistance, obstacleLayer))
        {
            targetDistance = Mathf.Max(0f, hit.distance - 0.1f);
        }

        float speed = targetDistance / dashDuration;
        float elapsed = 0f;

        while (elapsed < dashDuration)
        {
            float deltaTime = Time.deltaTime;
            Vector3 moveStep = dashDirection * (speed * deltaTime);

            if (characterController != null)
            {
                characterController.Move(moveStep);
            }
            else
            {
                transform.position += moveStep;
            }

            elapsed += deltaTime;
            yield return null;
        }

        isDashing = false;
    }
}