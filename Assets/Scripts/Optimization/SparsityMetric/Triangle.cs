using System;
using UnityEngine;

namespace Optimization.SparsityMetric
{
    public readonly struct Triangle : IEquatable<Triangle>
    {
        private readonly Vector3 _a;
        private readonly Vector3 _b;
        private readonly Vector3 _c;
        
        private readonly Vector3 _circumcenter;
        private readonly float _sqrRadius;
        
        public float SqrRadius => _sqrRadius;

        public Triangle(Vector3 a, Vector3 b, Vector3 c, out bool isValid)
        {
            a.y = 0;
            b.y = 0;
            c.y = 0;
            
            _a = a;
            _b = b;
            _c = c;
            
            float d = 2 * (a.x * (b.z - c.z) + b.x * (c.z - a.z) + c.x * (a.z - b.z));

            if (Mathf.Approximately(d, 0f))
            {
                isValid = false;
                _circumcenter = Vector3.zero;
                _sqrRadius = 0f;
                return;
            }
            
            isValid = true;

            float aSqrMag = a.sqrMagnitude;
            float bSqrMag = b.sqrMagnitude;
            float cSqrMag = c.sqrMagnitude;
            
            float uX = (aSqrMag * (b.z - c.z) + bSqrMag * (c.z - a.z) + cSqrMag * (a.z - b.z)) / d;
            float uZ = (aSqrMag * (c.x - b.x) + bSqrMag * (a.x - c.x) + cSqrMag * (b.x - a.x)) / d;
            
            _circumcenter = new Vector3(uX, 0, uZ);
            _sqrRadius = (a - _circumcenter).sqrMagnitude;
        }

        public bool IsCircumcircleContainPoint(Vector3 point)
        {
            return (point - _circumcenter).sqrMagnitude < _sqrRadius;
        }

        public bool Equals(Triangle other)
        {
            return _a.Equals(other._a) && _b.Equals(other._b) && _c.Equals(other._c) && _circumcenter.Equals(other._circumcenter) && _sqrRadius.Equals(other._sqrRadius);
        }

        public override bool Equals(object obj)
        {
            return obj is Triangle other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(_a, _b, _c, _circumcenter, _sqrRadius);
        }
    }
}