using UnityEngine;

public class RotateToMouse : MonoBehaviour, IRotatable
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    [Header("Rotation Settings")]
    [SerializeField]  private float baseRotSpeed = 0.5f;

    private float rotCamAxisSpeed;

    [Header("Rotation Limits")]
    [SerializeField]  private float limitMinX = -80;
    [SerializeField]  private float limitMaxX = 80;

    private float eulerAngleX;
    private float eulerAngleY;
    private EffectContainer effectContainer;

    private void Awake()
    {
        effectContainer = GetComponent<EffectContainer>();
    }


    public void UpdateRotate(float mouseX, float mouseY)
    {
        rotCamAxisSpeed = effectContainer.GetTotalMultiplier(EffectType.RotationSpeed, baseRotSpeed);

        eulerAngleX -= mouseY * rotCamAxisSpeed;
        eulerAngleX =  Mathf.Clamp(eulerAngleX, limitMinX, limitMaxX);

        eulerAngleY += mouseX * rotCamAxisSpeed;

        cameraTransform.localRotation = Quaternion.Euler(eulerAngleX, 0, 0);
        transform.rotation = Quaternion.Euler(0, eulerAngleY, 0);
    }
}
