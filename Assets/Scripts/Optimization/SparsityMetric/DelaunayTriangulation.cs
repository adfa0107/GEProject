#define USE_PROFILER_DELAUNAY

using System.Collections.Generic;
using Facilities;
using UnityEngine;
#if USE_PROFILER_DELAUNAY
using UnityEngine.Profiling;
#endif

namespace Optimization.SparsityMetric
{
    public class DelaunayTriangulation
    {
        private readonly HashSet<Triangle> _triangles = new HashSet<Triangle>(128);
        private readonly HashSet<Triangle> _badTriangles = new HashSet<Triangle>(128);
        private readonly Dictionary<Edge, int> _edgeCounter = new Dictionary<Edge, int>(128);
        
        private Bounds _bounds;

        private Circle _maxRadiusCircle;
        private Triangle _superTriangle;
        
        public void Initialize(Bounds bounds)
        {
            _bounds = bounds;
        }

        public float GetMaxRadius(IReadOnlyList<FacilityGhost> ghosts)
        {
            Reset();
            _superTriangle = CreateSuperTriangle(_bounds);
            _triangles.Add(_superTriangle);

            foreach (FacilityGhost ghost in ghosts)
            {
#if USE_PROFILER_DELAUNAY
                Profiler.BeginSample("AddPoint");
#endif
                AddPoint(ghost.Position);
#if USE_PROFILER_DELAUNAY
                Profiler.EndSample();
#endif
            }

            _maxRadiusCircle = GetMaxRadiusCircle();

            return Mathf.Sqrt(_maxRadiusCircle.sqrRadius);
        }

        public float GetMaxRadius(IReadOnlyList<GameObject> objects)
        {
            Reset();
            _superTriangle = CreateSuperTriangle(_bounds);
            _triangles.Add(_superTriangle);
            
            foreach (GameObject @object in objects)
            {
                AddPoint(@object.transform.position);
            }
            
            _maxRadiusCircle = GetMaxRadiusCircle();
            
            return _maxRadiusCircle.sqrRadius;
        }

        public void Reset()
        {
            _triangles.Clear();
            _badTriangles.Clear();
            _edgeCounter.Clear();
        }

        public void DebugDraw(Color triangleColor, Color circleColor, Color badCircleColor, Color maxCircleColor, float duration)
        {
            foreach (Triangle triangle in _triangles)
            {
                if (!triangle.IsSubTriangle(_superTriangle))
                {
                    triangle.DebugDraw(triangleColor,triangle.circumCircle.IsInBounds(_bounds) ? circleColor : badCircleColor, duration);
                }
            }
            
            _maxRadiusCircle.DebugDraw(maxCircleColor, duration);
        }
        
        private Triangle CreateSuperTriangle(Bounds bounds)
        {
            return new Triangle(
                new Vector3(bounds.min.x, 0, bounds.min.z),
                new Vector3(bounds.max.x + bounds.size.x, 0, bounds.min.z),
                new Vector3(bounds.min.x, 0, bounds.max.z + bounds.size.z), out bool _);
        }
        
        private void AddPoint(Vector3 point)
        {
#if USE_PROFILER_DELAUNAY
            Profiler.BeginSample("Initialize");
#endif
            point.y = 0;
            
            _badTriangles.Clear();
            _edgeCounter.Clear();
#if USE_PROFILER_DELAUNAY
            Profiler.EndSample();
#endif
          
#if USE_PROFILER_DELAUNAY
            Profiler.BeginSample("FindBadTriangles");
#endif
            foreach (Triangle triangle in _triangles)
            {
                if (triangle.circumCircle.Contains(point))
                {
                    _badTriangles.Add(triangle);
                }
            }
#if USE_PROFILER_DELAUNAY
            Profiler.EndSample();
#endif

#if USE_PROFILER_DELAUNAY
            Profiler.BeginSample("RemoveBadTriangles");
#endif
            foreach (Triangle badTriangle in _badTriangles)
            {
                _triangles.Remove(badTriangle);
                CountEdge(badTriangle.ab);
                CountEdge(badTriangle.bc);
                CountEdge(badTriangle.ca);
            }
#if USE_PROFILER_DELAUNAY
            Profiler.EndSample();
#endif

#if USE_PROFILER_DELAUNAY
            Profiler.BeginSample("AddNewTriangles");
#endif
            foreach (Edge edge in _edgeCounter.Keys)
            {
                if (_edgeCounter[edge] == 1)
                {
                    _triangles.Add(new Triangle(point, edge.a, edge.b, out bool _));
                }
            }
#if USE_PROFILER_DELAUNAY
            Profiler.EndSample();
#endif
        }
        
        private Circle GetMaxRadiusCircle()
        {
            Circle maxCircle = new Circle();
            
            foreach (Triangle triangle in _triangles)
            {
                if (!triangle.IsSubTriangle(_superTriangle) && maxCircle.sqrRadius < triangle.circumCircle.sqrRadius && triangle.circumCircle.IsInBounds(_bounds))
                {
                    maxCircle = triangle.circumCircle;
                }
            }
            
            return maxCircle;
        }

        private void CountEdge(Edge edge)
        {
            _edgeCounter[edge] = _edgeCounter.GetValueOrDefault(edge, 0) + 1;
        }
    }
}