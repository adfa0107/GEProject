using System.Collections.Generic;
using Facilities;

namespace Optimization
{
    public class LevelStateMemory
    {
        private readonly List<FacilityGhost> _ghosts = new List<FacilityGhost>();
        private float _totalMetric;
        
        public IReadOnlyList<FacilityGhost> Ghosts => _ghosts;
        
        public float TotalMetric => _totalMetric;

        public void Update(LevelState state)
        {
            _totalMetric = state.TotalMetric;
            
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
    }
}