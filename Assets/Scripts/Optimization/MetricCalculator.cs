using System.Collections.Generic;
using GLDL;
using UnityEngine;

namespace Optimization
{
    /// <summary>
    /// TotalMetric 계산 (논문 공식)
    /// </summary>
    [CreateAssetMenu(fileName = "Optimization Metric Calculator", menuName = "Optimization Metric Calculator")]
    public class MetricCalculator : ScriptableObject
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

        public float CalculateTotalMetric(LevelStateLegacy state, List<Constraint> constraints)
        {
            // P: Total Spatial Penalty
            float spatialPenalty = ConstraintEvaluator.EvaluateSpatialPenalty(state, constraints,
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

        private float CalculateClusterDegree(LevelStateLegacy state)
        {
            float clusterSum = 0f;
            float epsilon = 0.01f;

            for (int i = 0; i < state.Facilities.Count; i++)
            {
                for (int j = i + 1; j < state.Facilities.Count; j++)
                {
                    float distance = Vector3.Distance(
                        state.Facilities[i].position,
                        state.Facilities[j].position
                    );

                    clusterSum += 1f / (distance + epsilon);
                }
            }

            return clusterSum;
        }

        private float CalculateSparsityMetric(LevelStateLegacy state)
        {
            List<Vector3> gridPoints = GenerateGridPoints(state.levelBounds);

            float maxMinDistance = 0f;

            foreach (var gridPoint in gridPoints)
            {
                float minDistanceToFacility = float.MaxValue;

                foreach (var facility in state.Facilities)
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
}
