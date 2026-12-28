using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    [SerializeField] private Enemy enemyData;

    public Enemy Data => enemyData;

    public float CurrentHealth { get; private set; }

    private void Awake()
    {
        CurrentHealth = enemyData.Health;
    }

    public void TakeDamage(float damage)
    {
        CurrentHealth -= damage;

        if (CurrentHealth <= 0)
            Destroy(gameObject);
    }
}