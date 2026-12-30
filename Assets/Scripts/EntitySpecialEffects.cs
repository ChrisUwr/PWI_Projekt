using UnityEngine;
using System.Collections;

[RequireComponent(typeof(EntityHealth))]
public class EntitySpecialEffects : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Co ile sekund działa otrucie i regeneracja")]
    [SerializeField] private float tickInterval = 1f;

    [Header("Active effects (debug)")]
    [SerializeField, ReadOnly] private float poisonTimeLeft;
    [SerializeField, ReadOnly] private int poisonDamagePerTick;
    [SerializeField, ReadOnly] private float regenTimeLeft;
    [SerializeField, ReadOnly] private int regenHealPerTick;

    private float poisonTickTimer;
    private float regenTickTimer;

    private EntityHealth entityHealth;
    private PlayerMovement playerMovement;
    private PlayerAttack playerAttack;
    private SpriteRenderer spriteRenderer;

    public enum SpecialEffect
    {
        None,
        Poison,
        Healing,
        InstantDamage,
        InstantHealth,
        Freezing,
        Burning,
        Vampire, // hitting enemies heals you
        Thorns, // enemies who deal damage to you get damaged back
        Electrocution, // deals damage over time + stuns each tick
        Grounded, // you cannot move but can attack
        Explosion,
        Invisibility // hides sprite
    }

    public bool IsPoisoned => poisonTimeLeft > 0f;
    public bool IsRegenerating => regenTimeLeft > 0f;

    private void Awake()
    {
        entityHealth = GetComponent<EntityHealth>();
        playerMovement = GetComponent<PlayerMovement>();
        playerAttack = GetComponent<PlayerAttack>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void ApplySpecialEffect(SpecialEffect effect, int strength, float duration)
    {
        switch (effect)
        {
            case SpecialEffect.Poison:
                ApplyPoison(strength, duration);
                break;
            case SpecialEffect.Healing:
                ApplyRegeneration(strength, duration);
                break;
            case SpecialEffect.InstantDamage:
                entityHealth.TakeDamage(strength);
                break;
            case SpecialEffect.InstantHealth:
                entityHealth.Heal(strength);
                break;
            case SpecialEffect.Freezing:
                ApplyFreeze(duration);
                break;
            case SpecialEffect.Grounded:
                ApplyGrounded(duration);
                break;
            case SpecialEffect.Invisibility:
                ApplyInvisibility(duration);
                break;
        }
    }

    public void ApplyInvisibility(float duration)
    {
        StartCoroutine(InvisibilityCoroutine(duration));
    }

    private IEnumerator InvisibilityCoroutine(float duration)
    {
        if(spriteRenderer)
            spriteRenderer.enabled = false;

        yield return new WaitForSeconds(duration);

        if(spriteRenderer)
            spriteRenderer.enabled = true;
    }

    public void ApplyFreeze(float duration)
    {
        StartCoroutine(FreezeCoroutine(duration));
    }

    private IEnumerator FreezeCoroutine(float duration)
    {
        if(playerMovement)
            playerMovement.canMove = false;
        if(playerAttack)
            playerAttack.canAttack = false;

        yield return new WaitForSeconds(duration);

        if(playerMovement)
            playerMovement.canMove = true;
        if(playerAttack)
            playerAttack.canAttack = true;
    }

    public void ApplyGrounded(float duration)
    {
        StartCoroutine(GroundedCoroutine(duration));
    }

    private IEnumerator GroundedCoroutine(float duration)
    {
        if(playerMovement)
            playerMovement.canMove = false;

        yield return new WaitForSeconds(duration);

        if(playerMovement)
            playerMovement.canMove = true;
    }

    public void ApplyPoison(int damagePerTick, float duration)
    {
        // Słabsza trucizna nie nadpisuje mocniejszej, tak jak w EntityStatusEffects
        if (IsPoisoned && damagePerTick < poisonDamagePerTick)
            return;

        poisonDamagePerTick = damagePerTick;
        poisonTimeLeft = duration;
        poisonTickTimer = 0f;
    }

    public void ApplyRegeneration(int healPerTick, float duration)
    {
        if (IsRegenerating && healPerTick < regenHealPerTick)
            return;

        regenHealPerTick = healPerTick;
        regenTimeLeft = duration;
        regenTickTimer = 0f;
    }

    public void ClearAll()
    {
        poisonTimeLeft = 0f;
        regenTimeLeft = 0f;
        poisonTickTimer = 0f;
        regenTickTimer = 0f;
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        if (IsPoisoned)
        {
            poisonTimeLeft -= dt;
            poisonTickTimer += dt;
            while (poisonTickTimer >= tickInterval)
            {
                poisonTickTimer -= tickInterval;
                entityHealth.TakeDamage(poisonDamagePerTick);
            }
            if (poisonTimeLeft <= 0f)
            {
                poisonTimeLeft = 0f;
                poisonTickTimer = 0f;
            }
        }

        if (IsRegenerating)
        {
            regenTimeLeft -= dt;
            regenTickTimer += dt;
            while (regenTickTimer >= tickInterval)
            {
                regenTickTimer -= tickInterval;
                entityHealth.Heal(regenHealPerTick);
            }
            if (regenTimeLeft <= 0f)
            {
                regenTimeLeft = 0f;
                regenTickTimer = 0f;
            }
        }
    }

    [ContextMenu("Test: poison 2 dmg/s for 5 s")]
    private void TestPoison() => ApplyPoison(2, 5f);

    [ContextMenu("Test: regeneration 3 hp/s for 4 s")]
    private void TestRegen() => ApplyRegeneration(3, 4f);
}