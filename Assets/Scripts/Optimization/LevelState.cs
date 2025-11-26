using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using Facilities;
using GLDL;
using Optimization.SparsityMetric;
using UnityEngine;
using UnityEngine.Profiling;

namespace Optimization
{
    public class LevelState
    {
        private List<Constraint> _constraints = null;
        
        private readonly FacilityGhostManager _facilityGhostManager = new FacilityGhostManager();
        private readonly DelaunayTriangulation _delaunayTriangulation = new DelaunayTriangulation();
        
        public float TotalMetric { get; private set; }
        public FacilityGhostManager FacilityGhostManager => _facilityGhostManager;

        public void Init(Bounds bounds, float gridResolution)
        {
            _constraints = new List<Constraint>();
            _facilityGhostManager.Init(bounds, gridResolution);
            _delaunayTriangulation.Initialize(bounds);
        }

        public void AddConstraint(Constraint constraint)
        {
            _constraints.Add(constraint);
        }

        public FacilityGhost GetRandomFacility()
        {
            return _facilityGhostManager.NewGhosts[Random.Range(0, _facilityGhostManager.NewGhosts.Count)];
        }

        public (FacilityGhost first, FacilityGhost second) GetRandomTwoFacilities()
        {
            int firstIndex = Random.Range(0, _facilityGhostManager.NewGhosts.Count);
            int secondIndex = Random.Range(0, _facilityGhostManager.NewGhosts.Count - 1);
            if (secondIndex >= firstIndex) secondIndex++;
            return (_facilityGhostManager.NewGhosts[firstIndex], _facilityGhostManager.NewGhosts[secondIndex]);
        }

        public void CalculateTotalMetric(MetricWeight weight)
        {
            TotalMetric = 0f;
            
            Profiler.BeginSample("CalculateSpatialPenalty");
            TotalMetric += weight.spatialPenalty * CalculateSpatialPenalty(weight);
            Profiler.EndSample();
            Profiler.BeginSample("CalculateClusterDegree");
            TotalMetric += weight.clusterDegree * CalculateClusterDegree();
            Profiler.EndSample();
            Profiler.BeginSample("CalculateSparsityMetric");
            TotalMetric += weight.sparsity * CalculateSparsityMetric();
            Profiler.EndSample();
        }
        
        private float CalculateSpatialPenalty(MetricWeight metricWeight)
        {
            float penalty = 0;

            foreach (Constraint constraint in _constraints)
            {
                penalty += constraint.CalculatePenalty(this);
            }

            return penalty;
        }

        private float CalculateClusterDegree()
        {
            float clusterSum = 0;
            float epsilon = 0.001f;
            
            for (int i = 0; i < _facilityGhostManager.AllGhosts.Count; i++)
            {
                for (int j = i + 1; j < _facilityGhostManager.AllGhosts.Count; j++)
                {
                    float distance = Vector3.Distance(_facilityGhostManager.AllGhosts[i].Position, _facilityGhostManager.AllGhosts[j].Position);
                    clusterSum += 1 / (distance + epsilon);
                }
            }
            
            return clusterSum;
        }

        private float CalculateSparsityMetric()
        {
            return _delaunayTriangulation.GetMaxRadius(_facilityGhostManager.AllGhosts);
        }
    }
}