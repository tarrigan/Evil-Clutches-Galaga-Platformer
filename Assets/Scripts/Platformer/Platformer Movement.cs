using System;
using UnityEngine;

public class PlatformerMovement : MonoBehaviour
{

    public float moveSpeed = 5f;

    public float jumpForce = 10f;

    public float moveDir = 0;

    public float knockbackForce = 7f;

    private Rigidbody2D rb;

    private bool isGrounded = false;
    private bool gettingKnockback = false;

    public Transform GroundCheck;
    public float groundCheckRadius = .2f;

    public LayerMask groundLayer;

    private Animator animator;

    private SpriteRenderer sprite;

    private Vector3 spawnLocation;

    public GameObject sfxPlayer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        spawnLocation = transform.position;
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKey(KeyCode.A))
        {

            moveDir = -1;

        }

        if (Input.GetKey(KeyCode.D))
        {

            moveDir = 1;

        }

        if ((!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) || (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D)))
        {

            moveDir = 0;

        }

        if (!gettingKnockback)
        {

            rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);

        }

        if (rb.linearVelocity.x < 0) { sprite.flipX = true; }
        else if (rb.linearVelocity.x > 0) { sprite.flipX = false; }

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        animator.SetBool("isJumping", !isGrounded);

        if (Input.GetKey(KeyCode.Space) && isGrounded)
        {

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);


        }

        if (transform.position.y < -7)
        {

            transform.position = spawnLocation;

        }
        
    }

    private void FixedUpdate()
    {

        isGrounded = Physics2D.OverlapCircle(GroundCheck.position, groundCheckRadius, groundLayer);
        if (isGrounded)
        {

            gettingKnockback = false;

        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Coin"))
        {

            GameObject temp = Instantiate(sfxPlayer, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            Destroy(collision.gameObject);

        }

        else if (collision.gameObject.CompareTag("Enemy") && isGrounded)
        {

            gettingKnockback = true;

            if (collision.transform.position.x < transform.position.x)
            {

                rb.linearVelocity = new Vector2(knockbackForce, knockbackForce);

            }

            else
            {

                rb.linearVelocity = new Vector2(-knockbackForce, knockbackForce);

            }

        }
    
    }

}
