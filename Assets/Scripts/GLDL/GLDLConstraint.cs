using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// GLDL (Game Level Description Language) 제약조건 정의
/// </summary>
[System.Serializable]
public class GLDLConstraint
{
    public ConstraintType type;
    
    // Definition 관련 필드
    public string facilityType;
    public int facilityCount;
    public List<string> tags = new List<string>();
    public Vector3 dimensions = Vector3.one;
    public bool isPredefined = false;
    public Vector3 predefinedPosition = Vector3.zero;
    public Vector3 predefinedRotation = Vector3.zero;
    
    // Relationship 관련 필드
    public string facility1;
    public string facility2;
    public float distance = 5f;
    public Vector3 targetPosition = Vector3.zero;
    public string axis = "x";
    
    // Basic Constraint 관련 필드
    public float radius = 5f;
    public Vector3 minPosition = Vector3.zero;
    public Vector3 maxPosition = Vector3.zero;
}

/// <summary>
/// 제약조건 타입 열거형
/// </summary>
public enum ConstraintType
{
    Definition,           // 시설 정의
    Near,                // 가까이
    Far,                 // 멀리
    PlaceByWall,         // 벽 근처
    CanSee,              // 시야 확보
    Alignment,           // 정렬
    Focus,               // 초점
    PlaceAroundPosition, // 위치 주변
    PlaceInRange         // 범위 내 배치
}
