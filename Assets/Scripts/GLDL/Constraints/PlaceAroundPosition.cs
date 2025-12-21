using System.Collections.Generic;
using System.Linq;
using Core;
using Optimization;
using UnityEngine;

namespace GLDL.Constraints
{
    [GLDLDescription("Places a facility around a target position within a radius.")]
    [System.Serializable]
    public class PlaceAroundPosition : Constraint
    {
        public string facility;
        public Vector3 targetPosition = Vector3.zero;
        public float radius = 5f;

        public override void SetParameters(Dictionary<string, string> parameters)
        {
            if (parameters.TryGetValue("facility", out var fac)) facility = fac;
            if (parameters.TryGetValue("position", out var posStr))
            {
                var pos = posStr.Trim('(', ')').Split(',').Select(float.Parse).ToArray();
                if(pos.Length == 3) targetPosition = new Vector3(pos[0], pos[1], pos[2]);
            }
            if (parameters.TryGetValue("radius", out var radStr) && float.TryParse(radStr, out var rad)) radius = rad;
        }

        public override float CalculatePenalty(LevelState state)
        {
            // This constraint is not currently evaluated for penalty.
            return 0f;
        }
    }
}