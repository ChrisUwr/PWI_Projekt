using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Animator))]
public class ZombieSteps : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float moveDuration = 0.35f;
    [SerializeField, Min(0.02f)] private float searchStepInterval = 0.625f;

    private Animator animator;
    private float moveUntil;
    private float nextSearchStep;
    private bool searching;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void BeginStep()
    {
        if (!isActiveAndEnabled) return;

        searching = false;
        moveUntil = Time.time + moveDuration;
    }

    public bool CanAdvance(bool hasPath)
    {
        if (animator == null || !animator.isActiveAndEnabled)
        {
            if (!hasPath) return false;

            if (!searching)
            {
                searching = true;
                nextSearchStep = moveUntil > Time.time
                    ? moveUntil + Mathf.Max(0f, searchStepInterval - moveDuration)
                    : Time.time;
            }

            if (Time.time >= nextSearchStep)
            {
                moveUntil = Time.time + moveDuration;
                nextSearchStep = Time.time + Mathf.Max(moveDuration, searchStepInterval);
            }
        }
        else if (searching)
        {
            ClearStep();
        }

        return Time.time < moveUntil;
    }

    public void ClearStep()
    {
        moveUntil = 0f;
        nextSearchStep = 0f;
        searching = false;
    }

    private void OnDisable()
    {
        ClearStep();
    }
}
