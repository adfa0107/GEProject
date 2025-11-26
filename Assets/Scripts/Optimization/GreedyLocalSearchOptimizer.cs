using System.Collections;
using System.Collections.Generic;
using GLDL;
using UnityEngine;

namespace Optimization
{
    /// <summary>
    /// Greedy 초기 배치 + Hill-Climbing 기반 Local Search
    /// </summary>
    public class GreedyLocalSearchOptimizer : OptimizationEngine
    {
        [Header("Greedy Settings")]
        [Tooltip("시설 하나당 시도할 후보 위치 개수")]
        [SerializeField] private int greedyCandidatesPerFacility = 8;

        [Header("Local Search Settings")]
        [Tooltip("Local Search 전체 반복 횟수(전체 레벨에 대해서)")]
        [SerializeField] private int maxLocalIterations = 10;

        [Tooltip("한번에 이동하는 거리 (m)")]
        [SerializeField] private float positionStep = 1.0f;

        [Tooltip("한번에 회전하는 각도 (deg)")]
        [SerializeField] private float rotationStepDegrees = 15f;

        [SerializeField] private bool logDebug = true;

        public override IEnumerator Optimize(LevelState initialState, List<Constraint> constraints, System.Action<LevelState> onComplete)
        {
            if (initialState == null || initialState.Facilities == null || initialState.Facilities.Count == 0)
            {
                Debug.LogWarning("[GreedyLocalSearch] Initial state is null or empty. Returning initial state.");
                onComplete?.Invoke(initialState);
                yield break;
            }

            if (metricCalculator == null)
            {
                Debug.LogError("[GreedyLocalSearch] MetricCalculator is missing.");
                onComplete?.Invoke(initialState);
                yield break;
            }

            constraints ??= new List<Constraint>();

            if (logDebug)
                Debug.Log("[GreedyLocalSearch] Building greedy initial layout...");

            LevelState greedyState = BuildGreedyInitialState(initialState, constraints);

            if (logDebug)
                Debug.Log($"[GreedyLocalSearch] Greedy init metric = {greedyState.totalMetric:F2}. Starting local search...");

            LevelState refinedState = RunLocalSearch(greedyState, constraints);

            if (logDebug)
                Debug.Log($"[GreedyLocalSearch] Local search finished. Final metric = {refinedState.totalMetric:F2}");

            onComplete?.Invoke(refinedState);
            yield break;
        }

        private LevelState BuildGreedyInitialState(LevelState templateState, List<Constraint> constraints)
        {
            LevelState greedyState = new LevelState
            {
                levelBounds = templateState.levelBounds
            };

            foreach (var original in templateState.Facilities)
            {
                float bestMetric = float.MaxValue;
                Vector3 bestPosition = Vector3.zero;
                Quaternion bestRotation = Quaternion.identity;

                for (int c = 0; c < greedyCandidatesPerFacility; c++)
                {
                    LevelState candidateState = CloneState(greedyState);

                    FacilityInstance candidateFacility = CloneFacility(original, candidateState.Facilities.Count);
                    candidateFacility.position = GetRandomPositionInBounds(candidateState.levelBounds);
                    candidateFacility.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

                    AddFacilityUnsafe(candidateState, candidateFacility);

                    float metric = metricCalculator.CalculateTotalMetric(candidateState, constraints);

                    if (metric < bestMetric)
                    {
                        bestMetric = metric;
                        bestPosition = candidateFacility.position;
                        bestRotation = candidateFacility.rotation;
                    }
                }

                FacilityInstance finalFacility = CloneFacility(original, greedyState.Facilities.Count);
                finalFacility.position = bestPosition;
                finalFacility.rotation = bestRotation;

                AddFacilityUnsafe(greedyState, finalFacility);
            }

            greedyState.totalMetric = metricCalculator.CalculateTotalMetric(greedyState, constraints);
            return greedyState;
        }

