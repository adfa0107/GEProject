using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Diagnostics = System.Diagnostics;

public class LevelGenerationManager : MonoBehaviour
{
    [Header("User Input")]
    [SerializeField] private string userPrompt = "Create a haunted hospital level";
    [SerializeField] private Vector3 levelBounds = new Vector3(50, 10, 50);

    [Header("References")]
    [SerializeField] private GeminiConnector geminiConnector;
    [SerializeField] private GLDLParser gldlParser;
    [SerializeField] private OptimizationEngine optimizer;
    [SerializeField] private FacilitySpawner facilitySpawner;
    [SerializeField] private MetricCalculator metricCalculator;

    [Header("Optimization Settings")]
    [SerializeField] private int maxOptimizationIterations = 10000;
    [SerializeField] private bool enableOptimization = true;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    private LevelState currentLevelState;
    private List<GLDLConstraint> constraints;

    void Awake()
    {
        // 자동으로 씬에서 컴포넌트 찾기
        if (geminiConnector == null)
            geminiConnector = FindObjectOfType<GeminiConnector>();

        if (gldlParser == null)
            gldlParser = FindObjectOfType<GLDLParser>();

        if (optimizer == null)
            optimizer = FindObjectOfType<OptimizationEngine>();

        if (facilitySpawner == null)
            facilitySpawner = FindObjectOfType<FacilitySpawner>();

        if (metricCalculator == null)
            metricCalculator = FindObjectOfType<MetricCalculator>();

        Debug.Log("[LevelGen] All references initialized automatically");
    }

    public async void GenerateLevelButton()
    {
        await GenerateLevel();
    }

    public async Task GenerateLevel()
    {
        Log("[LevelGen] ========== Starting Level Generation ==========");

        try
        {
            Diagnostics.Stopwatch sw = new Diagnostics.Stopwatch();

            // Step 1: Gemini API를 통한 GLDL 생성
            sw.Restart();
            Log($"[LevelGen] Step 1: Generating GLDL from prompt: '{userPrompt}'");
            string gldlCode = await geminiConnector.GenerateGLDL(userPrompt);

            if (string.IsNullOrEmpty(gldlCode))
            {
                Debug.LogError("[LevelGen] Failed to generate GLDL code!");
                return;
            }
            sw.Stop();
            Log($"[LevelGen] GLDL Generated:\n{gldlCode}");
            UnityEngine.Debug.Log($"실행 시간: {sw.ElapsedMilliseconds}ms ({sw.Elapsed.TotalSeconds:F4}s)");

            // Step 2: GLDL 파싱
            sw.Restart();
            Log("[LevelGen] Step 2: Parsing GLDL constraints");
            constraints = gldlParser.ParseGLDL(gldlCode);
            
            sw.Stop();
            Log($"[LevelGen] Parsed {constraints.Count} constraints");
            UnityEngine.Debug.Log($"실행 시간: {sw.ElapsedMilliseconds}ms ({sw.Elapsed.TotalSeconds:F4}s)");

            if (constraints.Count == 0)
            {
                Debug.LogWarning("[LevelGen] No valid constraints parsed!");
                return;
            }

            // Step 3: 초기 레벨 상태 생성
            sw.Restart();
            Log("[LevelGen] Step 3: Initializing random level state");
            currentLevelState = InitializeRandomState(constraints.GetRange(0, 4));

            sw.Stop();
            Log($"[LevelGen] Initialized {currentLevelState.facilities.Count} facilities");
            UnityEngine.Debug.Log($"실행 시간: {sw.ElapsedMilliseconds}ms ({sw.Elapsed.TotalSeconds:F4}s)");

            // Step 4: 최적화 (Simulated Annealing)
            if (enableOptimization)
            {
                sw.Restart();
                Log("[LevelGen] Step 4: Running optimization (Simulated Annealing)");
                float initialMetric = metricCalculator.CalculateTotalMetric(currentLevelState, constraints.GetRange(4, constraints.Count-4));
                Log($"[LevelGen] Initial Metric: {initialMetric:F2}");

                currentLevelState = optimizer.Optimize(currentLevelState, constraints.GetRange(4, constraints.Count - 4), maxOptimizationIterations);
                sw.Stop();

                Log($"[LevelGen] Optimization Complete! Final Metric: {currentLevelState.totalMetric:F2}");
                Log($"[LevelGen] - Spatial Penalty: {currentLevelState.spatialPenalty:F2}");
                Log($"[LevelGen] - Cluster Degree: {currentLevelState.clusterDegree:F2}");
                Log($"[LevelGen] - Sparsity Metric: {currentLevelState.sparsityMetric:F2}");
                UnityEngine.Debug.Log($"실행 시간: {sw.ElapsedMilliseconds}ms ({sw.Elapsed.TotalSeconds:F4}s)");
            }
            else
            {
                Log("[LevelGen] Optimization skipped (disabled)");
            }

            // Step 5: Unity 씬에 시설 배치
            sw.Restart();
            Log("[LevelGen] Step 5: Spawning facilities in Unity scene");
            facilitySpawner.SpawnFacilities(currentLevelState);

            sw.Stop();
            Log("[LevelGen] ========== Level Generation Complete! ==========");
            UnityEngine.Debug.Log($"실행 시간: {sw.ElapsedMilliseconds}ms ({sw.Elapsed.TotalSeconds:F4}s)");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[LevelGen] Exception: {ex.Message}\n{ex.StackTrace}");
        }
    }

    private LevelState InitializeRandomState(List<GLDLConstraint> constraints)
    {
        LevelState state = new LevelState();
        state.levelBounds = levelBounds;

        foreach (var constraint in constraints)
        {
            if (constraint.type == ConstraintType.Definition)
            {
                for (int i = 0; i < constraint.facilityCount; i++)
                {
                    FacilityInstance facility = new FacilityInstance
                    {
                        id = state.facilities.Count,
                        facilityType = constraint.facilityType,
                        position = GetRandomPositionInBounds(),
                        rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0),
                        dimensions = constraint.dimensions,
                        tags = constraint.tags
                    };
                    state.facilities.Add(facility);
                }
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

    // 인스펙터 테스트용
    [ContextMenu("Test Generate Level")]
    void TestGenerateLevel()
    {
        GenerateLevelButton();
    }
}
