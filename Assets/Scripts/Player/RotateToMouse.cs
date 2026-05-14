using UnityEngine;

public class RotateToMouse : MonoBehaviour, IRotatable
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    [Header("Rotation Settings")]
    [SerializeField]  private float rotCamXAxisSpeed = 5f;
    [SerializeField]  private float rotCamYAxisSpeed = 5f;

    [Header("Rotation Limits")]
    [SerializeField]  private float limitMinX = -80;
    [SerializeField]  private float limitMaxX = 80;

    private float eulerAngleX;
    private float eulerAngleY;

    public void UpdateRotate(float mouseX, float mouseY)
    {
        eulerAngleX -= mouseY * rotCamXAxisSpeed * Time.deltaTime;
        eulerAngleX =  Mathf.Clamp(eulerAngleX, limitMinX, limitMaxX);

        eulerAngleY += mouseX * rotCamYAxisSpeed * Time.deltaTime;

        cameraTransform.localRotation = Quaternion.Euler(eulerAngleX, 0, 0);

        transform.rotation = Quaternion.Euler(0, eulerAngleY, 0);
    }
}
