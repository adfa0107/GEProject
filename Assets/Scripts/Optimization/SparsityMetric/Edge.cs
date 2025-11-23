using System;
using UnityEngine;

namespace Optimization.SparsityMetric
{
    public readonly struct Edge : IEquatable<Edge>
    {
        private readonly Vector3 _a;
        private readonly Vector3 _b;

        public Edge(Vector3 a, Vector3 b)
        {
            _a = a;
            _b = b;
        }

        public bool Equals(Edge other)
        {
            return _a.Equals(other._a) && _b.Equals(other._b);
        }

        public override bool Equals(object obj)
        {
            return obj is Edge other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_a, _b);
        }
    }
}