using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GLDL;
using GLDL.Constraints;
using LLM;
using Optimization;

public class ChunkSpawner : MonoBehaviour
{
    [Header("User Input")]
    [SerializeField] private string userPrompt = @"Create a haunted hospital level.";
    [SerializeField] private float spawnHeight = 1f;
    private Vector3 levelBounds;

    [Header("References")]
    [SerializeField] private LLMConnector llmConnector;
    [SerializeField] private OptimizationEngine optimizer;
    [SerializeField] private FacilitySpawner facilitySpawner;


    [Header("Optimization Settings")]
    [SerializeField] private bool enableOptimization = true;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    private LevelState currentLevelState;
    private bool isGldlReady = false;
    private readonly List<Constraint> _constraints = new List<Constraint>();

    void Awake()
    {
        // Assign references from scene
        if (llmConnector == null)
            Debug.LogError("[ChunkSpawn] LLMConnector not assigned!");
        if (optimizer == null)
            optimizer = FindObjectOfType<OptimizationEngine>(); // Optimizer is a MonoBehaviour
        if (facilitySpawner == null)
            facilitySpawner = FindObjectOfType<FacilitySpawner>();

        Debug.Log("[ChunkSpawn] All references initialized.");
    }

    async void Start()
    {
        Log("[ChunkSpawn] ========== Starting Level Generation ==========");
        Log($"[ChunkSpawn] Step 1: Generating GLDL from prompt: '{userPrompt}'");
        string gldlCode = await llmConnector.GetResponse(
            PromptBuilder.BuildSystemPrompt(userPrompt, facilitySpawner.GetFacilityDatabase())
        );

        if (string.IsNullOrEmpty(gldlCode))
            Debug.LogError("[ChunkSpawn] Failed to generate GLDL code!");

        Log($"[ChunkSpawn] GLDL Generated:\n{gldlCode}");

        // Step 2: Parse GLDL
        Log("[ChunkSpawn] Step 2: Parsing GLDL constraints");
        Parser.Parse(gldlCode, _constraints);
        Log($"[ChunkSpawn] Parsed {_constraints.Count} constraints");

        if (_constraints.Count == 0)
            Debug.LogWarning("[ChunkSpawn] No valid constraints parsed!");

        Log($"[ChunkSpawn] Constraints Generated!!");
        isGldlReady = true;
    }

    public void SetChunkSize(float chunkSize)
    {
        levelBounds = new Vector3(chunkSize, spawnHeight, chunkSize);
    }

    public IEnumerator GenerateLevel(Vector2Int targetPos)
    {
        Log("[ChunkSpawn] ========== Awaiting for Cons Gen ==========");

        yield return new WaitUntil(() => isGldlReady);

        Log("[ChunkSpawn] ========== Starting Level Generation ==========");

        // Step 3: Create initial level state
        Log("[ChunkSpawn] Step 3: Initializing random level state");
        currentLevelState = InitializeRandomState(_constraints);
        Log($"[ChunkSpawn] Initialized {currentLevelState.Facilities.Count} facilities");

        // Step 4: Optimize
        if (enableOptimization)
        {
            Log($"[ChunkSpawn] Step 4: Running optimization ({optimizer.GetType().Name})");

            LevelState optimizedState = null;
            yield return StartCoroutine(optimizer.Optimize(currentLevelState, _constraints, result => {
                optimizedState = result;
            }));
            currentLevelState = optimizedState;

            Log($"[ChunkSpawn] Optimization Complete! Final Metric: {currentLevelState.totalMetric:F2}");
        }
        else
        {
            Log("[ChunkSpawn] Optimization skipped (disabled)");
        }

        // Step 5: Spawn facilities in Unity scene
        Log("[ChunkSpawn] Step 5: Spawning facilities in Unity scene");
        facilitySpawner.SpawnFacilities(currentLevelState, new Vector3(targetPos.x, spawnHeight, targetPos.y));

        Log("[ChunkSpawn] ========== Level Generation Complete! ==========");
    }

    private LevelState InitializeRandomState(List<Constraint> constraints)
    {
        LevelState state = new LevelState
        {
            levelBounds = levelBounds,
        };

        foreach (var constraint in constraints)
        {
            if (constraint is NewFacility newFacility)
            {
                for (int i = 0; i < newFacility.count; i++)
                {
                    FacilityInstance facility = new FacilityInstance
                    {
                        id = state.Facilities.Count,
                        facilityType = newFacility.facilityName,
                        position = GetRandomPositionInBounds(),
                        rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0),
                        dimensions = newFacility.dimensions,
                        tags = newFacility.tags
                    };
                    state.AddFacility(facility);
                }
            }
            else if (constraint is PredefinedFacility predefinedFacility)
            {
                FacilityInstance facility = new FacilityInstance
                {
                    id = state.Facilities.Count,
                    facilityType = predefinedFacility.facilityName,
                    position = predefinedFacility.position,
                    rotation = Quaternion.Euler(predefinedFacility.rotation),
                    dimensions = Vector3.one,
                    tags = new List<string>()
                };
                state.AddFacility(facility);
            }
        }

        return state;
    }

    private Vector3 GetRandomPositionInBounds()
    {
        return new Vector3(
            Random.Range(-levelBounds.x / 2, levelBounds.x / 2),
            0,
            Random.Range(-levelBounds.z / 2, levelBounds.z / 2)
        );
    }

    private void Log(string message)
    {
        if (showDebugLogs)
        {
            Debug.Log(message);
        }
    }
}
