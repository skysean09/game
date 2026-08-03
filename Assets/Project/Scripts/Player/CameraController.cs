using UnityEditor.MPE;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Camera targetCamera;

    [Header("Zoom Settings")]
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private float normalFOV = 60f;

    [Header("Nomal FOV Settings(Wheel Scroll)")]
    [SerializeField] private float minFOV = 40f;
    [SerializeField] private float maxFOV = 70f;
    [SerializeField] private float scrollSpeed = 10f;

    private EffectContainer effectContainer;


    private float currentFOV;
    private float targetFOV;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
        currentFOV = normalFOV;
        targetFOV = currentFOV;

        effectContainer = GetComponent<EffectContainer>();
    }

    public void UpdateZoom(float scrollDelta)
    {
        currentFOV -= scrollDelta * scrollSpeed;
        currentFOV = Mathf.Clamp(currentFOV, minFOV, maxFOV);

        targetFOV = effectContainer.GetTotalMultiplier(EffectType.Zoom, currentFOV);

        targetCamera.fieldOfView = Mathf.Lerp(targetCamera.fieldOfView, targetFOV, zoomSpeed * Time.deltaTime);
    }
}