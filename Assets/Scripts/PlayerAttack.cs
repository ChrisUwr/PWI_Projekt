using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Weapon equippedWeapon;

    private EntityStatusEffects entityStatusEffects;
    private PlayerInventory playerInventory;

    private bool isAttacking = false;

    private void Awake()
    {
        entityStatusEffects = GetComponent<EntityStatusEffects>();
        playerInventory = GetComponent<PlayerInventory>();
    }

    private void Start()
    {
        StartCoroutine(AttackController());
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

    public void SetEquippedWeapon(Item item)
    {
        equippedWeapon = (item is Weapon) ? (Weapon)item : null;
    }

    private IEnumerator AttackController()
    {
        while(true)
        {
            yield return new WaitUntil(() => equippedWeapon != null);
            
            if(isAttacking)
            {
                Quaternion projectileRotation = Quaternion.Euler(
                    0f, 0f, 
                    Utils.GetAngleTowards(transform.position, Utils.GetCurrentMousePosition()) - 90f
                );
                
                GameObject instanceProjectile = Instantiate(
                    equippedWeapon.Projectile, 
                    transform.position, projectileRotation
                );

                if(instanceProjectile.TryGetComponent<Projectile>(out Projectile proj))
                {
                    proj.damage = equippedWeapon.Damage;
                }
                else
                {
                    Debug.LogError("No Projectile component attached to object.");
                }

                if(instanceProjectile.TryGetComponent<Ownership>(out Ownership ownership))
                {
                    ownership.owner = gameObject;
                }
                else
                {
                    Debug.LogError("No Ownership component attached to object.");
                }

                float attackOffset = Utils.Recip(Utils.GetModifiedStatValue(
                    entityStatusEffects, 
                    EntityStatusEffects.StatusEffect.AttackSpeed, 
                    Utils.Recip(equippedWeapon.AttackOffset)));

                yield return new WaitForSeconds(attackOffset);
            }
        }
    }
}
