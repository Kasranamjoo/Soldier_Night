using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayeController : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    [SerializeField] float jumpForce = 20;
    [SerializeField] Animator animator;
    [SerializeField] float attackTimer =1f;

    [Header("SlowMotion")]
    [SerializeField] float slowMotionTime = 4f;
    [SerializeField] float slowMotionSpeed = 0.3f;
    [SerializeField] float slowMotionBackTimer = 10f;
   

    Rigidbody2D rb;
    Vector2 move;
    CapsuleCollider2D bodyCollider;
    BoxCollider2D feetCollider;


    float slowMotionTimer;

    bool canAttack;
    bool doubleJump = true;
    bool goSlowMotion = false;
    bool canSlowMotion = true;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<CapsuleCollider2D>();
        feetCollider = GetComponent<BoxCollider2D>();
        canAttack = true;
        slowMotionTimer = slowMotionTime;
        
    }

  
    void Update()
    {
        Moving();
        FlipPlayer();
        SlowMotioner();

        if (feetCollider.IsTouchingLayers(LayerMask.GetMask("Ground")) && !doubleJump)
            doubleJump = true;
    }

    void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
        animator.SetFloat("isRunning" , Mathf.Abs(move.x));
    }
    void Moving()
    {
        Vector3 running = new Vector3 (move.x * speed, rb.linearVelocity.y, 0);
       rb.linearVelocity = running;
    }
    void FlipPlayer()
    {
        if (move.x > 0)
            transform.localScale = Vector3.one;
        else if (move.x < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }
    void OnJump(InputValue value)
    {
        if(value.isPressed && feetCollider.IsTouchingLayers(LayerMask.GetMask("Ground")))
        {
            doubleJump = true;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x,jumpForce);
        }
        else if(value.isPressed && doubleJump && !feetCollider.IsTouchingLayers(LayerMask.GetMask("Ground")))
        {
            doubleJump = false;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
    void OnAttack(InputValue value)
    {
        if (value.isPressed && canAttack)
        {
            animator.SetTrigger("isAttacking");
            print("Attack");
            canAttack = false;
            StartCoroutine(EnableAttack());
        }
    }

    void OnSlowMotion(InputValue value)
    {

        if(value.isPressed && !goSlowMotion && canSlowMotion)
        {
            goSlowMotion = true;
            canSlowMotion = false;
            Time.timeScale = slowMotionSpeed;
        }
    }
    public void Die()
    {
        animator.SetTrigger("Dead");
        rb.gravityScale = 0f;
        bodyCollider.enabled = false;
        feetCollider.enabled = false;
        Invoke(nameof(PlayAgaing), 4f);
        this.enabled = false;
        
        
    }
    void PlayAgaing()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.CompareTag("Crow"))
            Die();
    }

    void SlowMotioner()
    {
        if (goSlowMotion)
        {
            if (slowMotionTimer <= 0)
            {
                slowMotionTimer = slowMotionTime;
                Time.timeScale = 1f;
                goSlowMotion = false;
                StartCoroutine(TurnOnSlowMotion());
            }
            else
            {
                slowMotionTimer -= Time.deltaTime;
            }
        }
    }
    IEnumerator EnableAttack()
    {
        yield return new WaitForSeconds(attackTimer);
        canAttack = true;
    }
    IEnumerator TurnOnSlowMotion()
    {
        yield return new WaitForSeconds(slowMotionBackTimer);
        canSlowMotion = true;
    }
}
