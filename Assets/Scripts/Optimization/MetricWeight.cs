using System;
using UnityEngine;

namespace Optimization
{
    [CreateAssetMenu(menuName = "Optimization/Optimization Metric Weight")]
    public class MetricWeight : ScriptableObject
    {
        [Header("Penalty Weights")]
        [SerializeField] public float overlap;
        [SerializeField] public float bounds;
        
        [Header("Constraint Penalty Weights")]
        [SerializeField] public float near;
        [SerializeField] public float far;
        [SerializeField] public float canSee;
        
        [Header("Metric Weights")]
        [SerializeField] public float spatialPenalty = 1f;
        [SerializeField] public float clusterDegree = 100f;
        [SerializeField] public float sparsity = 500f;
    }
}