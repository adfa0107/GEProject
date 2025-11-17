using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using GLDL;
using GLDL.Constraints;

/// <summary>
/// GLDL 제약조건 검증
/// </summary>
public class GLDLValidator : MonoBehaviour
{
    public bool ValidateConstraints(List<Constraint> constraints)
    {
        if (constraints == null || !constraints.Any())
        {
            Debug.LogWarning("[Validator] No constraints to validate.");
            return true; // 제약조건이 없으면 유효한 것으로 처리
        }

        // 1. 정의된 모든 시설 이름 수집
        var definedFacilities = GetDefinedFacilities(constraints);

        // 2. 최소 시설 개수 확인
        if (definedFacilities.Count < 2)
        {
            Debug.LogWarning("[Validator] At least two facilities must be defined (e.g., entrance, exit).");
            return false;
        }

        // 3. 각 제약조건의 일관성 확인
        foreach (var constraint in constraints)
        {
            if (!IsConstraintConsistent(constraint, definedFacilities))
            {
                // IsConstraintConsistent 내부에서 구체적인 경고 메시지를 출력
                return false;
            }
        }

        Debug.Log("[Validator] All constraints are valid and consistent.");
        return true;
    }

    /// <summary>
    /// NewFacilityConstraint와 PredefinedFacilityConstraint로부터 모든 시설 이름을 수집합니다.
    /// </summary>
    private HashSet<string> GetDefinedFacilities(List<Constraint> constraints)
    {
        var facilities = new HashSet<string>();
        foreach (var constraint in constraints)
        {
            if (constraint is NewFacility newFacility)
            {
                facilities.Add(newFacility.facilityName);
            }
            else if (constraint is PredefinedFacility predefined)
            {
                facilities.Add(predefined.facilityName);
            }
        }
        return facilities;
    }

    /// <summary>
    /// 단일 제약조건이 정의된 시설 목록 내에서 일관성이 있는지 확인합니다.
    /// </summary>
    private bool IsConstraintConsistent(Constraint constraint, HashSet<string> definedFacilities)
    {
        // 관계 제약조건: facility1, facility2가 모두 정의되었는지 확인
        if (constraint is Near near)
            return CheckFacilityDefined(near.facility1, definedFacilities) && CheckFacilityDefined(near.facility2, definedFacilities);
        
        if (constraint is Far far)
            return CheckFacilityDefined(far.facility1, definedFacilities) && CheckFacilityDefined(far.facility2, definedFacilities);
        
        if (constraint is CanSee canSee)
            return CheckFacilityDefined(canSee.facility1, definedFacilities) && CheckFacilityDefined(canSee.facility2, definedFacilities);
        
        if (constraint is Alignment alignment)
            return CheckFacilityDefined(alignment.facility1, definedFacilities) && CheckFacilityDefined(alignment.facility2, definedFacilities);
        
        if (constraint is Focus focus)
            return CheckFacilityDefined(focus.facility1, definedFacilities) && CheckFacilityDefined(focus.facility2, definedFacilities);

        // 배치 제약조건: facility가 정의되었는지 확인
        if (constraint is PlaceByWall byWall)
            return CheckFacilityDefined(byWall.facility, definedFacilities);
        
        if (constraint is PlaceAroundPosition aroundPos)
            return CheckFacilityDefined(aroundPos.facility, definedFacilities);
        
        if (constraint is PlaceInRange inRange)
            return CheckFacilityDefined(inRange.facility, definedFacilities);

        // 정의 제약조건은 항상 유효
        if (constraint is NewFacility || constraint is PredefinedFacility)
            return true;

        Debug.LogWarning($"[Validator] Unknown constraint type encountered: {constraint.GetType().Name}");
        return false;
    }

    /// <summary>
    /// 시설이 정의되었는지 확인하고, 그렇지 않으면 경고를 출력하는 헬퍼 메서드
    /// </summary>
    private bool CheckFacilityDefined(string facilityName, HashSet<string> definedFacilities)
    {
        if (!definedFacilities.Contains(facilityName))
        {
            Debug.LogWarning($"[Validator] Undefined facility used in a constraint: '{facilityName}'");
            return false;
        }
        return true;
    }
}