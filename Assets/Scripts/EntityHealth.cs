using UnityEngine;

public class EntityHealth : MonoBehaviour, IDamageable
{
    [Header("Entity Health Stats")]
    [SerializeField] private int maxHealth;
    [SerializeField] private int health;

    [Header("Visuals References")]
    [SerializeField] private bool statsVisualsEnabled = true;
    [SerializeField] private GameObject statsVisualsPrefab;

    private EntityStatsVisuals statsVisuals;

    public int Health => health;
    public int MaxHealth => maxHealth;
    public bool IsAlive => health > 0;

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
            return;

        health = Mathf.Max(0, health - damage);
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || !IsAlive)
            return;

        health = Mathf.Min(maxHealth, health + amount);
    }

    private void Start()
    {
        if(statsVisualsPrefab != null)
        {
            GameObject visualsInstance = Instantiate(statsVisualsPrefab);
            statsVisuals = visualsInstance.GetComponent<EntityStatsVisuals>();
            if(statsVisuals != null)
            {
                statsVisuals.entityTarget = transform;
            }
        }
    }

    private void LateUpdate()
    {
        if(statsVisuals != null && maxHealth > 0)
        {
            statsVisuals.UpdateHealthBarFill((float)health / maxHealth);

            if(statsVisualsEnabled && !statsVisuals.gameObject.activeInHierarchy)
                statsVisuals.gameObject.SetActive(true);
            else if(!statsVisualsEnabled && statsVisuals.gameObject.activeInHierarchy)
                statsVisuals.gameObject.SetActive(false);
        }
    }
}