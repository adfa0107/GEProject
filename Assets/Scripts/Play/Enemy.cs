using UnityEngine;
using UnityEngine.AI; // NavMeshAgent 사용을 위해 필수

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 100f;
    public float currentHealth;
    public float damage = 10f;

    [Header("Movement")]
    public float detectionRadius = 10f; // 감지 범위
    public float stopChasingRadius = 15f; // 추적 중지 범위 (감지보다 약간 크게 설정하여 경계에서 떨림 방지)

    private Transform targetPlayer;
    private NavMeshAgent agent;
    private bool isChasing = false;

    void Start()
    {
        currentHealth = maxHealth;
        agent = GetComponent<NavMeshAgent>();

        // NavMeshAgent 설정 (필요시 인스펙터에서 조정 가능)
        agent.stoppingDistance = 0.5f;
    }

    void Update()
    {
        DetectPlayer();
        ChasePlayer();
    }

    // 1. 플레이어 감지 및 추적 로직
    void DetectPlayer()
    {
        if (!isChasing)
        {
            // 범위 내 플레이어 검색 (LayerMask를 Player로 설정하면 성능 향상 가능)
            Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    targetPlayer = hit.transform;
                    isChasing = true;
                    break;
                }
            }
        }
        else if (targetPlayer != null)
        {
            // 1-2. 일정 범위를 벗어나면 추적 중지
            float distance = Vector3.Distance(transform.position, targetPlayer.position);
            if (distance > stopChasingRadius)
            {
                targetPlayer = null;
                isChasing = false;
                agent.ResetPath(); // 이동 중지
            }
        }
    }

    void ChasePlayer()
    {
        if (isChasing && targetPlayer != null)
        {
            agent.SetDestination(targetPlayer.position);
        }
    }

    // 2. 플레이어 공격 (충돌 시)
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage); // 2-1. PlayerHealth와 연계
                // 공격 후 반동이나 쿨타임 등을 추가할 수 있습니다.
            }
        }
    }

    // 3-1. HP 감소 함수 (플레이어 공격에 의해 호출됨)
    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        // 피격 효과(파티클, 소리) 등을 여기에 추가

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // 3. 사망 처리
    void Die()
    {
        // 사망 효과(애니메이션, 아이템 드랍 등) 추가 가능
        Debug.Log($"{gameObject.name} died.");
        Destroy(gameObject);
    }

    // 에디터에서 감지 범위를 시각적으로 확인
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stopChasingRadius);
    }
}
