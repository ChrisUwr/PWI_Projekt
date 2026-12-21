
using UnityEngine;
using System.Collections;

public class EntityStatusEffects : MonoBehaviour
{
    [Tooltip("Implemented in PlayerMovement.cs")]
    [SerializeField] private StatusEffectStats movementSpeedBoost;

    [Tooltip("Implemented in PlayerAttack.cs")]
    [SerializeField] private StatusEffectStats attackSpeedBoost;

    [Tooltip("Not implemented yet")]
    [SerializeField] private StatusEffectStats damageBoost;

    [Tooltip("Not implemented yet")]
    [SerializeField] private StatusEffectStats shieldBoost;

    [Tooltip("Not implemented yet")]
    [SerializeField] private StatusEffectStats passiveHealingBoost;

    [System.Serializable]
    public class StatusEffectStats
    {
        [Range(0f, 1f)]
        public float BuffStrength;

        [Range(0f, 1f)]
        public float DebuffStrength;

        [System.NonSerialized]
        public Coroutine BuffCoroutine;

        [System.NonSerialized]
        public Coroutine DebuffCoroutine;

        public float TotalStrength => BuffStrength - DebuffStrength;

        public void ResetEffect()
        {
            BuffStrength = 0f;
            DebuffStrength = 0f;

            BuffCoroutine = null;
            DebuffCoroutine = null;
        }
    }

    public enum StatusEffectType
    {
        Buff, Debuff
    }

    public enum StatusEffect
    {
        None,
        MovementSpeed,
        AttackSpeed,
        Damage,
        Shield,
        PassiveHealing
    }

    // UNUSED - reserved for future expansion.
    // SpecialEffect types will have their own ApplySpecialEffect() method,
    // handling each effect individually through a switch statement.
    // These effects go beyond ordinary stat modifications and may require
    // additional properties, variables, or custom logic.
    public enum SpecialEffect
    {
        None,
        Poison,
        Healing,
        InstantDamage,
        InstantHealth
    }

    public float GetStatValue(StatusEffect stat, float rawValue)
    {
        if(stat == StatusEffect.None)
            return rawValue;

        float strength = GetEffectReference(stat).TotalStrength;

        return rawValue *(1f + strength);
    }

    public void RemoveAllEffects()
    {
        ResetEffect(movementSpeedBoost);
        ResetEffect(attackSpeedBoost);
        ResetEffect(damageBoost);
        ResetEffect(shieldBoost);
        ResetEffect(passiveHealingBoost);
    }

    private void ResetEffect(StatusEffectStats stats)
    {
        if(stats == null)
            return;

        if(stats.BuffCoroutine != null)
            StopCoroutine(stats.BuffCoroutine);

        if(stats.DebuffCoroutine != null)
            StopCoroutine(stats.DebuffCoroutine);

        stats.ResetEffect();
    }

    public void ApplyEffect(Potion potion)
    {
        ApplyEffect(potion.Effect, potion.EffectType, potion.Strength, potion.Duration);
    }

    public void ApplyEffect(StatusEffect effect, StatusEffectType type, float strength, float duration)
    {
        StatusEffectStats stats = GetEffectReference(effect);

        if(stats == null)
            return;

        ref float effectStrength = ref GetEffectStrengthReference(stats, type);

        // Do not apply the same effect if entity already has this effect with higher strength
        if(effectStrength > strength)
            return;

        ref Coroutine previousCoroutine = ref (type == StatusEffectType.Buff
            ? ref stats.BuffCoroutine
            : ref stats.DebuffCoroutine);

        // Stop previous coroutine if one exists
        if(previousCoroutine != null)
            StopCoroutine(previousCoroutine);

        // Start replacement coroutine
        previousCoroutine = StartCoroutine(EffectCoroutine(stats, type, strength, duration));
    }

    private IEnumerator EffectCoroutine(StatusEffectStats stats, StatusEffectType type, float strength, float duration)
    {
        if(type == StatusEffectType.Buff)
            stats.BuffStrength = strength;
        else
            stats.DebuffStrength = strength;

        yield return new WaitForSeconds(duration);

        if(type == StatusEffectType.Buff)
        {
            stats.BuffStrength = 0f;
            stats.BuffCoroutine = null;
        }
        else
        {
            stats.DebuffStrength = 0f;
            stats.DebuffCoroutine = null;
        }
    }

    private StatusEffectStats GetEffectReference(StatusEffect effect)
    {
        return effect switch
        {
            StatusEffect.MovementSpeed => movementSpeedBoost,
            StatusEffect.AttackSpeed => attackSpeedBoost,
            StatusEffect.Damage => damageBoost,
            StatusEffect.Shield => shieldBoost,
            StatusEffect.PassiveHealing => passiveHealingBoost,

            _ => throw new System.ArgumentException("Invalid status effect.", nameof(effect))
        };
    }

    private ref float GetEffectStrengthReference(StatusEffectStats stats, StatusEffectType type)
    {
        return ref(type == StatusEffectType.Buff
            ? ref stats.BuffStrength
            : ref stats.DebuffStrength);
    }
}
