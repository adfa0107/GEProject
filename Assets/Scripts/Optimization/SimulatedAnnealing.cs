using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Simulated Annealing 최적화 알고리즘
/// </summary>
public class SimulatedAnnealing : MonoBehaviour
{
    [Header("SA Parameters")]
    [SerializeField] private float initialTemperature = 1000f;
    [SerializeField] private float coolingRate = 0.995f;
    [SerializeField] private float minTemperature = 0.1f;
    [SerializeField] private int iterationsPerTemperature = 100;

    [SerializeField] private MetricCalculator metricCalculator;

    void Awake()
    {
        if (metricCalculator == null)
            metricCalculator = FindObjectOfType<MetricCalculator>();
    }

    public LevelState Optimize(LevelState initialState, List<GLDLConstraint> constraints, int maxIterations)
    {
        LevelState currentState = initialState.Clone();
        LevelState bestState = currentState.Clone();

        // 초기 메트릭 계산
        currentState.totalMetric = metricCalculator.CalculateTotalMetric(currentState, constraints);
        bestState.totalMetric = currentState.totalMetric;

        float temperature = initialTemperature;
        int iteration = 0;

        Debug.Log($"[SA] Starting optimization. Initial Metric: {currentState.totalMetric:F2}");

        while (temperature > minTemperature && iteration < maxIterations)
        {
            for (int i = 0; i < iterationsPerTemperature; i++)
            {
                // 이웃 상태 생성
                LevelState neighborState = GenerateNeighbor(currentState);

                // 새 상태의 메트릭 계산
                neighborState.totalMetric = metricCalculator.CalculateTotalMetric(neighborState, constraints);

                // 에너지 차이 계산
                float deltaE = neighborState.totalMetric - currentState.totalMetric;

                // Acceptance 판단
                bool accept = false;
                if (deltaE < 0)
                {
                    accept = true;
                }
                else
                {
                    float acceptanceProbability = Mathf.Exp(-deltaE / temperature);
                    accept = Random.value < acceptanceProbability;
                }

                if (accept)
                {
                    currentState = neighborState;

                    if (currentState.totalMetric < bestState.totalMetric)
                    {
                        bestState = currentState.Clone();
                        Debug.Log($"[SA] New best found at iteration {iteration}: {bestState.totalMetric:F2}");
                    }
                }

                iteration++;
            }

            // 온도 감소
            temperature *= coolingRate;

            if (iteration % 1000 == 0)
            {
                Debug.Log($"[SA] Iteration {iteration}, Temp: {temperature:F2}, Current: {currentState.totalMetric:F2}, Best: {bestState.totalMetric:F2}");
            }
        }

        Debug.Log($"[SA] Optimization complete! Final Best Metric: {bestState.totalMetric:F2}");
        return bestState;
    }

    private LevelState GenerateNeighbor(LevelState state)
    {
        LevelState neighbor = state.Clone();

        if (neighbor.facilities.Count == 0)
            return neighbor;

        int facilityIndex = Random.Range(0, neighbor.facilities.Count);
        FacilityInstance facility = neighbor.facilities[facilityIndex];

        int changeType = Random.Range(0, 3);

        switch (changeType)
        {
            case 0: // 위치 변경
                float positionDelta = 2.0f;
                facility.position += new Vector3(
                    Random.Range(-positionDelta, positionDelta),
                    0,
                    Random.Range(-positionDelta, positionDelta)
                );

                facility.position = ClampToBounds(facility.position, state.levelBounds);
                break;

            case 1: // 회전 변경
                float rotationDelta = 30f;
                float currentY = facility.rotation.eulerAngles.y;
                float newY = currentY + Random.Range(-rotationDelta, rotationDelta);
                facility.rotation = Quaternion.Euler(0, newY, 0);
                break;

            case 2: // 시설 교환
                if (neighbor.facilities.Count > 1)
                {
                    int otherIndex = Random.Range(0, neighbor.facilities.Count);
                    if (otherIndex != facilityIndex)
                    {
                        Vector3 temp = neighbor.facilities[facilityIndex].position;
                        neighbor.facilities[facilityIndex].position = neighbor.facilities[otherIndex].position;
                        neighbor.facilities[otherIndex].position = temp;
                    }
                }
                break;
        }

        return neighbor;
    }

    private Vector3 ClampToBounds(Vector3 position, Vector3 bounds)
    {
        return new Vector3(
            Mathf.Clamp(position.x, -bounds.x / 2, bounds.x / 2),
            position.y,
            Mathf.Clamp(position.z, -bounds.z / 2, bounds.z / 2)
        );
    }
}
