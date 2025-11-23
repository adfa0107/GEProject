using System;
using UnityEngine;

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

        public int gridIndex;
        
        private Bounds _bounds;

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

        public void Init(FacilityGhost other)
        {
            name = other.name;
            rotation = other.rotation;
            gridIndex = other.gridIndex;
            _bounds = other._bounds;
        }
    }
}