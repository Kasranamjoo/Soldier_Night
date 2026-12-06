using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class CrowFly : StateMachineBehaviour
{
    [SerializeField] float yDistance = 20;
    [SerializeField] float patrolSpeed;

    [Header("Attack")]
    [SerializeField] float attackSpeed = 25f;
    [SerializeField] float minAttackTime = 4f;
    [SerializeField] float maxAttackTime = 6f;

    [Header("Patrol Y Range")]
    [SerializeField] float minYFly = -2;
    [SerializeField] float maxYFly = 2;
    Transform player;
    Transform enemyAnimator;
    Transform enemy;

    Vector2 playerLastPos;

    float randomattack;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player = GameObject.FindGameObjectWithTag("Player").gameObject.transform;
        enemyAnimator = animator.transform;
        enemy = GameObject.FindGameObjectWithTag("Crow").gameObject.transform;
        randomattack = Random.Range(minAttackTime , maxAttackTime);

        Vector2 d = player.position - enemy.position;
        if (d.x >= 0)
            enemy.localScale = new Vector3(1, 1, 1);
        else
            enemy.localScale = new Vector3(-1, 1, 1);
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {

        if (randomattack >= 0)
        {
            enemy.position = Vector2.MoveTowards(enemyAnimator.position, new Vector2(player.position.x, player.position.y + yDistance +(float) Random.Range(minYFly , maxYFly)), patrolSpeed * Time.deltaTime);

            if (Mathf.Abs(enemy.position.y) - Mathf.Abs(player.position.y) >=  10)
            {
                enemy.localScale = player.localScale;
            }

            else
            {

                Vector2 d = player.position - enemy.position;
                if (d.x >= 0)
                    enemy.localScale = new Vector3(1, 1, 1);

                else
                    enemy.localScale = new Vector3(-1, 1, 1);

            }
                randomattack -= Time.deltaTime;
        }
        else
        {
            if (Vector2.Distance(player.position , enemy.position) > 10f)
            {
                playerLastPos = new Vector2(player.position.x + Random.Range(-2,2), player.position.y);
            }
            enemy.position = Vector2.MoveTowards(enemyAnimator.position, playerLastPos, attackSpeed * Time.deltaTime);
            if ((Vector2)enemy.position == playerLastPos)
            {
                animator.SetTrigger("isDead");
                Destroy(enemy.gameObject, 0.5f);
            }

        }   
        
    }


}
