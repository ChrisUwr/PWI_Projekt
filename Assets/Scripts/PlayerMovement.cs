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
    private EntityStatusEffects entityStatusEffects;

    private Vector2 direction;

    [Header("Movement Stats")]
    [SerializeField] private float _moveSpeed = 1f;
    [SerializeField] private bool turnTowardsMouse = false;
    public bool canMove = true;

    private Vector2 _facingDirection;
    public Vector2 FacingDirection { get => _facingDirection; private set => _facingDirection = value; }

    private float moveSpeed { 
        get => Utils.GetModifiedStatValue(entityStatusEffects, EntityStatusEffects.StatusEffect.MovementSpeed, _moveSpeed);
        set => _moveSpeed = value;
    }

    private const string MOVE_X = "MoveX";
    private const string MOVE_Y = "MoveY";

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        entityStatusEffects = GetComponent<EntityStatusEffects>();
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        direction = ctx.ReadValue<Vector2>();

        animator.SetInteger(MOVE_X, Mathf.RoundToInt(direction.x));
        animator.SetInteger(MOVE_Y, Mathf.RoundToInt(direction.y));

        if(direction != Vector2.zero)
            FacingDirection = direction;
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
        if(!canMove)
            return;
            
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
