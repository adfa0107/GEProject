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


        // 초기값 시드 고정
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

        // 위를 비활성화 후 gldlCode에 텍스트 직접 넣어서 테스트
        string gldlCode = @"player = PredefinedFacility|position=(0,0,0);rotation=(0,0,0)
enemy = NewFacility|count=5;tags=['enemy','aggressive'];dimensions=(1,1,2)
cover = NewFacility|count=3;tags=['cover'];dimensions=(2,1,1)
Near|facility1=player;facility2=enemy;distance=10
Far|facility1=player;facility2=cover;distance=5
PlaceByWall|facility=cover
CanSee|facility1=player;facility2=enemy
Alignment|facility1=enemy;facility2=player;axis='z'
Focus|facility1=enemy;facility2=player
OnPath|facility=tree;
PlaceAroundPosition|facility=enemy;position=(0,0,0);radius=15
PlaceInRange|facility=cover;min_pos=(-10,0,-10);max_pos=(10,0,10)
";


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
                case OnPath onPath:
                    _notOnPathFacilities.Add(onPath.facilityName);
                    break;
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

            state.ResetMetricEvaluations();
            Stopwatch stopwatch = Stopwatch.StartNew();
            yield return StartCoroutine(optimizer.Optimize(state, bestState));
            stopwatch.Stop();

            Log($"[ChunkSpawn] Optimization Complete! BestMetric={bestState.TotalMetric:F2}, Evaluations={state.MetricEvaluations}, Time={stopwatch.ElapsedMilliseconds} ms");
        }
        else
        {
            Log("[ChunkSpawn] Optimization skipped (disabled)");
        }

        // Step 5: Spawn facilities in Unity scene
        Log("[ChunkSpawn] Step 5: Spawning facilities in Unity scene");
        facilitySpawner.SpawnFacilities(bestState);

        Log("[ChunkSpawn] ========== Level Generation Complete! ==========");
    }

    private void Log(string message)
    {
        if (showDebugLogs)
        {
            Debug.Log(message);
        }
    }
}
