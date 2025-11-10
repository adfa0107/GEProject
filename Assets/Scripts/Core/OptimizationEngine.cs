using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 최적화 엔진 관리자
/// </summary>
public class OptimizationEngine : MonoBehaviour
{
    [Header("Optimization Type")]
    [SerializeField] private OptimizationType optimizationType = OptimizationType.SimulatedAnnealing;

    [Header("References")]
    [SerializeField] private SimulatedAnnealing simulatedAnnealing;
    [SerializeField] private MetricCalculator metricCalculator;

    public enum OptimizationType
    {
        SimulatedAnnealing,
        GeneticAlgorithm,
        Greedy
    }

    void Awake()
    {
        if (simulatedAnnealing == null)
            simulatedAnnealing = GetComponent<SimulatedAnnealing>();
        if (metricCalculator == null)
            metricCalculator = GetComponent<MetricCalculator>();
    }

    public LevelState Optimize(LevelState initialState, List<GLDLConstraint> constraints, int maxIterations)
    {
        Debug.Log($"[OptimizationEngine] Starting optimization with {optimizationType}");

        switch (optimizationType)
        {
            case OptimizationType.SimulatedAnnealing:
                return simulatedAnnealing.Optimize(initialState, constraints, maxIterations);

            default:
                Debug.LogWarning($"[OptimizationEngine] Optimization type {optimizationType} not implemented");
                return initialState;
        }
    }
}
