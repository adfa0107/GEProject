using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 시설 프리팹 데이터베이스
/// </summary>
[CreateAssetMenu(fileName = "FacilityDatabase", menuName = "Game/Facility Database")]
public class FacilityDatabase : ScriptableObject
{
    [System.Serializable]
    public class FacilityPrefabEntry
    {
        public string facilityType;
        public HashSet<string> tags = new HashSet<string>();
        public GameObject prefab;
    }

    [SerializeField] private List<FacilityPrefabEntry> facilityPrefabs = new List<FacilityPrefabEntry>();

    public GameObject GetPrefabByType(string facilityType, HashSet<string> tags)
    {
        // 정확히 일치하는 타입과 태그 찾기
        foreach (var entry in facilityPrefabs)
        {
            if (entry.facilityType == facilityType)
            {
                // 태그가 포함되어 있으면 반환
                bool tagsMatch = true;
                if (tags != null)
                {
                    foreach (var tag in entry.tags)
                    {
                        if (!tags.Contains(tag))
                        {
                            tagsMatch = false;
                            break;
                        }
                    }
                }
                

                if (tagsMatch && entry.prefab != null)
                {
                    return entry.prefab;
                }
            }
        }

        // 타입만 일치하는 것 찾기
        foreach (var entry in facilityPrefabs)
        {
            if (entry.facilityType == facilityType && entry.prefab != null)
            {
                return entry.prefab;
            }
        }

        return null;
    }

    public void AddFacility(string facilityType, HashSet<string> tags, GameObject prefab)
    {
        var entry = new FacilityPrefabEntry
        {
            facilityType = facilityType,
            tags = tags,
            prefab = prefab
        };

        facilityPrefabs.Add(entry);
    }

    public List<string> GetAllFacilityTypes()
    {
        List<string> types = new List<string>();
        foreach (var entry in facilityPrefabs)
        {
            if (!types.Contains(entry.facilityType))
                types.Add(entry.facilityType);
        }
        return types;
    }
}
