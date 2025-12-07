using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public float sightRange = 10f;
    public float attackRange = 1.5f;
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
            // 플레이어 안 보이면 멈추거나 패트롤로 바꿔도 됨
            agent.isStopped = true;
            anim.SetBool("IsRun", false);
            return;
        }

        agent.isStopped = false;
        agent.SetDestination(target.position);
        anim.SetBool("IsRun", true);

        if (dist <= attackRange && Time.time - lastAttackTime > attackCooldown)
        {
            lastAttackTime = Time.time;
            anim.SetBool("IsRun", false);
            Attack();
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
