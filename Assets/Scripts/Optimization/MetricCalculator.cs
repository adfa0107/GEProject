using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// TotalMetric 계산 (논문 공식)
/// </summary>
public class MetricCalculator : MonoBehaviour
{
    [Header("Penalty Weights")]
    [SerializeField] private float weightOverlap = 30f;
    [SerializeField] private float weightBounds = 30f;
    [SerializeField] private float weightNear = 10f;
    [SerializeField] private float weightFar = 15f;
    [SerializeField] private float weightCanSee = 20f;
    [SerializeField] private float weightByWall = 10f;

    [Header("Metric Weights")]
    [SerializeField] private float weightSpatialPenalty = 1f;
    [SerializeField] private float weightClusterDegree = 100f;
    [SerializeField] private float weightSparsity = 500f;

    [Header("Grid Parameters")]
    [SerializeField] private float gridResolution = 1f;

    private ConstraintEvaluator constraintEvaluator;

    void Awake()
    {
        constraintEvaluator = GetComponent<ConstraintEvaluator>();
    }

    public float CalculateTotalMetric(LevelState state, List<GLDLConstraint> constraints)
    {
        if (constraintEvaluator == null)
            constraintEvaluator = GetComponent<ConstraintEvaluator>();

        // P: Total Spatial Penalty
        float spatialPenalty = constraintEvaluator.EvaluateSpatialPenalty(state, constraints,
            weightOverlap, weightBounds, weightNear, weightFar, weightCanSee, weightByWall);

        // C: Cluster Degree
        float clusterDegree = CalculateClusterDegree(state);

        // S: Sparsity Metric
        float sparsityMetric = CalculateSparsityMetric(state);

        // 전체 메트릭
        float totalMetric =
            weightSpatialPenalty * spatialPenalty +
            weightClusterDegree * clusterDegree +
            weightSparsity * sparsityMetric;

        // 상태에 저장
        state.spatialPenalty = spatialPenalty;
        state.clusterDegree = clusterDegree;
        state.sparsityMetric = sparsityMetric;

        return totalMetric;
    }

    private float CalculateClusterDegree(LevelState state)
    {
        float clusterSum = 0f;
        float epsilon = 0.01f;

        for (int i = 0; i < state.facilities.Count; i++)
        {
            for (int j = i + 1; j < state.facilities.Count; j++)
            {
                float distance = Vector3.Distance(
                    state.facilities[i].position,
                    state.facilities[j].position
                );

                clusterSum += 1f / (distance + epsilon);
            }
        }

        return clusterSum;
    }

    private float CalculateSparsityMetric(LevelState state)
    {
        List<Vector3> gridPoints = GenerateGridPoints(state.levelBounds);

        float maxMinDistance = 0f;

        foreach (var gridPoint in gridPoints)
        {
            float minDistanceToFacility = float.MaxValue;

            foreach (var facility in state.facilities)
            {
                float dist = Vector3.Distance(gridPoint, facility.position);
                minDistanceToFacility = Mathf.Min(minDistanceToFacility, dist);
            }

            maxMinDistance = Mathf.Max(maxMinDistance, minDistanceToFacility);
        }

        return maxMinDistance;
    }

    private List<Vector3> GenerateGridPoints(Vector3 bounds)
    {
        List<Vector3> points = new List<Vector3>();

        for (float x = -bounds.x / 2; x <= bounds.x / 2; x += gridResolution)
        {
            for (float z = -bounds.z / 2; z <= bounds.z / 2; z += gridResolution)
            {
                points.Add(new Vector3(x, 0, z));
            }
        }

        return points;
    }
}
