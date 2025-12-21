using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GLDL;
using GLDL.Constraints;
using LLM;
using Optimization;
using Facilities;
using Core;
using Stopwatch = System.Diagnostics.Stopwatch;

// Class that spawns a chunk at the received coord
public class ChunkSpawner : MonoBehaviour
{
    [Header("User Input")]
    [SerializeField] private string userPrompt = @"Create a haunted hospital level.";
    [SerializeField] private float spawnHeight = 1f;
    private Bounds levelBounds = new Bounds()
    {
        center = Vector3.zero,
        size = new Vector3(1, 0, 1) * 50,
    };
    private float chunkSize;

    [Header("References")]
    [SerializeField] private LLMConnector llmConnector;
    [SerializeField] private OptimizationEngine optimizer;
    [SerializeField] private FacilitySpawner facilitySpawner;

    [Header("Optimization Settings")]
    [SerializeField] private bool enableOptimization = true;
    [SerializeField] private Renderer plainRenderer;

    [Header("Path")]
    [SerializeField] private float pathThreshold;
    [SerializeField] private float pathScale;
    [SerializeField] private Color pathColor;
    [SerializeField] private Color groundColor;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    private LevelState currentLevelState;
    private LevelStateMemory currentLevelMemState;
    private bool isGldlReady = false;
    private readonly List<Constraint> _constraints = new List<Constraint>();
    private readonly HashSet<string> _notOnPathFacilities = new HashSet<string>();
    private readonly List<FacilityGhost> _mustDeleteFacilities = new List<FacilityGhost>();
    private Path _path = new Path();

    void Awake()
    {
        // Assign references from scene
        if (llmConnector == null)
            Debug.LogError("[ChunkSpawn] LLMConnector not assigned!");
        if (optimizer == null)
            optimizer = FindObjectOfType<OptimizationEngine>(); // Optimizer is a MonoBehaviour
        if (facilitySpawner == null)
            facilitySpawner = FindObjectOfType<FacilitySpawner>();

        Random.InitState(42);

        // Path Setting
        _path.Init(pathThreshold, pathScale);
        _path.SetColor(pathColor, groundColor);
        plainRenderer.sharedMaterial.mainTextureScale = Vector2.one;
        plainRenderer.sharedMaterial.mainTexture = _path.GetNoiseTexture(plainRenderer.bounds);

        Debug.Log("[ChunkSpawn] All references initialized.");
    }

    async void Start()
    {
        /*
        Log("[ChunkSpawn] ========== Starting Level Generation ==========");
        Log($"[ChunkSpawn] Step 1: Generating GLDL from prompt: '{userPrompt}'");
        string gldlCode = await llmConnector.GetResponse(
            PromptBuilder.BuildSystemPrompt(userPrompt, facilitySpawner.GetFacilityDatabase())
        );
        */

        string gldlCode = @"tree = NewFacility|count=10;tags=['vegetation'];dimensions=(1,5,1)
enemy = NewFacility|count=3;tags=['enemy'];dimensions=(1,2,1)
obstacle = NewFacility|count=5;tags=['cover'];dimensions=(2,1,2)
item = NewFacility|count=2;tags=['collectible'];dimensions=(0.5,0.5,0.5)
OnPath|facilityName=tree";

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
        this.chunkSize = chunkSize;
    }

    public IEnumerator GenerateLevel(Vector2Int targetPos)
    {
        Stopwatch totalStopwatch = Stopwatch.StartNew();
        Log("[ChunkSpawn] ========== Awaiting for Cons Gen ==========");

        yield return new WaitUntil(() => isGldlReady);

        Log("[ChunkSpawn] ========== Starting Level Generation ==========");

        Bounds bounds = new Bounds()
        {
            center = new Vector3(targetPos.x, 0, targetPos.y),
            size = new Vector3(1, 0, 1) * chunkSize,
        };
        LevelState state = new LevelState();
        LevelStateMemory bestState = new LevelStateMemory();

        // Step 3: Create initial level state
        Log("[ChunkSpawn] Step 3: Initializing random level state");
        
        _notOnPathFacilities.Clear();
        //_path.Regenerate();
        //plainRenderer.sharedMaterial.mainTexture = _path.GetNoiseTexture(bounds);
        
        state.Init(bounds, _path);

        foreach (Constraint constraint in _constraints)
        {
            switch (constraint)
            {
                case NewFacility newFacility:
                    state.AddNewFacility(newFacility);
                    break;
                case PredefinedFacility predefinedFacility:
                    state.AddPredefinedFacility(predefinedFacility);
                    break;
                //case OnPath onPath:
                //    _notOnPathFacilities.Add(onPath.facilityName);
                //    break;
                default:
                    state.AddConstraint(constraint);
                    break;
            }
        }
        Log($"[ChunkSpawn] Initialized facilities");

        // Step 4: Optimize
        if (enableOptimization)
        {
            Log($"[ChunkSpawn] Step 4: Running optimization ({optimizer.GetType().Name})");

            yield return StartCoroutine(optimizer.Optimize(state, bestState));

            Log($"[ChunkSpawn] Optimization Complete! Final Metric: {bestState.TotalMetric:F2}");
        }
        else
        {
            Log("[ChunkSpawn] Optimization skipped (disabled)");
        }

        // Step 5: Spawn facilities in Unity scene
        Log("[ChunkSpawn] Step 5: Spawning facilities in Unity scene");
        facilitySpawner.SpawnFacilities(bestState);

        totalStopwatch.Stop();
        Log($"[ChunkSpawn] ========== Level Generation Complete! Metric={bestState.TotalMetric:F2}, Time={totalStopwatch.ElapsedMilliseconds} ms ==========");
    }

    private void Log(string message)
    {
        if (showDebugLogs)
        {
            Debug.Log(message);
        }
    }
}
