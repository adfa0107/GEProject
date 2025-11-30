using System.Collections.Generic;
using System.Linq;
using Core;
using Optimization;
using UnityEngine;
using UnityEngine.Serialization;

namespace GLDL.Constraints
{
    [GLDLDescription("Defines a new facility with a given count, tags, and dimensions.")]
    [System.Serializable]
    public class NewFacility : Constraint
    {
        [FormerlySerializedAs("facilityName")] public string name;
        public int count;
        public HashSet<string> tags = new HashSet<string>();
        public Vector3 dimensions = Vector3.one;

        public NewFacility(string name)
        {
            this.name = name;
        }

        public override void SetParameters(Dictionary<string, string> parameters)
        {
            if (parameters.TryGetValue("count", out var countStr)) count = int.Parse(countStr);
            if (parameters.TryGetValue("tags", out var tagsStr))
            {
                foreach (string tag in tagsStr.Trim('[', ']').Split(',').Select(t => t.Trim(' ', '\'', '"')))
                {
                    tags.Add(tag);
                }
            }
            if (parameters.TryGetValue("dimensions", out var dimsStr))
            {
                var dims = dimsStr.Trim('(', ')').Split(',').Select(float.Parse).ToArray();
                if(dims.Length == 3) dimensions = new Vector3(dims[0], dims[1], dims[2]);
            }
        }

        public override float CalculatePenalty(LevelState state)
        {
            // Definition constraints do not have a spatial penalty themselves.
            return 0f;
        }
    }
}