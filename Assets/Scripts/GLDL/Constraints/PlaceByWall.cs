using System.Collections.Generic;
using Core;
using Facilities;
using Optimization;
using UnityEngine;

namespace GLDL.Constraints
{
    [GLDLDescription("Places a facility near a wall.")]
    [System.Serializable]
    public class PlaceByWall : Constraint
    {
        public string facility;

        public override void SetParameters(Dictionary<string, string> parameters)
        {
            if (parameters.TryGetValue("facility", out var fac)) facility = fac;
        }

        public override float CalculatePenalty(LevelState state)
        {
            return 0;
        }
    }
}