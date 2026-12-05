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

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ownership = GetComponent<Ownership>();
    }

    private void Start()
    {
        ProjectileController();
        StartCoroutine(ProjectileDestroyer());
    }

    private void ProjectileController()
    {
        rb.linearVelocity = transform.up * speed;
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
            Destroy(gameObject);
        }
    }
}
