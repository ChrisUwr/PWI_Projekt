using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Ownership))]
public class Projectile : MonoBehaviour
{
    private Rigidbody2D rb;
    private Ownership ownership;

    public int damage;
    [SerializeField] private float speed;
    [SerializeField] private float distance;
    [SerializeField] private bool isPiercing = false;
    [SerializeField] private bool isBoomerang = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ownership = GetComponent<Ownership>();
    }

    private void Start()
    {
        ProjectileController();

        if(isBoomerang)
            StartCoroutine(BoomerangController());
        else
            StartCoroutine(ProjectileDestroyer());
    }

    private void ProjectileController()
    {
        rb.linearVelocity = transform.up * speed;
    }

    private IEnumerator BoomerangController()
    {
        float time = distance / speed;
        yield return new WaitForSeconds(time);
        rb.linearVelocity = -transform.up * speed;
        yield return new WaitForSeconds(time);
        
        Destroy(gameObject);
    }

    private IEnumerator ProjectileDestroyer()
    {
        float time = distance / speed;
        yield return new WaitForSeconds(time);
        Debug.Log("Reached max distance!");
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if(Utils.CompareTags(col.gameObject, Tags.Wall, Tags.Enemy, Tags.Player) && col.gameObject != ownership.owner)
        {
            if(col.TryGetComponent<IDamageable>(out IDamageable iDamageable))
            {
                iDamageable.TakeDamage(damage);
            }

            Debug.Log("Hit target!");

            if(!isPiercing)
                Destroy(gameObject);
        }
    }
}
