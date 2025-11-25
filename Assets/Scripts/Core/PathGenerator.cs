using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using GLDL;             // Constraint 클래스 참조용
using GLDL.Constraints; // OnPath 클래스 참조용

public class PathGenerator : MonoBehaviour
{
    [Tooltip("노이즈 스케일. 값이 작을수록 부드럽고 큰 길 생성")]
    public float noiseScale = 0.1f;
    [Tooltip("이 값보다 노이즈가 높으면 길로 판단")]
    [Range(0f, 1f)]
    public float pathThreshold = 0.5f;

    // 길의 좌표를 저장할 Set (외부 접근을 위해 public 프로퍼티로 변경 권장, 여기선 private 유지하되 반환)
    private HashSet<Vector2Int> pathTiles;

    /// <summary>
    /// Perlin Noise를 이용해 길 데이터를 생성하고 반환
    /// </summary>
    public HashSet<Vector2Int> GeneratePath(Vector3 levelBounds)
    {
        pathTiles = new HashSet<Vector2Int>();

        float offsetX = Random.Range(0f, 9999f);
        float offsetZ = Random.Range(0f, 9999f);

        int minX = Mathf.FloorToInt(-levelBounds.x / 2);
        int maxX = Mathf.CeilToInt(levelBounds.x / 2);
        int minZ = Mathf.FloorToInt(-levelBounds.z / 2);
        int maxZ = Mathf.CeilToInt(levelBounds.z / 2);

        for (int x = minX; x < maxX; x++)
        {
            for (int z = minZ; z < maxZ; z++)
            {
                float noiseValue = Mathf.PerlinNoise(
                    (x + offsetX) * noiseScale,
                    (z + offsetZ) * noiseScale
                );

                if (noiseValue > pathThreshold)
                {
                    pathTiles.Add(new Vector2Int(x, z));
                }
            }
        }
        Debug.Log($"[PathGenerator] Generated {pathTiles.Count} path tiles.");
        return pathTiles;
    }

    /// <summary>
    /// 'OnPath' 제약조건이 있는 시설(예: tree)들을 길 위에서 제거함
    /// </summary>
    public void RemoveFacilitiesOnPath(LevelState state, List<Constraint> constraints)
    {
        if (state == null || pathTiles == null) return;

        // 1. OnPath 제약조건이 적용될 시설 이름들을 수집합니다.
        HashSet<string> targetFacilityNames = new HashSet<string>();
        foreach (var c in constraints)
        {
            if (c is OnPath onPathConstraint && !string.IsNullOrEmpty(onPathConstraint.facilityName))
            {
                targetFacilityNames.Add(onPathConstraint.facilityName);
            }
        }

        if (targetFacilityNames.Count == 0)
        {
            // 제약조건이 없으면 아무것도 하지 않고 종료합니다.
            return;
        }

        Debug.Log($"[PathGenerator] Applying 'OnPath' constraints for: {string.Join(", ", targetFacilityNames)}");

        int beforeCount = state.Facilities.Count;

        // 2. 유지할 시설들만 필터링하여 새로운 리스트를 생성합니다.
        var facilitiesToKeep = state.Facilities
            .Where(fac =>
                // 이 시설이 제약 대상이 아니거나,
                !targetFacilityNames.Contains(fac.facilityType) ||
                // 또는 제약 대상이지만 길 위에 있지 않은 경우에만 '유지'합니다.
                !pathTiles.Contains(new Vector2Int(Mathf.RoundToInt(fac.position.x), Mathf.RoundToInt(fac.position.z)))
            )
            .ToList(); // 새로운 리스트로 만듭니다.

        // 3. LevelState의 ReplaceAllFacilities 메서드를 호출하여 전체 시설 목록을 갱신합니다.
        state.ReplaceAllFacilities(facilitiesToKeep);

        int afterCount = state.Facilities.Count;
        int removedCount = beforeCount - afterCount;

        if (removedCount > 0)
        {
            Debug.Log($"[PathGenerator] Removed {removedCount} facilities on the path.");
        }
    }

    void OnDrawGizmos()
    {
        if (pathTiles == null) return;

        Gizmos.color = new Color(1, 0.92f, 0.016f, 0.5f); // Yellow semi-transparent
        foreach (var tile in pathTiles)
        {
            Gizmos.DrawCube(new Vector3(tile.x, 0, tile.y), Vector3.one * 0.9f);
        }
    }
}
