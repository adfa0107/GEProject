using System.Collections;
using System.Collections.Generic;
using Facilities;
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
        
        private int _frameIteration;
        private int _totalIteration;

        private Vector3[] _posOffsets;
        private float[] _rotOffsets;

        public override IEnumerator Optimize(LevelState initialState, LevelStateMemory bestState)
        {
            if (metricWeight == null)
            {
                Debug.LogError("[GreedyLocalSearch] MetricWeight is not assigned on the optimizer.");
                yield break;
            }
            _frameIteration = 0;
            _totalIteration = 0;
            
            if (initialState == null || initialState.AllGhosts == null || initialState.AllGhosts.Count == 0 || bestState == null)
            {
                Debug.LogWarning("[GreedyLocalSearch] Initial state is null or empty. Returning initial state.");
                yield break;
            }
            
            if (logDebug)
                Debug.Log("[GreedyLocalSearch] Building greedy initial layout...");

            yield return BuildGreedyInitialState(initialState);

            if (logDebug)
                Debug.Log($"[GreedyLocalSearch] Greedy init metric = {initialState.TotalMetric:F2}. Starting local search...");

            yield return RunLocalSearch(initialState, bestState);

            if (logDebug)
                Debug.Log($"[GreedyLocalSearch] Local search finished. Final metric = {bestState.TotalMetric:F2}");
        }

        private IEnumerator BuildGreedyInitialState(LevelState state)
        {
            state.CalculateTotalMetric(metricWeight);
            
            foreach (FacilityGhost facility in state.AllGhosts)
            {
                float bestMetric = state.TotalMetric;
                Vector3 bestPosition = facility.Position;
                Quaternion bestRotation = facility.rotation;

                for (int c = 0; c < greedyCandidatesPerFacility; c++)
                {
                    facility.SetRandomPositionRotation(state.Bounds);
                    state.CalculateTotalMetric(metricWeight);
                    
                    if (state.TotalMetric < bestMetric)
                    {
                        bestMetric = state.TotalMetric;
                        bestPosition = facility.Position;
                        bestRotation = facility.rotation;
                    }

                    _frameIteration++;
                    _totalIteration++;
                    if (_frameIteration >= maxIterationsPerFrame)
                    {
                        _frameIteration = 0;
                        yield return null;
                    }
                }
                
                facility.Position = bestPosition;
                facility.rotation = bestRotation;
                state.CalculateTotalMetric(metricWeight);
            }
        }

        private IEnumerator RunLocalSearch(LevelState state, LevelStateMemory bestState)
        {
            bestState.Update(state);

            int iterations = Mathf.Min(maxLocalIterations, (maxOptimizationIterations - _totalIteration) / (state.AllGhosts.
                Count * 12));
            
            _posOffsets = new Vector3[]
            {
                new Vector3( positionStep, 0f,  0f),
                new Vector3(-positionStep, 0f,  0f),
                new Vector3(0f, 0f,  positionStep),
                new Vector3(0f, 0f, -positionStep),
            };
            _rotOffsets = new float[] { -rotationStepDegrees, rotationStepDegrees };

            for (int iter = 0; iter < iterations; iter++)
            {
                bool improvedThisIter = false;

                if (logDebug)
                    Debug.Log($"[GreedyLocalSearch] Local iteration {iter}, current metric = {state.TotalMetric:F2}");

                foreach (FacilityGhost facility in state.AllGhosts)
                {
                    Vector3 originalPos = facility.Position;
                    Quaternion originalRot = facility.rotation;

                    float originalMetric = state.TotalMetric;
                    
                    float bestMetricForFacility = originalMetric;
                    Vector3 bestPosForFacility = originalPos;
                    Quaternion bestRotForFacility = originalRot;

                    foreach (var offset in _posOffsets)
                    {
                        facility.Position = ClampToBounds(originalPos + offset, state.Bounds);
                        state.CalculateTotalMetric(metricWeight);

                        if (state.TotalMetric < bestMetricForFacility)
                        {
                            bestMetricForFacility = state.TotalMetric;
                            bestPosForFacility = facility.Position;
                        }
                        
                        _frameIteration++;
                        _totalIteration++;
                        if (_frameIteration >= maxIterationsPerFrame)
                        {
                            _frameIteration = 0;
                            yield return null;
                        }
                    }
                    
                    facility.Position = originalPos;

                    foreach (float rotOffset in _rotOffsets)
                    {
                        facility.rotation = Quaternion.Euler(
                            originalRot.eulerAngles.x,
                            originalRot.eulerAngles.y + rotOffset,
                            originalRot.eulerAngles.z
                        );
                        state.CalculateTotalMetric(metricWeight);
                        
                        
                        if (state.TotalMetric < bestMetricForFacility)
                        {
                            bestMetricForFacility = state.TotalMetric;
                            bestRotForFacility = facility.rotation;
                        }
                        
                        _frameIteration++;
                        _totalIteration++;
                        if (_frameIteration >= maxIterationsPerFrame)
                        {
                            _frameIteration = 0;
                            yield return null;
                        }
                    }

                    if (bestMetricForFacility < originalMetric)
                    {
                        facility.Position = bestPosForFacility;
                        facility.rotation = bestRotForFacility;
                        state.CalculateTotalMetric(metricWeight);

                        improvedThisIter = true;

                        if (state.TotalMetric < bestState.TotalMetric)
                        {
                            bestState.Update(state);
                        }
                    }
                    else
                    {
                        facility.Position = bestPosForFacility;
                        facility.rotation = bestRotForFacility;
                        state.CalculateTotalMetric(metricWeight);
                    }
                }

                if (!improvedThisIter)
                {
                    if (logDebug)
                        Debug.Log("[GreedyLocalSearch] No improvement in this iteration. Reached local optimum.");
                    break;
                }
            }
        }

        private Vector3 ClampToBounds(Vector3 position, Bounds bounds)
        {
            return new Vector3(
                Mathf.Clamp(position.x, bounds.min.x, bounds.max.x),
                position.y,
                Mathf.Clamp(position.z, bounds.min.z, bounds.max.z)
            );
        }
    }
}
