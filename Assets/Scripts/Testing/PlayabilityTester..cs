using UnityEngine;
using System.Collections.Generic;
/*
/// <summary>
/// 레벨 플레이 가능성 테스트
/// </summary>
public class PlayabilityTester : MonoBehaviour
{
    [Header("Test Settings")]
    [SerializeField] private int numberOfAgents = 1;
    [SerializeField] private float testDuration = 60f;
    [SerializeField] private Vector3 spawnPosition = Vector3.zero;

    [Header("References")]
    [SerializeField] private AIAgent agentPrefab;
    [SerializeField] private Transform exitPoint;
    [SerializeField] private Vector3 levelBounds = new Vector3(50, 10, 50);

    private List<AIAgent> testAgents = new List<AIAgent>();
    private float elapsedTime = 0f;
    private bool isTestRunning = false;

    public void StartPlayabilityTest()
    {
        if (agentPrefab == null)
        {
            Debug.LogError("[PlayabilityTester] AI Agent prefab is not assigned!");
            return;
        }

        Debug.Log($"[PlayabilityTester] Starting test with {numberOfAgents} agents for {testDuration} seconds");

        elapsedTime = 0f;
        isTestRunning = true;

        // AI 에이전트 생성
        for (int i = 0; i < numberOfAgents; i++)
        {
            AIAgent agent = Instantiate(agentPrefab, spawnPosition + Vector3.right * i, Quaternion.identity);
            agent.name = $"TestAgent_{i}";
            testAgents.Add(agent);

            // 출구로 이동하도록 설정
            if (exitPoint != null)
            {
                agent.SetTarget(exitPoint);
            }
        }
    }

    void Update()
    {
        if (!isTestRunning) return;

        elapsedTime += Time.deltaTime;

        if (elapsedTime >= testDuration)
        {
            EndPlayabilityTest();
        }
    }

    public void EndPlayabilityTest()
    {
        isTestRunning = false;

        Debug.Log("[PlayabilityTester] Test ended. Results:");

        foreach (var agent in testAgents)
        {
            var result = agent.GetResult();

            Debug.Log($"  Agent: Items={result.itemsCollected}, Enemies={result.enemiesEncountered}, " +
                     $"Distance={result.totalDistance:F2}, Time={result.timeSpent:F2}s, Exit={result.reachedExit}");
        }

        // 테스트 에이전트 정리
        foreach (var agent in testAgents)
        {
            Destroy(agent.gameObject);
        }
        testAgents.Clear();
    }
}
*/