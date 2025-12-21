using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Serialization;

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
            [FormerlySerializedAs("facilityType")] public string name;
            public List<string> tags = new List<string>();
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
                    bool tagsMatch = tags != null;
                    if (tagsMatch)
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
                

                    if (tagsMatch && entry.prefab is not null)
                    {
                        return entry.prefab;
                    }
                }
            }

            // 타입만 일치하는 것 찾기
            foreach (var entry in facilityPrefabs)
            {
                if (entry.name == facilityType && entry.prefab is not null)
                {
                    return entry.prefab;
                }
            }

            return null;
        }

        public string GetFacilityPrompt()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append($"- Use facility name only ");
            HashSet<string> names = new HashSet<string>();
            foreach (var entry in facilityPrefabs)
            {
                if (!names.Contains(entry.name))
                {
                    stringBuilder.Append($"{entry.name}, ");
                    names.Add(entry.name);
                }
            }
            
            stringBuilder.Remove(stringBuilder.Length - 2, 2);
            
            return stringBuilder.ToString();
        }
    }
}
