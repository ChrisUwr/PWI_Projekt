using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 direction;

    [Header("Movement Stats")]
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private bool turnTowardsMouse = false;

    private const string MOVE_X = "MoveX";
    private const string MOVE_Y = "MoveY";

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        direction = ctx.ReadValue<Vector2>();

        animator.SetInteger(MOVE_X, Mathf.RoundToInt(direction.x));
        animator.SetInteger(MOVE_Y, Mathf.RoundToInt(direction.y));
    }

    private void FixedUpdate()
    {
        MoveController();
    }

    private void Update()
    {
        TurnController();
    }

    private void MoveController()
    {
        Vector2 moveVect = direction.normalized * moveSpeed * Time.deltaTime;
        rb.MovePosition(rb.position + moveVect);
    }

    private void TurnController()
    {
        if(!turnTowardsMouse)
        {
            rb.rotation = 0f;
            return;
        }

        float angle = Utils.GetAngleTowards(transform.position, Utils.GetCurrentMousePosition());
        rb.rotation = angle - 90f;
    }
}
