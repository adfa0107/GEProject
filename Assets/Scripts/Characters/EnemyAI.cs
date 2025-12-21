using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public float sightRange = 10f;
    public float attackRange = 10.0f;
    public int damage = 10;
    public float attackCooldown = 1f;

    private Transform target;      // Player
    private NavMeshAgent agent;
    private float lastAttackTime;

    private Animator anim;
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        agent.stoppingDistance = attackRange;
    }

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            target = playerObj.transform;
    }

    void Update()
    {
        if (target == null) return;

        float dist = Vector3.Distance(transform.position, target.position);

        if (dist > sightRange)
        {
            agent.isStopped = true;
            agent.ResetPath();
            anim.SetBool("IsRun", false);
            return;
        }

        bool inAttackRange = dist <= attackRange;
        agent.isStopped = inAttackRange;

        if (!inAttackRange)
        {
            agent.SetDestination(target.position);
            anim.SetBool("IsRun", true);
        }
        else
        {
            // Stop any residual movement so the agent does not push into the player collider.
            agent.ResetPath();
            agent.velocity = Vector3.zero;

            anim.SetBool("IsRun", false);
            if (Time.time - lastAttackTime > attackCooldown)
            {
                lastAttackTime = Time.time;
                Attack();
            }
        }
    }

    void Attack()
    {
        Health playerHealth = target.GetComponent<Health>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
        }
        anim.SetTrigger("IsAttack");
    }
}
