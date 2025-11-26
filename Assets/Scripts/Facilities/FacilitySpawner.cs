using System.Collections.Generic;
using Optimization;
using Unity.AI.Navigation;
using UnityEngine;

namespace Facilities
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

    private List<GameObject> spawnedObjects = new List<GameObject>();
    /*
    void Awake()
    {
        [Header("Prefab Database")]
        [SerializeField] private FacilityDatabase facilityDatabase;

        [Header("Spawn Settings")]
        [SerializeField] private Transform levelParent;
        [SerializeField] private bool useObjectPooling = false;

        [Header("Lighting")]
        [SerializeField] private Light sceneLight;
        [SerializeField] private bool autoSetupLighting = true;

        private List<GameObject> spawnedObjects = new List<GameObject>();
    
        void Awake()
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

            // FacilityDatabase 없어도 작동하도록
            foreach (var facility in levelState.Ghosts)
            {
                GameObject prefab = null;

                // FacilityDatabase가 있으면 사용
                if (facilityDatabase != null)
                {
                    prefab = facilityDatabase.GetPrefabByType(facility.name, facility.tags);
                }

                // 없으면 기본 큐브 생성
                if (prefab == null)
                {
                    prefab = CreateBasicFacilityPrefab(facility);
                }

                GameObject instance = Instantiate(prefab, facility.Position, facility.rotation, levelParent);
                instance.name = $"{facility.name}";

                Facility facilityComponent = instance.GetComponent<Facility>();
                if (facilityComponent == null)
                {
                    facilityComponent = instance.AddComponent<Facility>();
                }

                facilityComponent.Initialize(facility);

                spawnedObjects.Add(instance);
            }

            Debug.Log($"[Spawner] Successfully spawned {spawnedObjects.Count} objects");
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
            Debug.LogWarning($"[Spawner] Prefab not found for {facility.name} with tags {(facility.tags != null ? string.Join(",", facility.tags) : null)}");

            // 그래도 없으면 기본 큐브 생성
            GameObject basicCube = new GameObject(facility.name);

            MeshFilter meshFilter = basicCube.AddComponent<MeshFilter>();
            meshFilter.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

            MeshRenderer meshRenderer = basicCube.AddComponent<MeshRenderer>();
            Material material = new Material(Shader.Find("Standard"));

            if (facility.tags == null)
            {
                material.color = Color.white;
            }

            GameObject instance = Instantiate(prefab, facility.position, facility.rotation, levelParent);
            instance.name = $"{facility.facilityType}_{facility.id}";
            instance.transform.localScale = facility.dimensions;

            Facility facilityComponent = instance.GetComponent<Facility>();
            if (facilityComponent == null)
            {
                facilityComponent = instance.AddComponent<Facility>();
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

    public void SpawnFacilities(LevelState levelState)
    {
        ClearLevel();

        Debug.Log($"[Spawner] Spawning {levelState.Facilities.Count} facilities...");

        foreach (var facility in levelState.Facilities)
        {
            // 1. Database에서 직접 찾기
            GameObject prefab = null;
            bool isCube = false;
            if (facilityDatabase != null)
            {
                prefab = facilityDatabase.GetPrefabByType(facility.facilityType, facility.tags);
            }

            // 2. 찾지 못했으면 태그 기반으로 찾기
            if (prefab == null)
            {
                if (facility.tags.Contains("enemy"))
                    material.color = Color.red;
                else if (facility.tags.Contains("item"))
                    material.color = Color.green;
                else if (facility.tags.Contains("obstacle"))
                    material.color = Color.gray;
            }

            meshRenderer.material = material;
            basicCube.AddComponent<BoxCollider>();

            return basicCube;
        }

        private void ClearLevel()
        {
            foreach (var obj in spawnedObjects)
            {
                Debug.LogWarning($"[Spawner] Prefab not found for {facility.facilityType}, creating basic cube");
                prefab = basicCube;
                isCube = true;
            }

            GameObject instance = Instantiate(prefab, facility.position, facility.rotation, levelParent);
            instance.name = $"{facility.facilityType}_{facility.id}";

            // ť��� ��ü�Ǿ������� �������� dimension���� ����
            if (isCube)
                instance.transform.localScale = facility.dimensions;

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

        // NavMesh 재구성
        RebuildNavMesh();

        // 라이팅 설정
        if (autoSetupLighting)
        {
            SetupLighting();
        }
    }

    // No Use Anymore
    private GameObject CreateBasicFacilityPrefab(FacilityInstance facility)
    {
        // Database에서 다시 한 번 시도
        if (facilityDatabase != null)
        {
            GameObject dbPrefab = facilityDatabase.GetPrefabByType(facility.facilityType, facility.tags);
            if (dbPrefab != null)
            {
                Debug.LogWarning("[Spawner] No NavMeshSurface found in scene. Please add one manually.");
            }
        }

        // 디버그: 왜 안 찾아지는지 확인
        Debug.LogWarning($"[Spawner] Prefab not found for {facility.facilityType} with tags {string.Join(",", facility.tags)}");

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
        foreach (var obj in spawnedObjects)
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
