//#define LOG_GET_DISTANCE_TO_NEAREST_GHOSTS
//#define LOG_ASSIGN_OTHER

using System.Collections.Generic;
using GLDL.Constraints;
using UnityEngine;

namespace Facilities
{
    public class FacilityGhostManager
    {
        //모든 고스트 조회용
        private readonly List<FacilityGhost> _allGhosts = new List<FacilityGhost>();
        
        //NewFacility 조회용
        private readonly List<FacilityGhost> _newGhosts = new List<FacilityGhost>();
        
        private readonly List<FacilityGhost> _predefinedGhosts = new List<FacilityGhost>();
        
        //이름 기반 검색 캐시
        private readonly Dictionary<string, List<FacilityGhost>> _nameCache = new Dictionary<string, List<FacilityGhost>>();
        
        //그리드 기반 검색 캐시
        private List<FacilityGhost>[] _gridCache;
        
        private Bounds _bounds;
        private float _resolution;
        private int _cellXCount;
        private int _cellZCount;
        
        public IReadOnlyList<FacilityGhost> AllGhosts => _allGhosts;
        public IReadOnlyList<FacilityGhost> NewGhosts => _newGhosts;
        
        public int CellX => _cellXCount;
        public int CellZ => _cellZCount;
        
        // ==========================================
        // 초기화
        // ==========================================

        public void Init(Bounds bounds, float resolution)
        {
            _bounds = bounds;
            _resolution = resolution;
            
            _cellXCount = Mathf.CeilToInt(bounds.size.x / resolution);
            _cellZCount = Mathf.CeilToInt(bounds.size.z / resolution);
            
            int totalCells = _cellXCount * _cellZCount;
            
            _gridCache = new List<FacilityGhost>[totalCells];
            for (int i = 0; i < totalCells; i++) _gridCache[i] = new List<FacilityGhost>(4);
        }
        
        // ==========================================
        // 추가
        // ==========================================

        public void AddPredefinedGhost(PredefinedFacility predefinedFacility)
        {
            FacilityGhost ghost = new FacilityGhost()
            {
                name = predefinedFacility.name,
                Position = predefinedFacility.position,
                rotation = Quaternion.Euler(predefinedFacility.rotation),
            };
            _allGhosts.Add(ghost);
            _predefinedGhosts.Add(ghost);
            AddToNameCache(ghost);
            AddToGridCache(ghost);
        }

        public void AddNewGhost(NewFacility newFacility)
        {
            for (int i = 0; i < newFacility.count; i++)
            {
                float x = Random.Range(_bounds.min.x, _bounds.max.x);
                float z = Random.Range(_bounds.min.z, _bounds.max.z);
                float rotation = Random.Range(0, 360);
                
                FacilityGhost ghost = new FacilityGhost()
                {
                    name = newFacility.name,
                    Position = new Vector3(x, 0, z),
                    rotation = Quaternion.Euler(0, rotation, 0),
                };
                
                _allGhosts.Add(ghost);
                _newGhosts.Add(ghost);
                AddToNameCache(ghost);
                AddToGridCache(ghost);
            }
        }
        
        // ==========================================
        // 위치 갱신
        // ==========================================

        public void UpdatePosition(FacilityGhost ghost, Vector3 position)
        {
            position = ClampToBounds(position);
            int oldGridIndex = ghost.gridIndex;
            int newGirdIndex = GetGridIndex(position);

            if (oldGridIndex != newGirdIndex)
            {
                _gridCache[oldGridIndex].Remove(ghost);
                _gridCache[newGirdIndex].Add(ghost);
                
                ghost.gridIndex = newGirdIndex;
            }
            
            ghost.Position = position;
        }
        
        // ==========================================
        // 조회
        // ==========================================

        public bool TryGetGhostsByName(string name, out IReadOnlyList<FacilityGhost> ghosts)
        {
            bool result = _nameCache.TryGetValue(name, out List<FacilityGhost> ghostList);
            ghosts = ghostList;
            return result;
        }

