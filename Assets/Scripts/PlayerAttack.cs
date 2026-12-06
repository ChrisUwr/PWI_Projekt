using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Weapon equippedWeapon;

    private bool isAttacking = false;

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
                GameObject instanceProjectile = Instantiate(equippedWeapon.Projectile, transform.position, transform.rotation);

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

                yield return new WaitForSeconds(equippedWeapon.AttackOffset);
            }
        }
    }
}
