using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Movement Settings")]
    public float groundControlSpeed = 10f;
    public float airControlSpeed = 7f;
    public float airControlAccel = 4f;
    public float airFriction = 0.99f;

    [Header("Collision Settings")]
    public Transform groundCheck;
    public LayerMask whatIsGround;
    public LayerMask blackTiles;
    public float groundCheckDistance = 0.1f;

    private Rigidbody2D rb;
    private Animator anim;
    public bool isDead = false;
    private Vector2 respawnPoint;

    GrapplingHook grapplingHook;
    AudioManager audioManager;


    public int facingDir { get; private set; } = 1;
    protected bool facingRight = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        grapplingHook = GameObject.FindGameObjectWithTag("Player").GetComponent<GrapplingHook>();
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();


        respawnPoint = transform.position;
    }

    void Update()
    {
        if (isDead) return;
        HandleMovement();

        if (IsGroundDetected() || !grapplingHook.isGrappling)
        {
            FlipController(Input.GetAxis("Horizontal"));
        }
        else if (Input.GetMouseButton(0))
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            float direction = mousePosition.x - transform.position.x;
            FlipController(direction);
        }

        UpdateAnimations();
    }


    void HandleMovement()
    {
        float moveInput = Input.GetAxis("Horizontal");

        if (IsGroundDetected())
        {
            rb.velocity = new Vector2(moveInput * groundControlSpeed, rb.velocity.y);

            if (Mathf.Abs(moveInput) < 0.01f)
            {
                rb.velocity = new Vector2(0, rb.velocity.y);
            }
        }
        else
        {
            if(!grapplingHook.isGrappling)
            {
                float targetSpeed = moveInput * airControlSpeed;
                float speedDiff = targetSpeed - rb.velocity.x;
                float accelRate = Mathf.Abs(targetSpeed) > 0.01f ? airControlAccel : 0;

                rb.velocity += new Vector2(speedDiff * accelRate * Time.fixedDeltaTime, 0);
            }
            
        }
    }

    public void UpdateCheckpoint(Vector2 pos)
    {
        respawnPoint = pos;
    }

    public void Die()
    {
        isDead = true;
        rb.velocity = Vector2.zero;
        rb.simulated = false;

        audioManager.PlaySFX(audioManager.death);

        GetComponentInChildren<SpriteRenderer>().color = Color.gray;

        StartCoroutine(Respawn());
    }

    void UpdateAnimations()
    {
        anim.SetBool("IsIdle", rb.velocity.x == 0);
        anim.SetBool("IsMoving", Mathf.Abs(rb.velocity.x) > 0.1f);
    }


    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(0.3f);

        transform.position = respawnPoint;
        rb.velocity = Vector2.zero;
        rb.simulated = true;
        isDead = false;

        if (!facingRight)
            Flip();

        GetComponentInChildren<SpriteRenderer>().color = Color.white;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "BlackTile")
        {
            Die();
        }
    }

    public bool IsGroundDetected()
    {
        return Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, whatIsGround);
    }

    #region Flip
    public void Flip()
    {
        facingDir = facingDir * -1;
        facingRight = !facingRight;
        transform.Rotate(0, 180, 0);
    }

    public void FlipController(float _x)
    {
        if (_x > 0 && !facingRight)
            Flip();
        else if (_x < 0 && facingRight)
            Flip();
        else if (_x == 0)
            return;
    }
    #endregion
}