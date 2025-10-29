using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// 제약조건 평가 및 페널티 계산
/// </summary>
public class ConstraintEvaluator : MonoBehaviour
{
    public float EvaluateSpatialPenalty(LevelState state, List<GLDLConstraint> constraints,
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
            switch (constraint.type)
            {
                case ConstraintType.Near:
                    totalPenalty += CalculateNearPenalty(state, constraint) * weightNear;
                    break;

                case ConstraintType.Far:
                    totalPenalty += CalculateFarPenalty(state, constraint) * weightFar;
                    break;

                case ConstraintType.CanSee:
                    totalPenalty += CalculateCanSeePenalty(state, constraint) * weightCanSee;
                    break;

                case ConstraintType.PlaceByWall:
                    totalPenalty += CalculatePlaceByWallPenalty(state, constraint) * weightByWall;
                    break;
            }
        }

        return totalPenalty;
    }

    private float CalculateOverlapPenalty(LevelState state)
    {
        float penalty = 0f;

        for (int i = 0; i < state.facilities.Count; i++)
        {
            for (int j = i + 1; j < state.facilities.Count; j++)
            {
                FacilityInstance f1 = state.facilities[i];
                FacilityInstance f2 = state.facilities[j];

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

    private float CalculateOverlapVolume(Bounds b1, Bounds b2)
    {
        float xOverlap = Mathf.Max(0, Mathf.Min(b1.max.x, b2.max.x) - Mathf.Max(b1.min.x, b2.min.x));
        float yOverlap = Mathf.Max(0, Mathf.Min(b1.max.y, b2.max.y) - Mathf.Max(b1.min.y, b2.min.y));
        float zOverlap = Mathf.Max(0, Mathf.Min(b1.max.z, b2.max.z) - Mathf.Max(b1.min.z, b2.min.z));

        return xOverlap * yOverlap * zOverlap;
    }

    private float CalculateBoundsPenalty(LevelState state)
    {
        float penalty = 0f;
        Vector3 bounds = state.levelBounds;

        foreach (var facility in state.facilities)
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

    private float CalculateNearPenalty(LevelState state, GLDLConstraint constraint)
    {
        List<FacilityInstance> facilities1 = GetFacilitiesByName(state, constraint.facility1);
        List<FacilityInstance> facilities2 = GetFacilitiesByName(state, constraint.facility2);

        if (facilities1.Count == 0 || facilities2.Count == 0)
            return 0f;

        float penalty = 0f;
        float targetDistance = constraint.distance;

        foreach (var f1 in facilities1)
        {
            float minDistance = float.MaxValue;

            foreach (var f2 in facilities2)
            {
                float dist = Vector3.Distance(f1.position, f2.position);
                minDistance = Mathf.Min(minDistance, dist);
            }

            if (minDistance > targetDistance)
            {
                penalty += (minDistance - targetDistance);
            }
        }

        return penalty;
    }

    private float CalculateFarPenalty(LevelState state, GLDLConstraint constraint)
    {
        List<FacilityInstance> facilities1 = GetFacilitiesByName(state, constraint.facility1);
        List<FacilityInstance> facilities2 = GetFacilitiesByName(state, constraint.facility2);

        if (facilities1.Count == 0 || facilities2.Count == 0)
            return 0f;

        float penalty = 0f;
        float targetDistance = constraint.distance;

        foreach (var f1 in facilities1)
        {
            foreach (var f2 in facilities2)
            {
                float dist = Vector3.Distance(f1.position, f2.position);

                if (dist < targetDistance)
                {
                    penalty += (targetDistance - dist);
                }
            }
        }

        return penalty;
    }

    private float CalculateCanSeePenalty(LevelState state, GLDLConstraint constraint)
    {
        List<FacilityInstance> facilities1 = GetFacilitiesByName(state, constraint.facility1);
        List<FacilityInstance> facilities2 = GetFacilitiesByName(state, constraint.facility2);

        float penalty = 0f;

        foreach (var f1 in facilities1)
        {
            foreach (var f2 in facilities2)
            {
                Vector3 direction = f2.position - f1.position;

                if (Physics.Raycast(f1.position, direction.normalized, direction.magnitude))
                {
                    penalty += 1f;
                }
            }
        }

        return penalty;
    }

    private float CalculatePlaceByWallPenalty(LevelState state, GLDLConstraint constraint)
    {
        List<FacilityInstance> facilities = GetFacilitiesByName(state, constraint.facility1);

        float penalty = 0f;
        Vector3 bounds = state.levelBounds;
        float wallThreshold = 2f;

        foreach (var facility in facilities)
        {
            float distToWall = Mathf.Min(
                Mathf.Abs(facility.position.x - bounds.x / 2),
                Mathf.Abs(facility.position.x + bounds.x / 2),
                Mathf.Abs(facility.position.z - bounds.z / 2),
                Mathf.Abs(facility.position.z + bounds.z / 2)
            );

            if (distToWall > wallThreshold)
            {
                penalty += (distToWall - wallThreshold);
            }
        }

        return penalty;
    }

    private List<FacilityInstance> GetFacilitiesByName(LevelState state, string facilityName)
    {
        return state.facilities.Where(f => f.facilityType == facilityName).ToList();
    }
}
