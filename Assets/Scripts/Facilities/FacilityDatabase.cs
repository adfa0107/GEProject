using System.Collections.Generic;
using UnityEngine;

namespace Facilities
{
    /// <summary>
    /// 시설 프리팹 데이터베이스
    /// </summary>
    [CreateAssetMenu(fileName = "FacilityDatabase", menuName = "Game/Facility Database")]
    public class FacilityDatabase : ScriptableObject
    {
        [System.Serializable]
        public class FacilityPrefabEntry
        {
            public string name;
            public HashSet<string> tags = new HashSet<string>();
            public GameObject prefab;
        }

        [SerializeField] private List<FacilityPrefabEntry> facilityPrefabs = new List<FacilityPrefabEntry>();

        public GameObject GetPrefabByType(string facilityType, HashSet<string> tags)
        {
            // 정확히 일치하는 타입과 태그 찾기
            foreach (var entry in facilityPrefabs)
            {
                if (entry.name == facilityType)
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
                

                    if (tagsMatch && entry.prefab)
                    {
                        return entry.prefab;
                    }
                }
            }

            // 타입만 일치하는 것 찾기
            foreach (var entry in facilityPrefabs)
            {
                if (entry.name == facilityType && entry.prefab != null)
                {
                    return entry.prefab;
                }
            }

            return null;
        }
    }
}
