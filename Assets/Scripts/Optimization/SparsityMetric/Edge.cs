using System;
using UnityEngine;

namespace Optimization.SparsityMetric
{
    public readonly struct Edge : IEquatable<Edge>
    {
        public readonly Vector3 a;
        public readonly Vector3 b;

        public Edge(Vector3 a, Vector3 b)
        {
            this.a = a;
            this.b = b;
        }

        public bool Equals(Edge other)
        {
            return a.Equals(other.a) && b.Equals(other.b) || a.Equals(other.b) && b.Equals(other.a);
        }

        public override bool Equals(object obj)
        {
            return obj is Edge other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(a, b);
        }
    }
}