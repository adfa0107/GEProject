#define LOG_OPTIMIZATIONS

using System;
using System.Collections;
using System.Collections.Generic;
using Core;
using Facilities;
using GLDL;
using UnityEngine;
using UnityEngine.Profiling;
using Random = UnityEngine.Random;

namespace Optimization
{
    /// <summary>
    /// Simulated Annealing 최적화 알고리즘
    /// </summary>
    public class SimulatedAnnealing : OptimizationEngine
    {
        private const float POSITION_DELTA = 2.0f;
        private const float ROTATION_DELTA = 30f;
        
        [Header("SA Parameters")]
        [SerializeField] private float initialTemperature = 1000f;
        [SerializeField] private float coolingRate = 0.995f;
        [SerializeField] private float minTemperature = 0.1f;
        [SerializeField] private int iterationsPerTemperature = 100;
        [SerializeField] private int maxIterationsPerFrame = 200;

        private GhostTransformMemory _lastChange;

        public override IEnumerator Optimize(LevelState state, LevelStateMemory bestState)
        {
            LevelStateMemory currentState = new LevelStateMemory();
            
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
                    UpdateState(state);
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
                        _lastChange.ghost.Position = _lastChange.position;
                        _lastChange.ghost.rotation = _lastChange.rotation;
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

        private void UpdateState(LevelState state)
        {
            int changeType = Random.Range(0, 2);
            FacilityGhost ghost = null;

            switch (changeType)
            {
                case 0: // 위치 변경
                    ghost = state.GetRandomFacility();
                    _lastChange = new GhostTransformMemory()
                    {
                        ghost = ghost,
                        position = ghost.Position,
                        rotation = ghost.rotation
                    };
                    Vector3 newPosition = ghost.Position + new Vector3(Random.Range(-POSITION_DELTA, POSITION_DELTA), 0, Random.Range(-POSITION_DELTA, POSITION_DELTA));
                    state.FacilityGhostManager.UpdatePosition(ghost, newPosition);
                    break;

                case 1: // 회전 변경
                    ghost = state.GetRandomFacility();
                    _lastChange = new GhostTransformMemory()
                    {
                        ghost = ghost,
                        position = ghost.Position,
                        rotation = ghost.rotation
                    };
                    float currentY = ghost.rotation.eulerAngles.y;
                    float newY = currentY + Random.Range(-ROTATION_DELTA, ROTATION_DELTA);
                    ghost.rotation = Quaternion.Euler(0, newY, 0);
                    break;
/*
                case 2: // 시설 교환
                    if (state.FacilityGhostManager.AllGhosts.Count > 1)
                    {
                        (FacilityGhost a, FacilityGhost b) = state.GetRandomTwoFacilities();
                        Vector3 aPosition = a.Position;
                        state.FacilityGhostManager.UpdatePosition(a, b.Position);
                        state.FacilityGhostManager.UpdatePosition(b, aPosition);
                        (a.rotation, b.rotation) = (b.rotation, a.rotation);
                    }
                    break;
                    */
            }
        }

        private void Update()
        {
            LevelState state = GetLevelState(new Bounds(Vector3.zero, Vector3.one * 50), new List<Constraint>());
            int cellX = state.FacilityGhostManager.CellX;
            int cellZ = state.FacilityGhostManager.CellZ;
            Func<int, int, Vector3> getGridPosition = state.FacilityGhostManager.GetGridPosition;
            
            for (int i = 0; i < cellX; i++)
            {
                Debug.DrawLine(getGridPosition(i, 0), getGridPosition(i, cellZ - 1), Color.green);
            }
            
            for (int i = 0; i < state.FacilityGhostManager.CellZ; i++)
            {
                Debug.DrawLine(getGridPosition(0, i), getGridPosition(cellX - 1, i), Color.green);
            }
        }
    }
}
