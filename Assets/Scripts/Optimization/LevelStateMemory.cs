using System.Collections.Generic;
using Core;
using Facilities;
using GLDL;
using UnityEngine;

namespace Optimization
{
    public class LevelStateMemory
    {
        private readonly List<FacilityGhost> _ghosts = new List<FacilityGhost>();
        private Dictionary<string, List<FacilityGhost>> _nameCache;
        public Path Path { get; private set; }
        private float _totalMetric;
        
        public IReadOnlyList<FacilityGhost> Ghosts => _ghosts;
        
        public float TotalMetric => _totalMetric;

        public void Update(LevelState state)
        {
            _totalMetric = state.TotalMetric;
            _nameCache = state.NameCache;
            Path = state.Path;
            
            int myCount = _ghosts.Count;
            int otherCount = state.AllGhosts.Count;

            if (myCount > otherCount)
            {
                _ghosts.RemoveRange(otherCount, myCount - otherCount);
            }
            else if (myCount < otherCount)
            {
                for (int i = 0; i < otherCount - myCount; i++)
                {
                    _ghosts.Add(new FacilityGhost());
                }
            }

            for (int i = 0; i < otherCount; i++)
            {
                _ghosts[i].Init(state.AllGhosts[i]);
            }
        }
        
        public bool TryGetFacilities(string name, out IReadOnlyList<FacilityGhost> ghosts)
        {
            bool result = _nameCache.TryGetValue(name, out List<FacilityGhost> ghostsList);
            ghosts = ghostsList;
            return result;
        }

        public void DeleteFacility(FacilityGhost ghost)
        {
            _ghosts.Remove(ghost);
            if (_nameCache.TryGetValue(ghost.name, out List<FacilityGhost> ghostsList))
            {
                ghostsList.Remove(ghost);
            }
        }
    }
}