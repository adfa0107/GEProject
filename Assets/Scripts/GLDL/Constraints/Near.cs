using System.Collections.Generic;
using Core;
using Facilities;
using Optimization;
using UnityEngine;

namespace GLDL.Constraints
{
    [GLDLDescription("Ensures two facilities are within a specified distance.")]
    [System.Serializable]
    public class Near : Constraint
    {
        public string facility1;
        public string facility2;
        public float distance = 5f;

        public override void SetParameters(Dictionary<string, string> parameters)
        {
            if (parameters.TryGetValue("facility1", out var f1)) facility1 = f1;
            if (parameters.TryGetValue("facility2", out var f2)) facility2 = f2;
            if (parameters.TryGetValue("distance", out var distStr) && float.TryParse(distStr, out var dist)) distance = dist;
        }

        public override float CalculatePenalty(LevelState state)
        {
            if (!state.FacilityGhostManager.TryGetGhostsByName(facility1, out IReadOnlyList<FacilityGhost> facilities1))
            {
                return 0f;
            }
            if (!state.FacilityGhostManager.TryGetGhostsByName(facility2, out IReadOnlyList<FacilityGhost> facilities2))
            {
                return 0f;
            }

            if (facilities1.Count == 0 || facilities2.Count == 0)
                return 0f;

            float penalty = 0f;
            foreach (var f1 in facilities1)
            {
                float minDistance = float.MaxValue;
                foreach (var f2 in facilities2)
                {
                    float dist = Vector3.Distance(f1.Position, f2.Position);
                    minDistance = Mathf.Min(minDistance, dist);
                }

                if (minDistance > distance)
                {
                    penalty += (minDistance - distance);
                }
            }
            return penalty;
        }
    }
}