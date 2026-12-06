using System.Collections;
using UnityEngine;

public class EnemySoldier : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] Transform groundDetector;
    [SerializeField] Transform eyesDetector;
    [SerializeField] Animator animator;

    [Header("Movement Control")]
    [SerializeField] float normalSpeed;
    [SerializeField] float runToEnemySpeed;
    [SerializeField] float RaycastDistance = 2f;
    [SerializeField] float eyeRayCastDistance = 15f;
    [SerializeField] float stopTimer = 1.5f;
    [SerializeField] float attackDistance = 3f;
    [SerializeField] float stopDistance = 3f;

    [Header("Attack Details")]
    [SerializeField] LayerMask playerLayer;
    [SerializeField] Transform attackPoint;
    [SerializeField] float attackRadius = 1f;

    GameObject player;

    RaycastHit2D groundHit;
    RaycastHit2D eyeRayCast;

    float stopTimerCount;
    bool stop;
    bool movingRight;
    bool foundPlayer = false;
    bool attack;
    bool isRunning;
    bool isStoping;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        stop = false;
        attack = false;
        stopTimerCount = 0;
        movingRight = true;
        isRunning = true;
    }

    
    void Update()
    {
        EyeCast();

        if (foundPlayer)
            FoundEnemy();
        else
            EnemyPatrol();
    }

    public void KillPlayer()
    {
        Collider2D[] playerCollider = Physics2D.OverlapCircleAll(attackPoint.position , attackRadius , playerLayer);

        foreach(Collider2D player in playerCollider)
        {
            player.GetComponent<PlayeController>().Die();
        }
    }
    void EyeCast()
    {

        if (movingRight)
        {
            eyeRayCast = Physics2D.Raycast(eyesDetector.position, Vector2.right, eyeRayCastDistance);
            Debug.DrawRay(eyesDetector.position, Vector3.right * eyeRayCastDistance, Color.red);
        }

        else
        {
            eyeRayCast = Physics2D.Raycast(eyesDetector.position, Vector2.left, eyeRayCastDistance);
            Debug.DrawRay(eyesDetector.position, Vector3.left * eyeRayCastDistance, Color.green);
        }

        if (eyeRayCast.collider != null && eyeRayCast.collider.CompareTag("Player"))
        {
            foundPlayer = true;
        }
        else
        {
            foundPlayer = false;
        }

    }
    void FoundEnemy()
    {
      
            Vector2 target = new Vector2(player.transform.position.x, transform.position.y);

        float distance = Vector2.Distance(target, transform.position);
        if (distance >= attackDistance) {
            isStoping = false;
            isRunning = true;
            transform.position = Vector2.MoveTowards(transform.position, target, runToEnemySpeed * Time.deltaTime);
        }
        else if(distance < attackDistance && distance >= stopDistance)
        {
            isStoping = true;
            isRunning = false;
            transform.position = this.transform.position;
            if(!attack)
            Attack();
        }
        else
        {
            isStoping = false;
            transform.position = Vector2.MoveTowards(transform.position, target, -runToEnemySpeed * Time.deltaTime);
            isRunning = true;
        }
        animator.SetBool("isStoping", isStoping);

        if (player.transform.position.x > transform.position.x)
        {
            transform.eulerAngles = Vector3.zero;
            movingRight = true;
        }
        else
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
            movingRight = false;
        }
      animator.SetBool("IsRunning", isRunning);
    }

    void EnemyPatrol()
    {
        groundHit = Physics2D.Raycast(groundDetector.position, Vector2.down, RaycastDistance);
        Debug.DrawRay(groundDetector.position, Vector2.down * RaycastDistance, Color.green);

        if (!stop)
        {
            transform.Translate(Vector2.right * normalSpeed * Time.deltaTime);
        }


        animator.SetBool("isStoping", stop);

        if (!groundHit.collider)
        {
            stop = true;
        }

        if (stop)
        {
            stopTimerCount += Time.deltaTime;
            if (stopTimerCount >= stopTimer)
            {
                stop = false;
                stopTimerCount = 0;
                if (movingRight)
                {
                    transform.eulerAngles = new Vector3(0, -180, 0);
                    movingRight = false;
                }
                else
                {
                    transform.eulerAngles = Vector3.zero;       
                    movingRight = true;
                }
                
            }
        }
    }
    void Attack()
    {
        if (!attack)
        animator.SetTrigger("isAttacking");
            attack = true;
            StartCoroutine(TurnAttackOn());
    }

    IEnumerator TurnAttackOn()
    {
        yield return new WaitForSeconds(2);
        attack = false;
    }
}