        public float GetDistanceToNearestGhost(int centerX, int centerZ)
        {
#if LOG_GET_DISTANCE_TO_NEAREST_GHOSTS
            Debug.Log($"[GetDistanceToNearestGhost] Start {centerX}, {centerZ}");
#endif
            Vector3 gridPosition = GetGridPosition(centerX, centerZ);
            
            float minSqrDistance = float.MaxValue;
            int maxRadius = Mathf.Max(centerX, _cellXCount - centerX, centerZ, _cellZCount - centerZ);

            void CheckCell(int x, int z)
            {
                foreach (FacilityGhost ghost in _gridCache[x + z * _cellXCount])
                {
                    float sqrDistance = (ghost.Position - gridPosition).sqrMagnitude;
                    if (sqrDistance < minSqrDistance)
                    {
                        minSqrDistance = sqrDistance;
                    }
                }
            }
#if LOG_GET_DISTANCE_TO_NEAREST_GHOSTS
            Debug.Log($"[GetDistanceToNearestGhost] r = 0 Check ({centerX}, {centerZ})");
#endif
            CheckCell(centerX, centerZ);
            
            float distance = Mathf.Sqrt(minSqrDistance);
            
#if LOG_GET_DISTANCE_TO_NEAREST_GHOSTS
            Debug.Log($"[GetDistanceToNearestGhost] r = 0 Result: {(minSqrDistance < float.MaxValue && distance <= 0.5f * _resolution ? distance : false):.2F}");
#endif
            
            if (minSqrDistance < float.MaxValue && distance <= 0.5f * _resolution)
                return distance;

            for (int r = 1; r < maxRadius + 1; r++)
            {
                int minX = Mathf.Max(0, centerX - r);
                int maxX = Mathf.Min(_cellXCount - 1, centerX + r);
                int minZ = Mathf.Max(0, centerZ - r);
                int maxZ = Mathf.Min(_cellZCount - 1, centerZ + r);

                if (minX == centerX - r)
                    for (int z = minZ + 1; z < maxZ; z++)
                    {
#if LOG_GET_DISTANCE_TO_NEAREST_GHOSTS
                        Debug.Log($"[GetDistanceToNearestGhost] r = {r} Check ({minX}, {z})");
#endif
                        CheckCell(minX, z);
                    }
                
                if (maxX == centerX + r)
                    for (int z = minZ + 1; z < maxZ; z++)
                    {
#if LOG_GET_DISTANCE_TO_NEAREST_GHOSTS
                        Debug.Log($"[GetDistanceToNearestGhost] r = {r} Check ({maxX}, {z})");
#endif
                        CheckCell(maxX, z);
                    }
                
                if (minZ == centerZ - r)
                    for (int x = minX + 1; x < maxX; x++)
                    {
#if LOG_GET_DISTANCE_TO_NEAREST_GHOSTS
                        Debug.Log($"[GetDistanceToNearestGhost] r = {r} Check ({x}, {minZ})");
#endif
                        CheckCell(x, minZ);
                    }
                
                if (maxZ == centerZ + r)
                    for (int x = minX + 1; x < maxX; x++)
                    {
#if LOG_GET_DISTANCE_TO_NEAREST_GHOSTS
                        Debug.Log($"[GetDistanceToNearestGhost] r = {r} Check ({x}, {maxZ})");
#endif
                        CheckCell(x, maxZ);
                    }

                if (minX == centerX - r || minZ == centerZ - r)
                {
#if LOG_GET_DISTANCE_TO_NEAREST_GHOSTS
                    Debug.Log($"[GetDistanceToNearestGhost] r = {r} Check ({minX}, {minZ})");
#endif
                    CheckCell(minX, minZ);
                }

                if (minX == centerX - r || maxZ == centerZ + r)
                {
#if LOG_GET_DISTANCE_TO_NEAREST_GHOSTS
                    Debug.Log($"[GetDistanceToNearestGhost] r = {r} Check ({minX}, {maxZ})");
#endif
                    CheckCell(minX, maxZ);
                }

                if (maxX == centerX + r || maxZ == centerZ + r)
                {
#if LOG_GET_DISTANCE_TO_NEAREST_GHOSTS
                    Debug.Log($"[GetDistanceToNearestGhost] r = {r} Check ({maxX}, {maxZ})");
#endif
                    CheckCell(maxX, maxZ);
                }

                if (maxX == centerX + r || minZ == centerZ - r)
                {
#if LOG_GET_DISTANCE_TO_NEAREST_GHOSTS
                    Debug.Log($"[GetDistanceToNearestGhost] r = {r} Check ({maxX}, {minZ})");
#endif
                    CheckCell(maxX, minZ);
                }
                
                distance = Mathf.Sqrt(minSqrDistance);
                
#if LOG_GET_DISTANCE_TO_NEAREST_GHOSTS
                Debug.Log($"[GetDistanceToNearestGhost] r = {r} Result: {(minSqrDistance < float.MaxValue ? distance : false):.2F}, Valid: {distance < r * _resolution}");
#endif
                if (minSqrDistance < float.MaxValue && distance < r * _resolution)
                { 
                    return distance;
                }
            }

            return 0f;
        }
        
        // ==========================================
        // 캐시 추가
        // ==========================================

        private void AddToNameCache(FacilityGhost ghost)
        {
            if (!_nameCache.TryGetValue(ghost.name, out List<FacilityGhost> ghosts))
            {
                ghosts = new List<FacilityGhost>();
                _nameCache.Add(ghost.name, ghosts);
            }
            ghosts.Add(ghost);
        }
        
        private void AddToGridCache(FacilityGhost ghost)
        {
            int index = GetGridIndex(ghost.Position);
            ghost.gridIndex = index;
            _gridCache[index].Add(ghost);
        }

        // ==========================================
        // 내부 헬퍼
        // ==========================================
        
        private int GetGridIndex(Vector3 position)
        {
            float localX = position.x - _bounds.min.x;
            float localZ = position.z - _bounds.min.z;
            
            int x = Mathf.Clamp(Mathf.RoundToInt(localX / _resolution), 0, _cellXCount - 1);
            int z = Mathf.Clamp(Mathf.RoundToInt(localZ / _resolution), 0, _cellZCount - 1);

            return x + z * _cellXCount;
        }

        public Vector3 GetGridPosition(int x, int z)
        {
            return new Vector3(x * _resolution + _bounds.min.x, 0, z * _resolution + _bounds.min.z);
        }
        
        private Vector3 ClampToBounds(Vector3 position)
        {
            return new Vector3(
                Mathf.Clamp(position.x, _bounds.min.x, _bounds.max.x),
                position.y,
                Mathf.Clamp(position.z, _bounds.min.z, _bounds.max.z)
            );
        }
    }
}