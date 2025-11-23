using UnityEngine;
using System.Collections.Generic;
using Facilities;
/*
/// <summary>
/// 개별 시설 GameObject 컴포넌트
/// </summary>
public class Facility : MonoBehaviour
{
    public string facilityType;
    public List<string> tags = new List<string>();
    public int facilityId;

    [Header("Visual Settings")]
    [SerializeField] private bool showGizmos = true;
    [SerializeField] private Color gizmoColor = Color.yellow;

    [Header("Components")]
    private Collider facilityCollider;
    private UnityEngine.AI.NavMeshAgent navMeshAgent;

    public void Initialize(FacilityGhost instance)
    {
        facilityType = instance.facilityType;
        tags = instance.tags;
        facilityId = instance.id;

        // 태그에 따른 추가 설정
        if (tags.Contains("enemy"))
        {
            SetupEnemy();
        }
        else if (tags.Contains("item") || tags.Contains("collectible"))
        {
            SetupItem();
        }
        else if (tags.Contains("obstacle"))
        {
            SetupObstacle();
        }
    }

    private void SetupEnemy()
    {
        // Collider 추가
        if (GetComponent<Collider>() == null)
        {
            GetComponent<BoxCollider>();
        }

        // NavMeshAgent 추가
        navMeshAgent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (navMeshAgent == null)
        {
            navMeshAgent = gameObject.AddComponent<UnityEngine.AI.NavMeshAgent>();
        }

        // Rigidbody 추가 (NavMeshAgent 필요)
        if (GetComponent<Rigidbody>() == null)
        {
            Rigidbody rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
        }

        gameObject.tag = "Enemy";
    }

    private void SetupItem()
    {
        // Trigger Collider 추가
        if (GetComponent<Collider>() == null)
        {
            BoxCollider collider = gameObject.AddComponent<BoxCollider>();
            collider.isTrigger = true;
        }
        else
        {
            GetComponent<Collider>().isTrigger = true;
        }

        gameObject.tag = "Item";
    }

    private void SetupObstacle()
    {
        // 정적 장애물 설정
        if (GetComponent<Collider>() == null)
        {
            gameObject.AddComponent<BoxCollider>();
        }

        gameObject.isStatic = true;
        gameObject.tag = "Obstacle";
    }

    private void OnDrawGizmos()
    {
        if (!showGizmos) return;

        Gizmos.color = gizmoColor;
        Gizmos.DrawWireCube(transform.position, transform.localScale);
    }
}
*/