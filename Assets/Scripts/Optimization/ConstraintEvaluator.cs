using System.Collections.Generic;
using System.Linq;
using GLDL;
using GLDL.Constraints;
using UnityEngine;

namespace Optimization
{
    /// <summary>
    /// 제약조건 평가 및 페널티 계산
    /// </summary>
    public static class ConstraintEvaluator
    {
        public static float EvaluateSpatialPenalty(LevelStateLegacy state, List<Constraint> constraints,
            float weightOverlap, float weightBounds, float weightNear, float weightFar,
            float weightCanSee, float weightByWall)
        {
            float totalPenalty = 0f;

            // Overlap 벌점
            totalPenalty += CalculateOverlapPenalty(state) * weightOverlap;

            // Bounds 벌점
            totalPenalty += CalculateBoundsPenalty(state) * weightBounds;

            // 제약조건 위반 벌점
            foreach (var constraint in constraints)
            {
                // 각 제약조건 객체가 자신의 페널티를 계산하도록 위임
                //totalPenalty += constraint.CalculatePenalty(state) * GetWeightForConstraint(constraint, weightNear, weightFar, weightCanSee, weightByWall);
            }

            return totalPenalty;
        }

        private static float GetWeightForConstraint(Constraint constraint, float weightNear, float weightFar, float weightCanSee, float weightByWall)
        {
            if (constraint is Near) return weightNear;
            if (constraint is Far) return weightFar;
            if (constraint is CanSee) return weightCanSee;
            if (constraint is PlaceByWall) return weightByWall;
            return 0; // 다른 제약조건들은 현재 페널티 가중치가 없음
        }

        private static float CalculateOverlapPenalty(LevelStateLegacy state)
        {
            float penalty = 0f;

            for (int i = 0; i < state.Facilities.Count; i++)
            {
                for (int j = i + 1; j < state.Facilities.Count; j++)
                {
                    FacilityInstance f1 = state.Facilities[i];
                    FacilityInstance f2 = state.Facilities[j];

                    Bounds b1 = new Bounds(f1.position, f1.dimensions);
                    Bounds b2 = new Bounds(f2.position, f2.dimensions);

                    if (b1.Intersects(b2))
                    {
                        float overlapVolume = CalculateOverlapVolume(b1, b2);
                        penalty += overlapVolume;
                    }
                }
            }

            return penalty;
        }

        private static float CalculateOverlapVolume(Bounds b1, Bounds b2)
        {
            float xOverlap = Mathf.Max(0, Mathf.Min(b1.max.x, b2.max.x) - Mathf.Max(b1.min.x, b2.min.x));
            float yOverlap = Mathf.Max(0, Mathf.Min(b1.max.y, b2.max.y) - Mathf.Max(b1.min.y, b2.min.y));
            float zOverlap = Mathf.Max(0, Mathf.Min(b1.max.z, b2.max.z) - Mathf.Max(b1.min.z, b2.min.z));

            return xOverlap * yOverlap * zOverlap;
        }

        private static float CalculateBoundsPenalty(LevelStateLegacy state)
        {
            float penalty = 0f;
            Vector3 bounds = state.levelBounds;

            foreach (var facility in state.Facilities)
            {
                Bounds facilityBounds = new Bounds(facility.position, facility.dimensions);

                if (facilityBounds.min.x < -bounds.x / 2)
                    penalty += Mathf.Abs(facilityBounds.min.x + bounds.x / 2);
                if (facilityBounds.max.x > bounds.x / 2)
                    penalty += facilityBounds.max.x - bounds.x / 2;

                if (facilityBounds.min.z < -bounds.z / 2)
                    penalty += Mathf.Abs(facilityBounds.min.z + bounds.z / 2);
                if (facilityBounds.max.z > bounds.z / 2)
                    penalty += facilityBounds.max.z - bounds.z / 2;
            }

            return penalty;
        }
    }
}