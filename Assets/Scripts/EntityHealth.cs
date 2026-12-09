using UnityEngine;

public class EntityHealth : MonoBehaviour
{
    [Header("Entity Health Stats")]
    [SerializeField] private int maxHealth;
    [SerializeField] private int health;

    [Header("Visuals References")]
    [SerializeField] private bool statsVisualsEnabled = true;
    [SerializeField] private GameObject statsVisualsPrefab;

    private EntityStatsVisuals statsVisuals;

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