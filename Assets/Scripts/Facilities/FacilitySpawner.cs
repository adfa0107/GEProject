using System.Collections.Generic;
using Optimization;
using Unity.AI.Navigation;
using UnityEngine;

namespace Facilities
{
    /// <summary>
    /// 최적화된 레벨을 Unity 씬에 배치
    /// </summary>
    public class FacilitySpawner : MonoBehaviour
    {
        [Header("Prefab Database")]
        [SerializeField] private FacilityDatabase facilityDatabase;
        [SerializeField] private GameObject basicCube;

        [Header("Spawn Settings")]
        [SerializeField] private Transform levelParent;
        [SerializeField] private bool useObjectPooling = false;

        [Header("Lighting")]
        [SerializeField] private Light sceneLight;
        [SerializeField] private bool autoSetupLighting = true;

        private readonly List<GameObject> _spawnedObjects = new List<GameObject>();
    
        private void Awake()
        {
            if (levelParent == null)
            {
                GameObject levelContainer = new GameObject("Level");
                levelParent = levelContainer.transform;
            }
        }
        
        public void SpawnFacilities(LevelStateMemory levelState)
        {
            ClearLevel();

            Debug.Log($"[Spawner] Spawning {levelState.Ghosts.Count} facilities...");

            foreach (var facility in levelState.Ghosts)
            {
                // 1. Database에서 직접 찾기
                GameObject prefab = null;
                if (facilityDatabase is not null)
                {
                    prefab = facilityDatabase.GetPrefabByType(facility.name, facility.tags);
                }

                // 2. 찾지 못했으면 태그 기반으로 찾기
                if (prefab is null && facility.tags is not null)
                {
                    if (facility.tags.Contains("enemy"))
                        prefab = facilityDatabase?.GetPrefabByType("enemy", facility.tags);
                    else if (facility.tags.Contains("item"))
                        prefab = facilityDatabase?.GetPrefabByType("item", facility.tags);
                    else if (facility.tags.Contains("obstacle") || facility.tags.Contains("room") || facility.tags.Contains("hallway"))
                        prefab = facilityDatabase?.GetPrefabByType("obstacle", facility.tags);
                }

                // 3. 그래도 없으면 기본 큐브
                if (prefab is null)
                {
                    Debug.LogWarning($"[Spawner] Prefab not found for {facility.name}, creating basic cube");
                    prefab = basicCube;
                }

                GameObject instance = Instantiate(prefab, facility.Position, facility.rotation, levelParent);
                instance.name = $"{facility.name}";

                // Facility 컴포넌트 설정
                Facility facilityComponent = instance.GetComponent<Facility>();
                if (facilityComponent is null)
                {
                    facilityComponent = instance.AddComponent<Facility>();
                }

                facilityComponent.Initialize(facility);

                _spawnedObjects.Add(instance);
            }

            Debug.Log($"[Spawner] Successfully spawned {_spawnedObjects.Count} objects");

            // NavMesh 재구성
            RebuildNavMesh();

            // 라이팅 설정
            if (autoSetupLighting)
            {
                SetupLighting();
            }
        }


        private GameObject CreateBasicFacilityPrefab(FacilityGhost facility)
        {
            // Database에서 다시 한 번 시도
            if (facilityDatabase != null)
            {
                GameObject dbPrefab = facilityDatabase.GetPrefabByType(facility.name, facility.tags);
                if (dbPrefab != null)
                {
                    return dbPrefab;
                }
            }

            // 디버그: 왜 안 찾아지는지 확인
            Debug.LogWarning($"[Spawner] Prefab not found for {facility.name} with tags {string.Join(",", facility.tags)}");

            // �׷��� ������ �⺻ ť�� ����
            GameObject basicCube = new GameObject("__basicCube");

            MeshFilter meshFilter = basicCube.AddComponent<MeshFilter>();
            meshFilter.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

            MeshRenderer meshRenderer = basicCube.AddComponent<MeshRenderer>();
            Material material = new Material(Shader.Find("Standard"));

            if (facility.tags.Contains("enemy"))
                material.color = Color.red;
            else if (facility.tags.Contains("item"))
                material.color = Color.green;
            else if (facility.tags.Contains("obstacle"))
                material.color = Color.gray;
            else
                material.color = Color.white;

            meshRenderer.material = material;
            basicCube.AddComponent<BoxCollider>();

            return basicCube;
        }

        private void ClearLevel()
        {
            foreach (var obj in _spawnedObjects)
            {
                Destroy(obj);
            }

            _spawnedObjects.Clear();
        }

        private void RebuildNavMesh()
        {
            // NavMeshSurface 찾기
            NavMeshSurface navMeshSurface = FindObjectOfType<NavMeshSurface>();

            if (navMeshSurface != null)
            {
                navMeshSurface.BuildNavMesh();
                Debug.Log("[Spawner] NavMesh rebuilt successfully");
            }

            facilityComponent.Initialize(facility);

            spawnedObjects.Add(instance);
        }

        Debug.Log($"[Spawner] Successfully spawned {spawnedObjects.Count} objects");
    }
    */
    void Awake()
    {
        if (levelParent == null)
        {
            GameObject levelContainer = new GameObject("Level");
            levelParent = levelContainer.transform;
        }
    }

    public void SpawnFacilities(LevelState levelState, Vector3 offset = default)
    {
        //ClearLevel();

        Debug.Log($"[Spawner] Spawning {levelState.Facilities.Count} facilities...");

        foreach (var facility in levelState.Facilities)
        {
            // 1. Database에서 직접 찾기
            GameObject prefab = null;
            bool isCube = false;
            if (facilityDatabase != null)
            {
                Debug.LogWarning("[Spawner] No NavMeshSurface found in scene. Please add one manually.");
            }
        }

        private void SetupLighting()
        {
            if (sceneLight == null)
            {
                GameObject lightObject = new GameObject("Directional Light");
                sceneLight = lightObject.AddComponent<Light>();
                lightObject.transform.parent = levelParent;
            }

            sceneLight.type = LightType.Directional;
            sceneLight.intensity = 1.0f;
            sceneLight.transform.rotation = Quaternion.Euler(50, -30, 0);
        }
        
        public FacilityDatabase GetFacilityDatabase()
        {
            return facilityDatabase;
        }
    }
}