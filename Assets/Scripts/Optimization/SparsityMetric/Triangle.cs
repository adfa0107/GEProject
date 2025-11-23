using System;
using UnityEngine;

namespace Optimization.SparsityMetric
{
    public readonly struct Triangle : IEquatable<Triangle>
    {
        private readonly Vector3 _a;
        private readonly Vector3 _b;
        private readonly Vector3 _c;

        public readonly Edge ab;
        public readonly Edge bc;
        public readonly Edge ca;

        public readonly Circle circumCircle;

        public Triangle(Vector3 a, Vector3 b, Vector3 c, out bool isValid)
        {
            a.y = 0;
            b.y = 0;
            c.y = 0;
            
            _a = a;
            _b = b;
            _c = c;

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
            return other._a == _a || other._a == _b || other._a == _c || 
                   other._b == _a || other._b == _b || other._b == _c ||
                   other._c == _a || other._c == _b || other._c == _c;
        }

        public void DebugDraw(Color triangleColor, Color circleColor, float duration)
        {
            Debug.DrawLine(_a, _b, triangleColor, duration);
            Debug.DrawLine(_b, _c, triangleColor, duration);
            Debug.DrawLine(_c, _a, triangleColor, duration);
            circumCircle.DebugDraw(circleColor, duration);
        }

        public bool Equals(Triangle other)
        {
            return _a.Equals(other._a) && _b.Equals(other._b) && _c.Equals(other._c) && ab.Equals(other.ab) && bc.Equals(other.bc) && ca.Equals(other.ca) && circumCircle.Equals(other.circumCircle);
        }

        public override bool Equals(object obj)
        {
            return obj is Triangle other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_a, _b, _c, ab, bc, ca, circumCircle);
        }
    }
}