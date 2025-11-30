using System.Collections.Generic;
using System.Linq;
using Core;
using Optimization;
using UnityEngine;
using UnityEngine.Serialization;

namespace GLDL.Constraints
{
    [GLDLDescription("Defines a facility with a predefined position and rotation.")]
    [System.Serializable]
    public class PredefinedFacility : Constraint
    {
        [FormerlySerializedAs("facilityName")] public string name;
        public Vector3 position = Vector3.zero;
        public Vector3 rotation = Vector3.zero;

        public PredefinedFacility(string name)
        {
            this.name = name;
        }

        public override void SetParameters(Dictionary<string, string> parameters)
        {
            if (parameters.TryGetValue("position", out var posStr))
            {
                var pos = posStr.Trim('(', ')').Split(',').Select(float.Parse).ToArray();
                if(pos.Length == 3) position = new Vector3(pos[0], pos[1], pos[2]);
            }
            if (parameters.TryGetValue("rotation", out var rotStr))
            {
                var rot = rotStr.Trim('(', ')').Split(',').Select(float.Parse).ToArray();
                if(rot.Length == 3) rotation = new Vector3(rot[0], rot[1], rot[2]);
            }
        }

        public override float CalculatePenalty(LevelState state)
        {
            // Definition constraints do not have a spatial penalty themselves.
            return 0f;
        }
    }
}