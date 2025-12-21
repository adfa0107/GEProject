using System.Collections.Generic;
using System.Linq;
using Core;
using Optimization;
using UnityEngine;

namespace GLDL.Constraints
{
    [GLDLDescription("Places a facility within a specified min/max position range.")]
    [System.Serializable]
    public class PlaceInRange : Constraint
    {
        public string facility;
        public Vector3 minPosition = Vector3.zero;
        public Vector3 maxPosition = Vector3.zero;

        public override void SetParameters(Dictionary<string, string> parameters)
        {
            if (parameters.TryGetValue("facility", out var fac)) facility = fac;
            if (parameters.TryGetValue("min_pos", out var minPosStr))
            {
                var minPos = minPosStr.Trim('(', ')').Split(',').Select(float.Parse).ToArray();
                if(minPos.Length == 3) minPosition = new Vector3(minPos[0], minPos[1], minPos[2]);
            }
            if (parameters.TryGetValue("max_pos", out var maxPosStr))
            {
                var maxPos = maxPosStr.Trim('(', ')').Split(',').Select(float.Parse).ToArray();
                if(maxPos.Length == 3) maxPosition = new Vector3(maxPos[0], maxPos[1], maxPos[2]);
            }
        }

        public override float CalculatePenalty(LevelState state)
        {
            // This constraint is not currently evaluated for penalty.
            return 0f;
        }
    }
}