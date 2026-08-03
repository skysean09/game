using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("ADS Settings")]
    [SerializeField] private float adsMoveSpeedMultiplier = 0.5f;
    [SerializeField] private float adsRotationSpeedMultiplier = 0.1f;
    [SerializeField] private float adsZoomFOV = 10f;

    private EffectContainer effectContainer;

    private void Awake()
    {
        effectContainer = GetComponent<EffectContainer>();
    }

    public void StartADS()
    {
        effectContainer.RemoveEffectsFromSource(this);
        effectContainer.AddEffect(new StatusEffect(EffectType.MoveSpeed, ModifyType.Percent, adsMoveSpeedMultiplier, this));
        effectContainer.AddEffect(new StatusEffect(EffectType.RotationSpeed, ModifyType.Percent, adsRotationSpeedMultiplier, this));
        effectContainer.AddEffect(new StatusEffect(EffectType.Zoom, ModifyType.Override, adsZoomFOV, this));
    }
    public void StopADS()
    {
        effectContainer.RemoveEffectsFromSource(this);
    }
}
