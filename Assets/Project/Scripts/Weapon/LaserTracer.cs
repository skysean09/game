using System.Collections;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LaserTracer : MonoBehaviour
{
    [SerializeField] private float speed = 250f;      // 날아가는 속도
    [SerializeField] private float tracerLength = 2f; // 레이저 선의 길이

    private LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    public void Initialize(Vector3 startPoint, Vector3 targetPoint)
    {
        StartCoroutine(ShootRoutine(startPoint, targetPoint));
    }

    private IEnumerator ShootRoutine(Vector3 start, Vector3 target)
    {
        Vector3 direction = (target - start).normalized;
        float totalDistance = Vector3.Distance(start, target);
        float currentDistance = 0f;

        while (currentDistance < totalDistance)
        {
            currentDistance += speed * Time.deltaTime;
            Vector3 head = start + direction * Mathf.Min(currentDistance, totalDistance);
            Vector3 tail = start + direction * Mathf.Max(0f, currentDistance - tracerLength);

            lineRenderer.SetPosition(0, tail);
            lineRenderer.SetPosition(1, head);

            yield return null;
        }

        Destroy(gameObject);
    }
}