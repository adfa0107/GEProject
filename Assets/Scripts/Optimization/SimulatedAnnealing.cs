using System.Collections;
using System.Collections.Generic;
using GLDL;
using UnityEngine;

namespace Optimization
{
    /// <summary>
    /// Simulated Annealing 최적화 알고리즘
    /// </summary>
    public class SimulatedAnnealing : OptimizationEngine
    {
        [Header("SA Parameters")]
        [SerializeField] private float initialTemperature = 1000f;
        [SerializeField] private float coolingRate = 0.995f;
        [SerializeField] private float minTemperature = 0.1f;
        [SerializeField] private int iterationsPerTemperature = 100;
        [SerializeField] private int maxIterationsPerFrame = 200;

        public override IEnumerator Optimize(LevelStateLegacy initialState, List<Constraint> constraints, System.Action<LevelStateLegacy> onComplete)
        {
            LevelStateLegacy currentState = new LevelStateLegacy();
            currentState.Assign(initialState);
            LevelStateLegacy bestState = new LevelStateLegacy();
            bestState.Assign(currentState);
            LevelStateLegacy neighborState = new LevelStateLegacy();

            currentState.totalMetric = metricCalculator.CalculateTotalMetric(currentState, constraints);
            bestState.totalMetric = currentState.totalMetric;

            float temperature = initialTemperature;
            int iteration = 0;
            int frameIteration = 0;

            Debug.Log($"[SA] Starting optimization. Initial Metric: {currentState.totalMetric:F2}");

            while (temperature > minTemperature && iteration < maxOptimizationIterations)
            {
                for (int i = 0; i < iterationsPerTemperature; i++)
                {
                    if (frameIteration >= maxIterationsPerFrame)
                    {
                        Debug.Log($"[SA] Iteration#{iteration}: Temp {temperature:F2}, Current {currentState.totalMetric:F2}, Best {bestState.totalMetric:F2}");
                        yield return null;
                        frameIteration = 0;
                    }

                    GenerateNeighbor(currentState, neighborState);
                    neighborState.totalMetric = metricCalculator.CalculateTotalMetric(neighborState, constraints);

                    float deltaE = neighborState.totalMetric - currentState.totalMetric;

                    if (deltaE < 0 || Random.value < Mathf.Exp(-deltaE / temperature))
                    {
                        currentState = neighborState;

                        if (currentState.totalMetric < bestState.totalMetric)
                        {
                            bestState.Assign(currentState);
                            Debug.Log($"[SA] New best found at iteration {iteration}: {bestState.totalMetric:F2}");
                        }
                    }

                    iteration++;
                    frameIteration++;
                }

                temperature *= coolingRate;
            }

            Debug.Log($"[SA] Optimization complete! Final Best Metric: {bestState.totalMetric:F2}");
            onComplete?.Invoke(bestState);
        }

        private void GenerateNeighbor(LevelStateLegacy state, LevelStateLegacy neighbor)
        {
            neighbor.Assign(state);

            if (neighbor.Facilities.Count == 0)
                return;

            int facilityIndex = Random.Range(0, neighbor.Facilities.Count);
            FacilityInstance facility = neighbor.Facilities[facilityIndex];

            int changeType = Random.Range(0, 3);

            switch (changeType)
            {
                case 0: // 위치 변경
                    float positionDelta = 2.0f;
                    facility.position += new Vector3(Random.Range(-positionDelta, positionDelta), 0, Random.Range(-positionDelta, positionDelta));
                    facility.position = ClampToBounds(facility.position, state.levelBounds);
                    break;

                case 1: // 회전 변경
                    float rotationDelta = 30f;
                    float currentY = facility.rotation.eulerAngles.y;
                    float newY = currentY + Random.Range(-rotationDelta, rotationDelta);
                    facility.rotation = Quaternion.Euler(0, newY, 0);
                    break;

                case 2: // 시설 교환
                    if (neighbor.Facilities.Count > 1)
                    {
                        int otherIndex = Random.Range(0, neighbor.Facilities.Count);
                        if (otherIndex != facilityIndex)
                        {
                            (neighbor.Facilities[facilityIndex].position, neighbor.Facilities[otherIndex].position) 
                                = (neighbor.Facilities[otherIndex].position, neighbor.Facilities[facilityIndex].position);
                        }
                    }
                    break;
            }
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
}
