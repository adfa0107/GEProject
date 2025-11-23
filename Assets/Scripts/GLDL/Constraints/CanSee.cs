using System.Collections.Generic;
using Core;
using Facilities;
using Optimization;
using UnityEngine;

namespace GLDL.Constraints
{
    [GLDLDescription("Ensures one facility can see another.")]
    [System.Serializable]
    public class CanSee : Constraint
    {
        public string facility1;
        public string facility2;

        public override void SetParameters(Dictionary<string, string> parameters)
        {
            if (parameters.TryGetValue("facility1", out var f1)) facility1 = f1;
            if (parameters.TryGetValue("facility2", out var f2)) facility2 = f2;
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
                foreach (var f2 in facilities2)
                {
                    Vector3 direction = f2.Position - f1.Position;
                    if (Physics.Raycast(f1.Position, direction.normalized, direction.magnitude))
                    {
                        penalty += 1f; // Penalty for each obstruction
                    }
                }
            }
            return penalty;
        }
    }
}