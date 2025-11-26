using System;
using UnityEngine;

namespace Optimization.SparsityMetric
{
    public readonly struct Circle : IEquatable<Circle>
    {
        private const int SEGMENT = 32;
        private const float ANGLE_STEP = Mathf.PI * 2 / SEGMENT;
        public readonly Vector3 center;
        public readonly float sqrRadius;

        public Circle(Vector3 center, float sqrRadius)
        {
            this.center = center;
            this.sqrRadius = sqrRadius;
        }

        public void DebugDraw(Color color, float duration)
        {
            float radius = Mathf.Sqrt(sqrRadius);
            float angle = 0;
            Vector3 position = center + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;

            for (int i = 1; i <= SEGMENT; i++)
            {
                angle += ANGLE_STEP;
                Vector3 nextPosition = center + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;
                
                Debug.DrawLine(position, nextPosition, color, duration);
                position = nextPosition;
            }
        }

        public bool Contains(Vector3 point)
        {
            return (point - center).sqrMagnitude < sqrRadius;
        }
        
        public bool IsInBounds(Bounds bounds)
        {
            float dMaxX = bounds.max.x - center.x;
            float dMinX = bounds.min.x - center.x;
            float dMaxZ = bounds.max.z - center.z;
            float dMinZ = bounds.min.z - center.z;
            
            return sqrRadius <= dMaxX * dMaxX
                   && sqrRadius <= dMinX * dMinX
                   && sqrRadius <= dMaxZ * dMaxZ
                   && sqrRadius <= dMinZ * dMinZ;
        }

        public bool Equals(Circle other)
        {
            return center.Equals(other.center) && sqrRadius.Equals(other.sqrRadius);
        }

        public override bool Equals(object obj)
        {
            return obj is Circle other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(center, sqrRadius);
        }
    }
}