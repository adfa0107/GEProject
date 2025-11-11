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
public class LevelStateLegacy
{
    public IReadOnlyList<FacilityInstance> Facilities => _facilityList;
    public IDictionary<string, List<FacilityInstance>> FacilityDict => _facilityDict;
    private List<FacilityInstance> _facilityList = new List<FacilityInstance>();
    private Dictionary<string, List<FacilityInstance>> _facilityDict = new Dictionary<string, List<FacilityInstance>>();
    public Vector3 levelBounds;
    public float totalMetric;
    public float spatialPenalty;
    public float clusterDegree;
    public float sparsityMetric;

    public void AddFacility(FacilityInstance facility)
    {
        _facilityList.Add(facility);
        if (!_facilityDict.TryGetValue(facility.facilityType, out List<FacilityInstance> facilities))
        {
            facilities = new List<FacilityInstance>();
        }
        facilities.Add(facility);
    }

    public void DeleteFacility(FacilityInstance facility)
    {
        _facilityList.Remove(facility);
        _facilityDict[facility.facilityType].Remove(facility);
    }

    public int GetFacilityCount()
    {
        return _facilityList.Count;
    }

    public void Assign(LevelStateLegacy other)
    {
        levelBounds = other.levelBounds;
        totalMetric = other.totalMetric;
        spatialPenalty = other.spatialPenalty;
        clusterDegree = other.clusterDegree;
        sparsityMetric = other.sparsityMetric;
        
        AssignFacilitiesList(other._facilityList, _facilityList);

        foreach (string key in other._facilityDict.Keys)
        {
            if (!_facilityDict.TryGetValue(key, out List<FacilityInstance> facilities))
            {
                facilities = new List<FacilityInstance>();
            }
            
            AssignFacilitiesList(other._facilityDict[key], facilities);
        }
    }

    private void AssignFacilitiesList(List<FacilityInstance> self, List<FacilityInstance> other)
    {
        int myFacilityCount = self.Count;
        int otherFacilityCount = other.Count;
        
        if (otherFacilityCount > myFacilityCount)
        {
            other.RemoveRange(myFacilityCount, otherFacilityCount - myFacilityCount);
        }
        else if (otherFacilityCount < myFacilityCount)
        {
            for (int i = 0; i < myFacilityCount - otherFacilityCount; i++)
            {
                other.Add(new FacilityInstance());
            }
        }

        for (int i = 0; i < myFacilityCount; i++)
        {
            other[i].Assign(self[i]);
        }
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

    public void Assign(FacilityInstance other)
    {
        id = other.id;
        facilityType = other.facilityType;
        position = other.position;
        rotation = other.rotation;
        dimensions = other.dimensions;
        tags = other.tags;
    }
}