        private LevelState RunLocalSearch(LevelState startState, List<Constraint> constraints)
        {
            LevelState current = CloneState(startState);
            LevelState best = CloneState(current);

            current.totalMetric = metricCalculator.CalculateTotalMetric(current, constraints);
            best.totalMetric = current.totalMetric;

            Vector3 bounds = current.levelBounds;
            int iterations = Mathf.Min(maxLocalIterations, maxOptimizationIterations);

            for (int iter = 0; iter < iterations; iter++)
            {
                bool improvedThisIter = false;

                if (logDebug)
                    Debug.Log($"[GreedyLocalSearch] Local iteration {iter}, current metric = {current.totalMetric:F2}");

                for (int i = 0; i < current.Facilities.Count; i++)
                {
                    FacilityInstance facility = current.Facilities[i];
                    Vector3 originalPos = facility.position;
                    Quaternion originalRot = facility.rotation;

                    float originalMetric = current.totalMetric;
                    float bestMetricForFacility = originalMetric;
                    Vector3 bestPosForFacility = originalPos;
                    Quaternion bestRotForFacility = originalRot;

                    Vector3[] posOffsets = new Vector3[]
                    {
                        new Vector3( positionStep, 0f,  0f),
                        new Vector3(-positionStep, 0f,  0f),
                        new Vector3(0f, 0f,  positionStep),
                        new Vector3(0f, 0f, -positionStep),
                    };

                    foreach (var offset in posOffsets)
                    {
                        facility.position = ClampToBounds(originalPos + offset, bounds);

                        float metric = metricCalculator.CalculateTotalMetric(current, constraints);

                        if (metric < bestMetricForFacility)
                        {
                            bestMetricForFacility = metric;
                            bestPosForFacility = facility.position;
                            bestRotForFacility = facility.rotation;
                        }

                        facility.position = originalPos;
                        facility.rotation = originalRot;
                    }

                    float[] rotOffsets = new float[] { -rotationStepDegrees, rotationStepDegrees };

                    foreach (float rotOffset in rotOffsets)
                    {
                        facility.position = originalPos;
                        facility.rotation = Quaternion.Euler(
                            originalRot.eulerAngles.x,
                            originalRot.eulerAngles.y + rotOffset,
                            originalRot.eulerAngles.z
                        );

                        float metric = metricCalculator.CalculateTotalMetric(current, constraints);

                        if (metric < bestMetricForFacility)
                        {
                            bestMetricForFacility = metric;
                            bestPosForFacility = facility.position;
                            bestRotForFacility = facility.rotation;
                        }

                        facility.position = originalPos;
                        facility.rotation = originalRot;
                    }

                    if (bestMetricForFacility < originalMetric)
                    {
                        facility.position = bestPosForFacility;
                        facility.rotation = bestRotForFacility;
                        current.totalMetric = bestMetricForFacility;

                        improvedThisIter = true;

                        if (current.totalMetric < best.totalMetric)
                        {
                            best = CloneState(current);
                        }
                    }
                    else
                    {
                        facility.position = originalPos;
                        facility.rotation = originalRot;
                        current.totalMetric = originalMetric;
                    }
                }

                if (!improvedThisIter)
                {
                    if (logDebug)
                        Debug.Log("[GreedyLocalSearch] No improvement in this iteration. Reached local optimum.");
                    break;
                }
            }

            return best;
        }

        private LevelState CloneState(LevelState source)
        {
            LevelState clone = new LevelState();
            clone.Assign(source);
            return clone;
        }

        private FacilityInstance CloneFacility(FacilityInstance source, int newId)
        {
            return new FacilityInstance
            {
                id = newId,
                facilityType = source.facilityType,
                position = source.position,
                rotation = source.rotation,
                dimensions = source.dimensions,
                tags = source.tags != null ? new List<string>(source.tags) : new List<string>()
            };
        }

        private void AddFacilityUnsafe(LevelState state, FacilityInstance facility)
        {
            state.AddFacility(facility);
        }

        private Vector3 GetRandomPositionInBounds(Vector3 bounds)
        {
            return new Vector3(
                Random.Range(-bounds.x / 2f, bounds.x / 2f),
                0f,
                Random.Range(-bounds.z / 2f, bounds.z / 2f)
            );
        }

        private Vector3 ClampToBounds(Vector3 position, Vector3 bounds)
        {
            return new Vector3(
                Mathf.Clamp(position.x, -bounds.x / 2f, bounds.x / 2f),
                position.y,
                Mathf.Clamp(position.z, -bounds.z / 2f, bounds.z / 2f)
            );
        }
    }
}
