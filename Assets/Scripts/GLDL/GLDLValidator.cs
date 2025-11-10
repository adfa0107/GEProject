using UnityEngine;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// GLDL 제약조건 검증
/// </summary>
public class GLDLValidator : MonoBehaviour
{
    public bool ValidateConstraints(List<GLDLConstraint> constraints)
    {
        if (constraints == null || constraints.Count == 0)
        {
            Debug.LogWarning("[Validator] No constraints to validate");
            return false;
        }

        // 필수 시설 확인
        if (!HasRequiredFacilities(constraints))
        {
            Debug.LogWarning("[Validator] Missing required facilities (entrance/exit)");
            return false;
        }

        // 제약조건 일관성 확인
        if (!HasConsistentConstraints(constraints))
        {
            Debug.LogWarning("[Validator] Inconsistent constraints detected");
            return false;
        }

        return true;
    }

    private bool HasRequiredFacilities(List<GLDLConstraint> constraints)
    {
        var facilities = new HashSet<string>();

        foreach (var constraint in constraints)
        {
            if (constraint.type == ConstraintType.Definition)
            {
                facilities.Add(constraint.facilityType);
            }
        }

        // 최소 2개 이상의 시설 필요 (entrance, exit)
        return facilities.Count >= 2;
    }

    private bool HasConsistentConstraints(List<GLDLConstraint> constraints)
    {
        var definedFacilities = new HashSet<string>();

        // 정의된 시설 수집
        foreach (var constraint in constraints)
        {
            if (constraint.type == ConstraintType.Definition)
            {
                definedFacilities.Add(constraint.facilityType);
            }
        }

        // Relationship 제약 검증
        foreach (var constraint in constraints)
        {
            if (constraint.type == ConstraintType.Near ||
                constraint.type == ConstraintType.Far ||
                constraint.type == ConstraintType.CanSee)
            {
                if (!string.IsNullOrEmpty(constraint.facility1) && !definedFacilities.Contains(constraint.facility1))
                {
                    Debug.LogWarning($"[Validator] Undefined facility: {constraint.facility1}");
                    return false;
                }

                if (!string.IsNullOrEmpty(constraint.facility2) && !definedFacilities.Contains(constraint.facility2))
                {
                    Debug.LogWarning($"[Validator] Undefined facility: {constraint.facility2}");
                    return false;
                }
            }
        }

        return true;
    }
}
