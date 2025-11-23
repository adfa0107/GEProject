using UnityEngine;

namespace Optimization.SparsityMetric
{
    public readonly struct Circle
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
    }
}