using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Item equippedItem;
    public bool canAttack;

    private PlayerMovement playerMovement;
    private EntityStatusEffects entityStatusEffects;
    private PlayerInventory playerInventory;

    private bool isAttacking = false;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        entityStatusEffects = GetComponent<EntityStatusEffects>();
        playerInventory = GetComponent<PlayerInventory>();
    }

    private void Start()
    {
        StartCoroutine(RangedAttackController());
        StartCoroutine(MeleeAttackController());
    }

    public void OnAttack(InputAction.CallbackContext ctx)
    {
        if(ctx.performed && (playerInventory == null || !playerInventory.isMouseOverInventory))
        {
            isAttacking = true;
        }

        if(ctx.canceled)
        {
            isAttacking = false;
        }
    }

    public void OnUse(InputAction.CallbackContext ctx)
    {
        if(ctx.performed && (playerInventory == null || !playerInventory.isMouseOverInventory))
        {
            if(equippedItem != null && equippedItem is Potion equippedPotion)
            {
                entityStatusEffects.ApplyEffect(equippedPotion);
                playerInventory.DiscardCurrentItem();
            }
        }
    }

    public void SetEquippedItem(Item item)
    {
        equippedItem = item;
    }

    private IEnumerator MeleeAttackController()
    {
        while(true)
        {
            if(equippedItem is not MeleeWeapon equippedWeapon)
            {
                yield return null;
                continue;
            }

            if(!isAttacking || !canAttack)
            {
                yield return null;
                continue;
            }

            float angle = Mathf.Atan2(playerMovement.FacingDirection.y, playerMovement.FacingDirection.x) * Mathf.Rad2Deg;
            Quaternion rotationQuat = Quaternion.Euler(0f, 0f, angle - 90f);

            GameObject instanceProjectile = Instantiate(
                equippedWeapon.Projectile,
                transform.position,
                rotationQuat
            );

            if(instanceProjectile.TryGetComponent<Projectile>(out Projectile proj))
            {
                proj.damage = Mathf.RoundToInt(entityStatusEffects.GetStatValue(EntityStatusEffects.StatusEffect.Damage, equippedWeapon.Damage));
            }
            else
                Debug.LogError("No Projectile component attached to object.");

            if(instanceProjectile.TryGetComponent<Ownership>(out Ownership ownership))
            {
                ownership.owner = gameObject;
            }
            else
                Debug.LogError("No Ownership component attached to object.");

            float attackOffset = Utils.Recip(Utils.GetModifiedStatValue(
                entityStatusEffects,
                EntityStatusEffects.StatusEffect.AttackSpeed,
                Utils.Recip(equippedWeapon.AttackOffset)
            ));

            yield return new WaitForSeconds(attackOffset);
            isAttacking = false;
        }
    }

    private IEnumerator RangedAttackController()
    {
        while(true)
        {
            if(equippedItem is not RangedWeapon equippedWeapon)
            {
                yield return null;
                continue;
            }

            if(!isAttacking || !canAttack)
            {
                yield return null;
                continue;
            }

            Quaternion projectileRotation = Quaternion.Euler(
                0f, 0f,
                Utils.GetAngleTowards(transform.position, Utils.GetCurrentMousePosition()) - 90f
            );

            GameObject instanceProjectile = Instantiate(
                equippedWeapon.Projectile,
                transform.position,
                projectileRotation
            );

            if(instanceProjectile.TryGetComponent<Projectile>(out Projectile proj))
            {
                proj.damage = Mathf.RoundToInt(entityStatusEffects.GetStatValue(EntityStatusEffects.StatusEffect.Damage, equippedWeapon.Damage));
            }
            else
                Debug.LogError("No Projectile component attached to object.");

            if(instanceProjectile.TryGetComponent<Ownership>(out Ownership ownership))
            {
                ownership.owner = gameObject;
            }
            else
                Debug.LogError("No Ownership component attached to object.");

            float attackOffset = Utils.Recip(Utils.GetModifiedStatValue(
                entityStatusEffects,
                EntityStatusEffects.StatusEffect.AttackSpeed,
                Utils.Recip(equippedWeapon.AttackOffset)
            ));

            yield return new WaitForSeconds(attackOffset);
        }
    }
}
