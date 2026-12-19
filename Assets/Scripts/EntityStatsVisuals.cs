using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class EntityStatsVisuals : MonoBehaviour
{
    [Header("Self References")]
    [SerializeField] private RectTransform healthBarRect;

    [Header("Entity References")]
    public Transform entityTarget;
    [SerializeField] private Vector3 entityOffset;

    private RectTransform rectTransform;
    private Canvas canvas;

    private float healthBarMaxScaleX;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        canvas = GameObject.FindFirstObjectByType<Canvas>();

        if(healthBarRect != null)
        {
            healthBarMaxScaleX = healthBarRect.localScale.x;
        }
        else
        {
            Debug.LogError("No health bar rect attached!");
        }
    }

    private void Start()
    {
        if(canvas != null)
        {
            transform.SetParent(canvas.transform);
            transform.SetAsFirstSibling();
        }
        else
        {
            Debug.LogWarning("No Canvas detected.");
        }
    }

    private void LateUpdate()
    {
        if(entityTarget != null && Camera.main != null)
        {
            Vector3 targetScreenPosition = Camera.main.WorldToScreenPoint(entityTarget.position + entityOffset);
            rectTransform.position = targetScreenPosition;
        }
    }

    public void UpdateHealthBarFill(float targetPercentage)
    {
        if(healthBarRect == null)
        {
            return;
        }

        if(targetPercentage > 1f + Mathf.Epsilon || targetPercentage < 0f - Mathf.Epsilon)
        {
            Debug.LogWarning("Percentage out of range " + targetPercentage);
            return;
        }

        float clampedPercentage = Mathf.Clamp01(targetPercentage);
        Vector3 scaleVect = healthBarRect.localScale;
        scaleVect.x = healthBarMaxScaleX * clampedPercentage;
        healthBarRect.localScale = scaleVect;
    }
}