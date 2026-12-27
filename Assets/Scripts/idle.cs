using UnityEngine;

[DefaultExecutionOrder(100)]
[DisallowMultipleComponent]
[RequireComponent(typeof(FieldOfView))]
public class Idle : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite idleSprite;

    private FieldOfView vision;
    private bool pausedByIdle;

    private void Awake()
    {
        vision = GetComponent<FieldOfView>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>(true);

        if (animator == null)
        {
            Debug.LogError("Brak komponentu Animator.", this);
            enabled = false;
            return;
        }

        if (spriteRenderer == null)
            spriteRenderer = animator.GetComponentInChildren<SpriteRenderer>(true);

        if (idleSprite == null && spriteRenderer != null)
            idleSprite = spriteRenderer.sprite;
    }

    private void OnEnable()
    {
        SetVisible(false);
    }

    private void Update()
    {
        bool visible = vision != null &&
                       vision.isActiveAndEnabled &&
                       vision.HasLineOfSight;

        SetVisible(visible);
    }

    private void SetVisible(bool visible)
    {
        if (animator == null)
            return;

        if (visible)
        {
            if (pausedByIdle)
            {
                animator.enabled = true;
                pausedByIdle = false;
            }

            return;
        }

        if (animator.enabled)
        {
            animator.enabled = false;
            pausedByIdle = true;
        }

        if (spriteRenderer != null &&
            idleSprite != null &&
            spriteRenderer.sprite != idleSprite)
        {
            spriteRenderer.sprite = idleSprite;
        }
    }

    private void OnDisable()
    {
        if (pausedByIdle && animator != null)
            animator.enabled = true;

        pausedByIdle = false;
    }
}