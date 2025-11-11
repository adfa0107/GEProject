using System.Collections.Generic;
using Facilities;
using GLDL;
using GLDL.Constraints;
using UnityEngine;

namespace Core
{
    public class LevelState
    {
        public Vector3 bounds;
        
        private readonly List<FacilityGhost> _facilities = new List<FacilityGhost>();
        private readonly Dictionary<string, List<FacilityGhost>> _nameIndex = new Dictionary<string, List<FacilityGhost>>();
        private List<FacilityGhost> _predefinedFacilities = null;
        private List<Constraint> _constraints = null;

        public void InitWhenNoAssign()
        {
            _predefinedFacilities = new List<FacilityGhost>();
            _constraints = new List<Constraint>();
        }

        public void AddNewFacility(NewFacility newFacility)
        {
            List<FacilityGhost> namedFacilities = _nameIndex.GetValueOrDefault(newFacility.name, new List<FacilityGhost>());
            
            for (int i = 0; i < newFacility.count; i++)
            {
                FacilityGhost ghost = new FacilityGhost()
                {
                    name = newFacility.name,
                    position = new Vector3(Random.Range(0, bounds.x) - 0.5f * bounds.x, 0, Random.Range(0, bounds.z) - 0.5f * bounds.z),
                    rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0),
                };
                _facilities.Add(ghost);
                namedFacilities.Add(ghost);
            }
            
            _nameIndex[newFacility.name] = namedFacilities;
        }

        public void AddPredefinedFacility(PredefinedFacility predefinedFacility)
        {
            List<FacilityGhost> namedFacilities = _nameIndex.GetValueOrDefault(predefinedFacility.name, new List<FacilityGhost>());
            
            FacilityGhost ghost = new FacilityGhost()
            {
                name = predefinedFacility.name,
                position = predefinedFacility.position,
                rotation = Quaternion.Euler(predefinedFacility.rotation),
            };
            
            _predefinedFacilities.Add(ghost);
            namedFacilities.Add(ghost);
            _nameIndex[predefinedFacility.name] = namedFacilities;
        }

        public void AddConstraint(Constraint constraint)
        {
            _constraints.Add(constraint);
        }

        public bool TryGetFacilities(string name, out IReadOnlyList<FacilityGhost> readOnlyFacilities)
        {
            bool result = _nameIndex.TryGetValue(name, out List<FacilityGhost> facilities);
            readOnlyFacilities = facilities;
            return result;
        }

        public void Assign(LevelState other)
        {
            bounds = other.bounds;
            CopyList(_facilities, other._facilities);
            _predefinedFacilities = other._predefinedFacilities;
            _constraints = other._constraints;
            foreach (string key in other._nameIndex.Keys)
            {
                List<FacilityGhost> subList = _nameIndex.GetValueOrDefault(key, new List<FacilityGhost>());
                CopyList(subList, other._nameIndex[key]);
                _nameIndex[key] = subList;
            }
        }

        public float CalculatePenalty()
        {
            float penalty = 0;

            foreach (Constraint constraint in _constraints)
            {
                penalty += constraint.CalculatePenalty(this);
            }

            return penalty;
        }

        private void CopyList(List<FacilityGhost> to, List<FacilityGhost> from)
        {
            if (from.Count < to.Count)
            {
                to.RemoveRange(from.Count, to.Count - from.Count);
            }
            else if (from.Count > to.Count)
            {
                for (int i = 0; i < from.Count - to.Count; i++)
                {
                    to.Add(new FacilityGhost());
                }
            }

            for (int i = 0; i < to.Count; i++)
            {
                to[i] = from[i];
            }
        }
    }
}