using System.Collections.Generic;
using UnityEngine;

namespace Optimization.SparsityMetric
{
    public class DelaunayTriangulation
    {
        private readonly HashSet<Triangle> _triangles = new HashSet<Triangle>(128);
        private readonly HashSet<Triangle> _badTriangles = new HashSet<Triangle>(128);
        private readonly Dictionary<Edge, int> _edges = new Dictionary<Edge, int>(128);
        
        private Bounds _bounds;

        private Triangle _maxRadiusTriangle;
        
        public IReadOnlyCollection<Triangle> Triangles => _triangles;

        public float Initialize(IReadOnlyList<GameObject> points, Bounds bounds)
        {
            _bounds = bounds;
            Triangle superTriangle = CreateSuperTriangle(bounds);
            _triangles.Add(superTriangle);
            foreach (GameObject point in points)
            {
                AddPointInInit(point.transform.position);
            }
            RemoveSuperTriangle(superTriangle);
            _maxRadiusTriangle = GetMaxRadius();
            
            return _maxRadiusTriangle.circumCircle.sqrRadius;
        }

        public void Reset()
        {
            _triangles.Clear();
            _badTriangles.Clear();
            _edges.Clear();
        }

        public Triangle GetMaxRadius()
        {
            float maxSqrRadius = float.MinValue;
            Triangle maxTriangle = new Triangle();
            
            foreach (Triangle triangle in _triangles)
            {
                if (maxSqrRadius < triangle.circumCircle.sqrRadius && triangle.circumCircle.IsInBounds(_bounds))
                {
                    maxTriangle = triangle;
                    maxSqrRadius = triangle.circumCircle.sqrRadius;
                }
            }
            
            return maxTriangle;
        }

        public void DebugDraw(Color triangleColor, Color circleColor, Color badCircleColor, Color maxCircleColor, float duration)
        {
            foreach (Triangle triangle in _triangles)
            {
                triangle.DebugDraw(triangleColor,triangle.circumCircle.IsInBounds(_bounds) ? circleColor : badCircleColor, duration);
            }
            
            _maxRadiusTriangle.circumCircle.DebugDraw(maxCircleColor, duration);
        }
        
        private Triangle CreateSuperTriangle(Bounds bounds)
        {
            return new Triangle(
                new Vector3(bounds.min.x, 0, bounds.min.z),
                new Vector3(bounds.max.x + bounds.size.x, 0, bounds.min.z),
                new Vector3(bounds.min.x, 0, bounds.max.z + bounds.size.z), out bool _);
        }

        private void AddPointInInit(Vector3 point)
        {
            _badTriangles.Clear();
            _edges.Clear();
            
            foreach (Triangle triangle in _triangles)
            {
                if (triangle.circumCircle.Contains(point))
                {
                    _badTriangles.Add(triangle);
                }
            }

            foreach (Triangle badTriangle in _badTriangles)
            {
                _triangles.Remove(badTriangle);
                CountEdge(badTriangle.ab);
                CountEdge(badTriangle.bc);
                CountEdge(badTriangle.ca);
            }

            foreach (Edge edge in _edges.Keys)
            {
                if (_edges[edge] == 1)
                {
                    _triangles.Add(new Triangle(point, edge.a, edge.b, out bool _));
                }
            }
        }

        private void RemoveSuperTriangle(Triangle superTriangle)
        {
            _badTriangles.Clear();
            
            foreach (Triangle triangle in _triangles)
            {
                if (triangle.IsSubTriangle(superTriangle))
                {
                    _badTriangles.Add(triangle);
                }
            }

            foreach (Triangle badTriangle in _badTriangles)
            {
                _triangles.Remove(badTriangle);
            }
        }

        private void CountEdge(Edge edge)
        {
            _edges[edge] = _edges.GetValueOrDefault(edge, 0) + 1;
        }
    }
}