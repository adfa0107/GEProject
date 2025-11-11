using System.Collections.Generic;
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

        public override float CalculatePenalty(LevelStateLegacy state)
        {
            if (!state.FacilityDict.TryGetValue(facility, out var facilities))
            {
                return 0f;
            }
            if (facilities.Count == 0) return 0f;

            float penalty = 0f;
            Vector3 bounds = state.levelBounds;
            float wallThreshold = 2f; // How close is "by a wall"

            foreach (var fac in facilities)
            {
                float distToWall = Mathf.Min(
                    Mathf.Abs(fac.position.x - bounds.x / 2),
                    Mathf.Abs(fac.position.x + bounds.x / 2),
                    Mathf.Abs(fac.position.z - bounds.z / 2),
                    Mathf.Abs(fac.position.z + bounds.z / 2)
                );

                if (distToWall > wallThreshold)
                {
                    penalty += (distToWall - wallThreshold);
                }
            }
            return penalty;
        }
    }
}