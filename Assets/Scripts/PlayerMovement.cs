using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;

    private Vector2 direction;

    [Header("Movement Stats")]
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private bool turnTowardsMouse = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        direction = ctx.ReadValue<Vector2>();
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
