using System.Collections.Generic;
using UnityEngine;

public class EffectContainer : MonoBehaviour
{
    private readonly List<StatusEffect> activeEffects = new List<StatusEffect>();

    public void AddEffect(StatusEffect effect)
    {
        activeEffects.Add(effect);
    }

    public void RemoveEffectsFromSource(object source)
    {
         activeEffects.RemoveAll(e => e.Source == source);
    }

    public float GetTotalMultiplier(EffectType type, float baseValue)
    {
        float flatAdd = 0f;
        float percentMult = 1f;
        float? overrideValue = null;

        for(int i = 0; i < activeEffects.Count; i++)
        {
            if (activeEffects[i].Type != type) continue;
            
            switch (activeEffects[i].ModType)
            {
                case ModifyType.Override:
                    overrideValue = activeEffects[i].Value;
                    break;
                case ModifyType.Flat:
                    flatAdd += activeEffects[i].Value;
                    break;
                case ModifyType.Percent:
                    percentMult *= activeEffects[i].Value;
                    break;
            }
        }
        if(overrideValue != null) return overrideValue.Value;
        else return (baseValue + flatAdd) * percentMult;
    }
}