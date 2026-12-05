using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;

    private Vector2 direction;
    private Vector2 mousePosition;
    [SerializeField] private float moveSpeed = 1f;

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
        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector3 screenPos3 = new Vector3(screenPos.x, screenPos.y, Camera.main.transform.position.z);
        mousePosition = Camera.main.ScreenToWorldPoint(screenPos3);
        
        Vector2 dirVect = mousePosition - (Vector2)transform.position;
        float angleRad = Mathf.Atan2(dirVect.y, dirVect.x);
        float angle = angleRad * Mathf.Rad2Deg;
        rb.rotation = angle - 90f;
    }
}
