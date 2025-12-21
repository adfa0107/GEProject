using System;
using UnityEngine;

namespace Optimization.SparsityMetric
{
    public readonly struct Triangle : IEquatable<Triangle>
    {
        public readonly Vector3 a;
        public readonly Vector3 b;
        public readonly Vector3 c;

        public readonly Edge ab;
        public readonly Edge bc;
        public readonly Edge ca;

        public readonly Circle circumCircle;

        public Triangle(Vector3 a, Vector3 b, Vector3 c, out bool isValid)
        {
            //a.y = 0;
            //b.y = 0;
            //c.y = 0;
            
            this.a = a;
            this.b = b;
            this.c = c;

            ab = new Edge(a, b);
            bc = new Edge(b, c);
            ca = new Edge(a, c);
            
            float d = 2 * (a.x * (b.z - c.z) + b.x * (c.z - a.z) + c.x * (a.z - b.z));

            if (Mathf.Approximately(d, 0f))
            {
                circumCircle = new Circle();
                isValid = false;
                return;
            }

            float aSqrMag = a.sqrMagnitude;
            float bSqrMag = b.sqrMagnitude;
            float cSqrMag = c.sqrMagnitude;
            
            float uX = (aSqrMag * (b.z - c.z) + bSqrMag * (c.z - a.z) + cSqrMag * (a.z - b.z)) / d;
            float uZ = (aSqrMag * (c.x - b.x) + bSqrMag * (a.x - c.x) + cSqrMag * (b.x - a.x)) / d;
            
            Vector3 circumCenter = new Vector3(uX, 0, uZ);
            circumCircle = new Circle(circumCenter, (a - circumCenter).sqrMagnitude);
            isValid = true;
        }

        public bool IsSubTriangle(Triangle other)
        {
            return IsContain(other.a) || IsContain(other.b) || IsContain(other.c);
        }

        public bool IsContain(Vector3 point)
        {
            return a == point || b == point || c == point;
        }

        public void DebugDraw(Color triangleColor, Color circleColor, float duration)
        {
            Debug.DrawLine(a, b, triangleColor, duration);
            Debug.DrawLine(b, c, triangleColor, duration);
            Debug.DrawLine(c, a, triangleColor, duration);
            circumCircle.DebugDraw(circleColor, duration);
        }

        public bool Equals(Triangle other)
        {
            return a.Equals(other.a) && b.Equals(other.b) && c.Equals(other.c) && ab.Equals(other.ab) && bc.Equals(other.bc) && ca.Equals(other.ca) && circumCircle.Equals(other.circumCircle);
        }

        public override bool Equals(object obj)
        {
            return obj is Triangle other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(a, b, c, ab, bc, ca, circumCircle);
        }
    }
}