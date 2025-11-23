using System;
using UnityEngine;

namespace Optimization.SparsityMetric
{
    public readonly struct Circle : IEquatable<Circle>
    {
        private readonly Vector3 _center;
        public readonly float sqrRadius;

        public Circle(Vector3 center, float sqrRadius)
        {
            _center = center;
            this.sqrRadius = sqrRadius;
        }

        public bool Contains(Vector3 point)
        {
            return (point - _center).sqrMagnitude < sqrRadius;
        }

        public bool Equals(Circle other)
        {
            return _center.Equals(other._center) && sqrRadius.Equals(other.sqrRadius);
        }

        public override bool Equals(object obj)
        {
            return obj is Circle other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_center, sqrRadius);
        }
    }
}