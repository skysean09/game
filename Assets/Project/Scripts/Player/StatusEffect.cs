public enum EffectType
{
    MoveSpeed,
    RotationSpeed,
    Zoom,
    AttackSpeed, AttackDamage, AttackRange,
}

public enum ModifyType
{
    Flat, Percent, Override
}

public class StatusEffect
{
    public EffectType Type { get; private set; }
    public ModifyType ModType { get; private set; }
    public float Value { get; private set; }    
    public object Source { get; private set; }

    public StatusEffect(EffectType type, ModifyType modtype, float value, object source)
    {
        Type = type;
        ModType = modtype; 
        Value = value;
        Source = source;
    }
}
