using UnityEngine;

public class PlayerAttack : MonoBehaviour, IAttackable
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Transform muzzleTransform;
    [SerializeField] private LaserTracer laserPrefab;
    [SerializeField] private GameObject hitImpactPrefab; // 피격 파티클 프리팹

    [Header("Base Attack Settings")]
    [SerializeField] private float baseDamage = 25f;
    [SerializeField] private float baseAttackInterval = 0.2f;
    [SerializeField] private float baseRange = 50f;
    [SerializeField] private LayerMask hitLayer;

    private EffectContainer effectContainer;
    private float nextAttackTime;

    private void Awake()
    {
        effectContainer = GetComponent<EffectContainer>();
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
        if (muzzleTransform == null && cameraTransform != null)
        {
            muzzleTransform = cameraTransform;
        }
    }

    public void Attack()
    {
        if (Time.time < nextAttackTime) return;

        float finalAttackSpeed = effectContainer.GetTotalMultiplier(EffectType.AttackSpeed, 1f);
        float finalInterval = baseAttackInterval / Mathf.Max(0.01f, finalAttackSpeed);
        nextAttackTime = Time.time + finalInterval;

        float finalRange = effectContainer.GetTotalMultiplier(EffectType.AttackRange, baseRange);
        float finalDamage = effectContainer.GetTotalMultiplier(EffectType.AttackDamage, baseDamage);

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        Vector3 targetPoint;

        if (Physics.Raycast(ray, out RaycastHit hit, finalRange, hitLayer))
        {
            targetPoint = hit.point;

            // 1. 적 데미지 전달
            if (hit.collider.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.TakeDamage(finalDamage);
            }

            // 2. 피격 지점에 스파크 파티클 생성 (표면의 반대 방향으로 튀게 회전)
            SpawnHitImpact(hit.point, hit.normal);
        }
        else
        {
            targetPoint = ray.origin + (ray.direction * finalRange);
        }

        SpawnLaser(targetPoint);
    }

    private void SpawnLaser(Vector3 targetPoint)
    {
        if (laserPrefab == null || muzzleTransform == null) return;

        LaserTracer tracer = Instantiate(laserPrefab);
        tracer.Initialize(muzzleTransform.position, targetPoint);
    }

    private void SpawnHitImpact(Vector3 point, Vector3 normal)
    {
        if (hitImpactPrefab == null) return;

        // 충돌 표면의 수직 방향(normal)을 바라보게 파티클 생성
        Instantiate(hitImpactPrefab, point, Quaternion.LookRotation(normal));
    }
}