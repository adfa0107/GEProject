using System;
using System.Collections.Generic;
using GLDL.Constraints;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Facilities
{
    public class FacilityGhost
    {
        public string name;

        public Vector3 Position
        {
            get => _bounds.center;
            set => _bounds.center = value;
        }
        
        public Quaternion rotation;

        public Vector3 Dimension
        {
            get => _bounds.size;
            set => _bounds.size = value;
        }

        public HashSet<string> tags;
        
        private Bounds _bounds;

        public void Init(PredefinedFacility facility)
        {
            name = facility.name;
            Position = facility.position;
            rotation = Quaternion.Euler(facility.rotation);
        }
        
        public void Init(NewFacility facility, Bounds bounds)
        {
            name = facility.name;
            SetRandomPositionRotation(bounds);
            tags = facility.tags;
        }
        
        public void Init(FacilityGhost other)
        {
            name = other.name;
            rotation = other.rotation;
            _bounds = other._bounds;
            tags = other.tags;
        }

        public void SetRandomPositionRotation(Bounds bounds)
        {
            Position = new Vector3(Random.Range(bounds.min.x, bounds.max.x), 0, Random.Range(bounds.min.z, bounds.max.z));
            rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
        }

        public float GetOverlapVolume(FacilityGhost other)
        {
            if (!_bounds.Intersects(other._bounds))
            {
                return 0f;
            }
            
            float xOverlap = Mathf.Max(0, Mathf.Min(_bounds.max.x, other._bounds.max.x) - Mathf.Max(_bounds.min.x, other._bounds.min.x));
            float yOverlap = Mathf.Max(0, Mathf.Min(_bounds.max.y, other._bounds.max.y) - Mathf.Max(_bounds.min.y, other._bounds.min.y));
            float zOverlap = Mathf.Max(0, Mathf.Min(_bounds.max.z, other._bounds.max.z) - Mathf.Max(_bounds.min.z, other._bounds.min.z));

            return xOverlap * yOverlap * zOverlap;
        }
    }
}