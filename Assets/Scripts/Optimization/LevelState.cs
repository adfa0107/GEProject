#define PROFILER_LEVEL_STATE

using System.Collections.Generic;
using Core;
using Facilities;
using GLDL;
using GLDL.Constraints;
using Optimization.SparsityMetric;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Profiling;
using Stopwatch = System.Diagnostics.Stopwatch;

namespace Optimization
{
    public class LevelState
    {
        public Bounds Bounds { get; private set; }
        
        private readonly List<Constraint> _constraints = new List<Constraint>();
        private readonly List<FacilityGhost> _allGhosts = new List<FacilityGhost>();
        private readonly List<FacilityGhost> _newGhosts = new List<FacilityGhost>();
        private readonly Dictionary<string, List<FacilityGhost>> _nameCache = new Dictionary<string, List<FacilityGhost>>();
        private readonly List<GhostTransformMemory> _transformMemories = new List<GhostTransformMemory>();
        
        private bool _bIsPositionChanged = false;
        private bool _bCanMovePrev = false;
        private float _spatialPenalty = 0f;
        private float _clusterDegree = 0f;
        private float _sparsity = 0f;
        private Vector3 _positionDelta = Vector3.zero;
        private readonly float _rotationDelta = 30.0f;
        
        private readonly DelaunayTriangulation _delaunayTriangulation = new DelaunayTriangulation();
        
        public IReadOnlyList<FacilityGhost> AllGhosts => _allGhosts;
        public Dictionary<string, List<FacilityGhost>> NameCache => _nameCache;
        public Path Path { get; private set; }
        
        public float TotalMetric { get; private set; }
        public int MetricEvaluations { get; private set; }

        public void Init(Bounds bounds, Path path)
        {
            _delaunayTriangulation.Initialize(bounds);
            _bIsPositionChanged = true;
            Bounds = bounds;
            _positionDelta = Bounds.size * 0.02f;
            Path = path;
            MetricEvaluations = 0;
        }

        public void AddConstraint(Constraint constraint)
        {
            _constraints.Add(constraint);
        }

        public void AddPredefinedFacility(PredefinedFacility facility)
        {
            FacilityGhost ghost = new FacilityGhost();
            ghost.Init(facility);
            AddGhost(ghost);
        }

        public void AddNewFacility(NewFacility facility)
        {
            for (int i = 0; i < facility.count; i++)
            {
                FacilityGhost ghost = new FacilityGhost();
                ghost.Init(facility, Bounds);
                AddGhost(ghost);
                _newGhosts.Add(ghost);
            }
        }

        public bool TryGetFacilities(string name, out IReadOnlyList<FacilityGhost> ghosts)
        {
            bool result = _nameCache.TryGetValue(name, out List<FacilityGhost> ghostsList);
            ghosts = ghostsList;
            return result;
        }

        public void ResetMetricEvaluations()
        {
            MetricEvaluations = 0;
        }

        public void CalculateTotalMetric(MetricWeight weight)
        {
            if (weight == null)
            {
                Debug.LogError("[LevelState] MetricWeight is null. Please assign an Optimization Metric Weight asset.");
                return;
            }
            MetricEvaluations++;
            Stopwatch stopwatch = Stopwatch.StartNew();
            TotalMetric = 0f;

#if PROFILER_LEVEL_STATE
            Profiler.BeginSample("CalculateSpatialPenalty");
#endif
            CalculateSpatialPenalty(weight);
#if PROFILER_LEVEL_STATE
            Profiler.EndSample();
#endif
            if (_bIsPositionChanged)
            {
#if PROFILER_LEVEL_STATE
                Profiler.BeginSample("CalculateClusterDegree");
#endif
                CalculateClusterDegree();
#if PROFILER_LEVEL_STATE
                Profiler.EndSample();
#endif
#if PROFILER_LEVEL_STATE
                Profiler.BeginSample("CalculateSparsity");
#endif
                CalculateSparsity();
#if PROFILER_LEVEL_STATE
                Profiler.EndSample();
#endif
                _bIsPositionChanged = false;
            }
            
            TotalMetric = _spatialPenalty * weight.spatialPenalty + _clusterDegree * weight.clusterDegree + _sparsity * weight.sparsity;
            stopwatch.Stop();
            Debug.Log($"[LevelState] CalculateTotalMetric took {stopwatch.ElapsedMilliseconds} ms (TotalMetric: {TotalMetric:F2})");
        }

