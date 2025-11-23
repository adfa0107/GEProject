using System.Collections.Generic;
using Core;
using Optimization;

namespace GLDL.Constraints
{
    [GLDLDescription("Aligns two facilities along a specified axis.")]
    [System.Serializable]
    public class Alignment : Constraint
    {
        public string facility1;
        public string facility2;
        public string axis = "x";

        public override void SetParameters(Dictionary<string, string> parameters)
        {
            if (parameters.TryGetValue("facility1", out var f1)) facility1 = f1;
            if (parameters.TryGetValue("facility2", out var f2)) facility2 = f2;
            if (parameters.TryGetValue("axis", out var a)) axis = a;
        }

        public override float CalculatePenalty(LevelState state)
        {
            // This constraint is not currently evaluated for penalty.
            return 0f;
        }
    }
}