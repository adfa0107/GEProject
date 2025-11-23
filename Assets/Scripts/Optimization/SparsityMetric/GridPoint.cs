using System.Collections.Generic;
using UnityEngine;

namespace Optimization.SparsityMetric
{
    public class GridPoint
    {
        private Vector3 _maxGridPoint;
        private Circle _maxCircle;

        public float Initialize(IReadOnlyList<GameObject> objects, Bounds bounds, float gridResolution)
        {
            float maxSqrDistance = 0;

            for (float x = bounds.min.x; x < bounds.max.x; x += gridResolution)
            {
                for (float z = bounds.min.z; z < bounds.max.z; z += gridResolution)
                {
                    float minSqrDistance = float.MaxValue;
                    Vector3 gridPoint = new Vector3(x, 0, z);
                    
                    foreach (GameObject @object in objects)
                    {
                        float sqrDistance = (@object.transform.position - gridPoint).sqrMagnitude;
                        
                        Circle circle = new Circle(gridPoint, sqrDistance);
                        
                        if (sqrDistance < minSqrDistance && circle.IsInBounds(bounds))
                        {
                            minSqrDistance = sqrDistance;
                        }
                    }
                    

                    if (!Mathf.Approximately(minSqrDistance, float.MaxValue) && minSqrDistance > maxSqrDistance)
                    {
                        maxSqrDistance = minSqrDistance;
                        _maxGridPoint = gridPoint;
                    }
                }
            }
            
            _maxCircle = new Circle(_maxGridPoint, maxSqrDistance);

            return maxSqrDistance;
        }

        public void DebugDraw(Color color, float duration)
        {
            _maxCircle.DebugDraw(color, duration);
        }
    }
}