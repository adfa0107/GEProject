using UnityEngine;
using UnityEngine.AI;
/*
/// <summary>
/// AI 에이전트 (레벨 플레이 테스트용)
/// </summary>
public class AIAgent : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float stoppingDistance = 1f;

    [Header("Detection")]
    [SerializeField] private float visionRange = 20f;
    [SerializeField] private float visionAngle = 90f;

    [Header("Status")]
    [SerializeField] private int itemsCollected = 0;
    [SerializeField] private int enemiesEncountered = 0;
    [SerializeField] private float timeSpent = 0f;

    private NavMeshAgent navMeshAgent;
    private Transform currentTarget;
    private float totalDistance = 0f;
    private bool reachedExit = false;

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        if (navMeshAgent != null)
        {
            navMeshAgent.speed = moveSpeed;
            navMeshAgent.stoppingDistance = stoppingDistance;
        }
    }

    void Update()
    {
        timeSpent += Time.deltaTime;

        if (navMeshAgent != null && navMeshAgent.hasPath)
        {
            totalDistance += navMeshAgent.velocity.magnitude * Time.deltaTime;
        }

        DetectNearbyObjects();
    }

    public void SetTarget(Transform target)
    {
        currentTarget = target;

        if (navMeshAgent != null)
        {
            navMeshAgent.SetDestination(target.position);
        }
    }

    private void DetectNearbyObjects()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, visionRange);

        foreach (var collider in colliders)
        {
            Facility facility = collider.GetComponent<Facility>();
            if (facility == null)
                continue;

            if (facility.tags.Contains("item"))
            {
                itemsCollected++;
            }
            else if (facility.tags.Contains("enemy"))
            {
                enemiesEncountered++;
            }
        }
    }

    public void ReachedExit()
    {
        reachedExit = true;
    }

    public PlayabilityResult GetResult()
    {
        return new PlayabilityResult
        {
            itemsCollected = itemsCollected,
            enemiesEncountered = enemiesEncountered,
            totalDistance = totalDistance,
            timeSpent = timeSpent,
            reachedExit = reachedExit
        };
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, visionRange);
    }
}

[System.Serializable]
public class PlayabilityResult
{
    public int itemsCollected;
    public int enemiesEncountered;
    public float totalDistance;
    public float timeSpent;
    public bool reachedExit;
}
*/