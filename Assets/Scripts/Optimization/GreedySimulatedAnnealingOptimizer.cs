using System.Collections;
using Facilities;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Optimization
{
    /// <summary>
    /// Builds an initial layout greedily, then refines it with simulated annealing to escape local minima.
    /// </summary>
    public class GreedySimulatedAnnealingOptimizer : OptimizationEngine
    {
        [Header("Greedy Settings")]
        [SerializeField] private int greedyCandidatesPerFacility = 8;

        [Header("Simulated Annealing")]
        [SerializeField] private float initialTemperature = 250f;
        [SerializeField] private float coolingRate = 0.98f;
        [SerializeField] private float minTemperature = 0.5f;
        [SerializeField] private int iterationsPerTemperature = 50;

        [SerializeField] private bool logDebug = true;

        private int _frameIteration;
        private int _totalIteration;

        public override IEnumerator Optimize(LevelState initialState, LevelStateMemory bestState)
        {
            if (metricWeight == null)
            {
                Debug.LogError("[GreedySA] MetricWeight is not assigned on the optimizer.");
                yield break;
            }

            _frameIteration = 0;
            _totalIteration = 0;

            if (initialState == null || initialState.AllGhosts == null || initialState.AllGhosts.Count == 0 || bestState == null)
            {
                Debug.LogWarning("[GreedySA] Initial state is null or empty. Returning initial state.");
                yield break;
            }

            if (logDebug)
                Debug.Log("[GreedySA] Building greedy initial layout...");

            yield return BuildGreedyInitialState(initialState);

            if (logDebug)
                Debug.Log($"[GreedySA] Greedy init metric = {initialState.TotalMetric:F2}. Starting simulated annealing...");

            yield return RunSimulatedAnnealing(initialState, bestState);

            if (logDebug)
                Debug.Log($"[GreedySA] Simulated annealing finished. Final metric = {bestState.TotalMetric:F2}");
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

                    if (_totalIteration >= maxOptimizationIterations)
                    {
                        facility.Position = bestPosition;
                        facility.rotation = bestRotation;
                        yield break;
                    }
                }

                facility.Position = bestPosition;
                facility.rotation = bestRotation;
                state.CalculateTotalMetric(metricWeight);
            }
        }

        private IEnumerator RunSimulatedAnnealing(LevelState state, LevelStateMemory bestState)
        {
            LevelStateMemory currentState = new LevelStateMemory();

            state.CalculateTotalMetric(metricWeight);
            currentState.Update(state);
            bestState.Update(state);

            float temperature = initialTemperature;
            int iteration = 0;

            while (temperature > minTemperature && iteration < maxOptimizationIterations)
            {
                if (logDebug)
                    Debug.Log($"[GreedySA] Temp={temperature:F2}, Iteration={iteration}, Current={currentState.TotalMetric:F2}, Best={bestState.TotalMetric:F2}");

                for (int i = 0; i < iterationsPerTemperature && iteration < maxOptimizationIterations; i++)
                {
                    state.MoveNext();
                    state.CalculateTotalMetric(metricWeight);

                    float deltaMetric = state.TotalMetric - currentState.TotalMetric;

                    if (deltaMetric < 0f || Random.value < Mathf.Exp(-deltaMetric / Mathf.Max(temperature, 0.0001f)))
                    {
                        currentState.Update(state);

                        if (currentState.TotalMetric < bestState.TotalMetric)
                        {
                            bestState.Update(state);
                        }
                    }
                    else
                    {
                        state.MovePrev();
                    }

                    iteration++;
                    _frameIteration++;
                    _totalIteration++;

                    if (_frameIteration >= maxIterationsPerFrame)
                    {
                        _frameIteration = 0;
                        yield return null;
                    }

                    if (_totalIteration >= maxOptimizationIterations)
                    {
                        break;
                    }
                }

                temperature *= coolingRate;
            }
        }
    }
}