        public void MoveNext()
        {
            _bCanMovePrev = true;
            _transformMemories.Clear();
            int changeType = Random.Range(0, 2);
            FacilityGhost ghost = GetGhostToTransform(out int ghostIndex);

            switch (changeType)
            {
                case 0: // 위치 변경
                    _bIsPositionChanged = true;
                    ghost.Position += new Vector3(Random.Range(-_positionDelta.x, _positionDelta.x), 0, Random.Range(-_positionDelta.z, _positionDelta.z));
                    ghost.Position = new Vector3
                    {
                        x = Mathf.Clamp(ghost.Position.x, Bounds.min.x, Bounds.max.x),
                        y = 0,
                        z = Mathf.Clamp(ghost.Position.z, Bounds.min.z, Bounds.max.z)
                    };
                    break;

                case 1: // 회전 변경
                    float currentY = ghost.rotation.eulerAngles.y;
                    float newY = currentY + Random.Range(-_rotationDelta, _rotationDelta);
                    ghost.rotation = Quaternion.Euler(0, newY, 0);
                    break;

                case 2: // 시설 교환
                    FacilityGhost otherGhost = GetGhostToTransform(out _, ghostIndex);
                    (ghost.Position, otherGhost.Position) = (otherGhost.Position, ghost.Position);
                    (ghost.rotation, otherGhost.rotation) = (otherGhost.rotation, ghost.rotation);
                    break;
            }
        }

        public void MovePrev()
        {
            Assert.IsTrue(_bCanMovePrev);
            
            _bCanMovePrev = false;
            
            foreach (GhostTransformMemory memory in _transformMemories)
            {
                memory.ghost.Position = memory.position;
                memory.ghost.rotation = memory.rotation;
            }
            
            _transformMemories.Clear();
        }

        private void AddGhost(FacilityGhost ghost)
        {
            _allGhosts.Add(ghost);

            if (!_nameCache.TryGetValue(ghost.name, out List<FacilityGhost> ghosts))
            {
                ghosts = new List<FacilityGhost> { ghost };
                _nameCache[ghost.name] = ghosts;
            }
        }
        
        private void CalculateSpatialPenalty(MetricWeight metricWeight)
        {
            _spatialPenalty = 0;

            foreach (Constraint constraint in _constraints)
            {
                _spatialPenalty += constraint.CalculatePenalty(this);
            }
        }

        private void CalculateClusterDegree()
        {
            _clusterDegree = 0f;
            float epsilon = 0.001f;
            
            for (int i = 0; i < _allGhosts.Count; i++)
            {
                for (int j = i + 1; j < _allGhosts.Count; j++)
                {
                    float distance = Vector3.Distance(_allGhosts[i].Position, _allGhosts[j].Position);
                    _clusterDegree += 1 / (distance + epsilon);
                }
            }
        }

        private void CalculateSparsity()
        {
            _sparsity = _delaunayTriangulation.GetMaxRadius(_allGhosts);
        }

        private FacilityGhost GetGhostToTransform(out int ghostIndex, int ignoreIndex = int.MaxValue)
        {
            ghostIndex = Random.Range(0, _newGhosts.Count - ignoreIndex == int.MaxValue ? 0 : 1);

            if (ghostIndex > ignoreIndex)
            {
                ghostIndex++;
            }
            
            FacilityGhost ghost = _newGhosts[ghostIndex];
            _transformMemories.Add(new GhostTransformMemory{
                ghost = ghost,
                position = ghost.Position,
                rotation = ghost.rotation
            });

            return ghost;
        }
    }
}
