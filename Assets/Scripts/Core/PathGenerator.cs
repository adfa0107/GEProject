using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using GLDL;             // Constraint 클래스 참조용
using GLDL.Constraints;
using Optimization; // OnPath 클래스 참조용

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
    public HashSet<Vector2Int> GeneratePath(Bounds levelBounds)
    {
        pathTiles = new HashSet<Vector2Int>();

        float offsetX = Random.Range(0f, 9999f);
        float offsetZ = Random.Range(0f, 9999f);

        int minX = Mathf.FloorToInt(-levelBounds.min.x);
        int maxX = Mathf.CeilToInt(levelBounds.max.x);
        int minZ = Mathf.FloorToInt(-levelBounds.min.z);
        int maxZ = Mathf.CeilToInt(levelBounds.max.z);

        for (int x = minX; x < maxX; x++)
        {
            for (int z = minZ; z < maxZ; z++)
            {
                float noiseValue = Mathf.PerlinNoise(
                    (x + offsetX) * noiseScale,
                    (z + offsetZ) * noiseScale
                );

                if (noiseValue < pathThreshold)
                {
                    pathTiles.Add(new Vector2Int(x, z));
                }
            }
        }
        Debug.Log($"[PathGenerator] Generated {pathTiles.Count} path tiles.");
        return pathTiles;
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
