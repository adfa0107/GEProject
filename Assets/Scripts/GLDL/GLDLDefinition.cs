using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// 레벨의 시설 정의 저장
/// </summary>
[System.Serializable]
public class FacilityDefinition
{
    public string name;
    public int count;
    public List<string> tags = new List<string>();
    public Vector3 dimensions;
    public bool isPredefined;
    public Vector3 predefinedPosition;
    public Vector3 predefinedRotation;
}

[System.Serializable]
public class LevelState
{
    public List<FacilityInstance> facilities = new List<FacilityInstance>();
    public Vector3 levelBounds;
    public float totalMetric;
    public float spatialPenalty;
    public float clusterDegree;
    public float sparsityMetric;

    public LevelState Clone()
    {
        LevelState clone = new LevelState
        {
            levelBounds = this.levelBounds,
            totalMetric = this.totalMetric,
            spatialPenalty = this.spatialPenalty,
            clusterDegree = this.clusterDegree,
            sparsityMetric = this.sparsityMetric
        };

        foreach (var facility in facilities)
        {
            clone.facilities.Add(facility.Clone());
        }

        return clone;
    }
}

[System.Serializable]
public class FacilityInstance
{
    public int id;
    public string facilityType;
    public Vector3 position;
    public Quaternion rotation;
    public Vector3 dimensions;
    public List<string> tags = new List<string>();

    public FacilityInstance Clone()
    {
        return new FacilityInstance
        {
            id = this.id,
            facilityType = this.facilityType,
            position = this.position,
            rotation = this.rotation,
            dimensions = this.dimensions,
            tags = new List<string>(this.tags)
        };
    }
}
