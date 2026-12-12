using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Weapon equippedWeapon;

    private EntityStatusEffects entityStatusEffects;

    private bool isAttacking = false;

    private void Awake()
    {
        entityStatusEffects = GetComponent<EntityStatusEffects>();
    }

    private void Start()
    {
        StartCoroutine(AttackController());
    }

    public void OnAttack(InputAction.CallbackContext ctx)
    {
        if(ctx.performed)
        {
            isAttacking = true;
        }

        if(ctx.canceled)
        {
            isAttacking = false;
        }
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
