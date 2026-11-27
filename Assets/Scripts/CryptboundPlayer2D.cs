using UnityEngine;

namespace Celgrid.Cryptbound
{
    /// <summary>
    /// Crisp 2D pixel platformer controller for Celgrid Cryptbound sprites (24 Pixels Per Unit).
    /// Bind Animator clips imported via Assets/Editor/CelgridImporter.cs: walk, jump, attack.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class CryptboundPlayer2D : MonoBehaviour
    {
        [Header("Movement (24 PPU units/sec)")]
        public float moveSpeed = 3.2f;
        public float jumpForce = 7.8f;
        public float attackDuration = 0.45f;

        [Header("Ground Check")]
        public Transform groundCheck;
        public float groundCheckRadius = 0.08f;
        public LayerMask groundLayer = ~0;

        private Rigidbody2D _rb;
        private SpriteRenderer _sr;
        private Animator _anim;
        private float _attackTimer;
        private bool _isGrounded;

        private static readonly int HashSpeed = Animator.StringToHash("Speed");
        private static readonly int HashGrounded = Animator.StringToHash("Grounded");
        private static readonly int HashAttack = Animator.StringToHash("Attack");

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _sr = GetComponent<SpriteRenderer>();
            _anim = GetComponent<Animator>();
        }

        private void Update()
        {
            float moveX = Input.GetAxisRaw("Horizontal");
            if (Mathf.Abs(moveX) > 0.01f)
            {
                _sr.flipX = moveX < 0f;
            }

            Vector2 vel = _rb.velocity;
            vel.x = moveX * moveSpeed;
            _rb.velocity = vel;

            Vector2 checkPos = groundCheck != null ? (Vector2)groundCheck.position : (Vector2)transform.position + Vector2.down * 0.5f;
            _isGrounded = Physics2D.OverlapCircle(checkPos, groundCheckRadius, groundLayer) != null;

            if (_isGrounded && (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space)))
            {
                _rb.velocity = new Vector2(_rb.velocity.x, jumpForce);
            }

            if (_attackTimer > 0f)
            {
                _attackTimer -= Time.deltaTime;
            }
            else if (Input.GetKeyDown(KeyCode.J) || Input.GetKeyDown(KeyCode.Return))
            {
                _attackTimer = attackDuration;
                if (_anim != null) _anim.SetTrigger(HashAttack);
            }

            if (_anim != null)
            {
                _anim.SetFloat(HashSpeed, Mathf.Abs(moveX));
                _anim.SetBool(HashGrounded, _isGrounded);
            }
        }
    }
}
