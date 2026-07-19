using UnityEngine;

namespace ShadowSwap.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement2D : MonoBehaviour
    {
        [SerializeField] protected float moveSpeed = 4.5f;
        [SerializeField] protected float jumpForce = 9f;
        [SerializeField] protected Transform groundCheck;
        [SerializeField] protected float groundCheckRadius = 0.15f;
        [SerializeField] protected LayerMask groundLayer;

        protected Rigidbody2D rb;
        protected SpriteRenderer spriteRenderer;
        protected bool isControlled = true;
        protected bool isGrounded;
        protected float horizontalInput;

        public bool IsControlled => isControlled;

        protected virtual void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        public void Teleport(Vector2 position)
        {
            rb.position = position;
            rb.linearVelocity = Vector2.zero;
            transform.position = position;
        }

        public virtual void SetControlled(bool controlled)
        {
            isControlled = controlled;
            if (!controlled)
            {
                horizontalInput = 0f;
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
        }

        protected virtual void Update()
        {
            isGrounded = groundCheck != null && Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

            if (!isControlled)
                return;

            horizontalInput = Input.GetAxisRaw("Horizontal");

            if (horizontalInput != 0f && spriteRenderer != null)
                spriteRenderer.flipX = horizontalInput < 0f;

            if (Input.GetButtonDown("Jump") && isGrounded)
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        protected virtual void FixedUpdate()
        {
            if (!isControlled)
                return;

            rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
        }
    }
}
