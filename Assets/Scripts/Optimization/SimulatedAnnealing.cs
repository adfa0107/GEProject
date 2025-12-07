//#define LOG_OPTIMIZATIONS

using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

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

        public override IEnumerator Optimize(LevelState state, LevelStateMemory bestState)
        {
            if (metricWeight == null)
            {
                Debug.LogError("[SA] MetricWeight is not assigned on the optimizer.");
                yield break;
            }
            LevelStateMemory currentState = new LevelStateMemory();
            
            state.CalculateTotalMetric(metricWeight);
            
            currentState.Update(state);
            bestState.Update(state);

            float temperature = initialTemperature;
            int iteration = 0;
            int frameIteration = 0;
#if LOG_OPTIMIZATIONS
            Debug.Log($"[SA] Starting optimization. Initial Metric: {currentState.TotalMetric:F2}");
#endif

            while (temperature > minTemperature && iteration < maxOptimizationIterations)
            {
                for (int i = 0; i < iterationsPerTemperature; i++)
                {
                    if (frameIteration >= maxIterationsPerFrame)
                    {
#if LOG_OPTIMIZATIONS
                        Debug.Log($"[SA] Iteration#{iteration}: Temp {temperature:F2}, Current {currentState.TotalMetric:F2}, Best {bestState.TotalMetric:F2}");
#endif
                        yield return null;
                        frameIteration = 0;
                    }
                    state.MoveNext();
                    state.CalculateTotalMetric(metricWeight);

                    float deltaE = state.TotalMetric - currentState.TotalMetric;

                    if (deltaE < 0 || Random.value < Mathf.Exp(-deltaE / temperature))
                    {
                        currentState.Update(state);

                        if (currentState.TotalMetric < bestState.TotalMetric)
                        {
                            bestState.Update(state);
#if LOG_OPTIMIZATIONS
                            Debug.Log($"[SA] New best found at iteration {iteration}: {bestState.TotalMetric:F2}");
#endif
                        }
                    }
                    else
                    {
                        state.MovePrev();
                    }

                    iteration++;
                    frameIteration++;
                }

                temperature *= coolingRate;
            }
#if LOG_OPTIMIZATIONS
            Debug.Log($"[SA] Optimization complete! Final Best Metric: {bestState.TotalMetric:F2}");
#endif
        }
    }
}
