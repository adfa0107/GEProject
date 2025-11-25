using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using GLDL;
using GLDL.Constraints;
using LLM;
using Optimization;
using UnityEngine;

using System.Diagnostics;
using Debug = UnityEngine.Debug;
using System.Text;

namespace Core
{
    public class LevelGenerationManager : MonoBehaviour
    {
        [Header("User Input")]
        [SerializeField] private string userPrompt = @"Create a haunted hospital level with over 100 objects within a 50x50 space.";
        [SerializeField] private Vector3 levelBounds = new Vector3(50, 10, 50);

        [Header("References")]
        [SerializeField] private LLMConnector llmConnector;
        [SerializeField] private OptimizationEngine optimizer;
        [SerializeField] private FacilitySpawner facilitySpawner;
        [SerializeField] private PathGenerator pathGenerator;

        [Header("Optimization Settings")]

        [SerializeField] private bool enableOptimization = true;

        [Header("Debug")]
        [SerializeField] private bool showDebugLogs = true;
        [SerializeField] private bool enableTimeLog = true;

        private LevelState currentLevelState;
        private readonly List<Constraint> _constraints = new List<Constraint>();

        private Stopwatch sw = Stopwatch.StartNew();
        private Dictionary<string, long> times = new Dictionary<string, long>();
        private long totalTime = 0L;

        void Awake()
        {
            // Assign references from scene
            if (llmConnector == null)
                Debug.LogError("[LevelGen] LLMConnector not assigned!");
            if (optimizer == null)
                optimizer = FindObjectOfType<OptimizationEngine>(); // Optimizer is a MonoBehaviour
            if (facilitySpawner == null)
                facilitySpawner = FindObjectOfType<FacilitySpawner>();
            if (pathGenerator == null)
                pathGenerator = FindObjectOfType<PathGenerator>();

            Debug.Log("[LevelGen] All references initialized.");

            times.Add("GLDL_GEN", -1L);
            times.Add("GLDL_PAR", -1L);
            times.Add("INIT_LEV", -1L);
            times.Add("OPTI", -1L);
            times.Add("SPWAN_FAC", -1L);
        }

        public void GenerateLevelButton()
        {   
            StartCoroutine(GenerateLevel());
        }

        public IEnumerator GenerateLevel()
        {
            // Init Time Records
            if (enableTimeLog)
            {
                totalTime = 0L;
                var keys = new string[times.Count];
                times.Keys.CopyTo(keys, 0);
                foreach (var key in keys)
                    times[key] = -1L;
            }

            Log("[LevelGen] ========== Starting Level Generation ==========");
        
            // Step 1: Generate GLDL from prompt via LLM
            Log($"[LevelGen] Step 1: Generating GLDL from prompt: '{userPrompt}'");
            sw.Restart();
        
            Task<string> gldlTask = llmConnector.GetResponse(PromptBuilder.BuildSystemPrompt(userPrompt,facilitySpawner.GetFacilityDatabase()));
            yield return new WaitUntil(() => gldlTask.IsCompleted);
            string gldlCode = gldlTask.Result;

            if (string.IsNullOrEmpty(gldlCode))
            {
                Debug.LogError("[LevelGen] Failed to generate GLDL code!");
                yield break;
            }
            Log($"[LevelGen] GLDL Generated:\n{gldlCode}");
            sw.Stop();
            times["GLDL_GEN"] = sw.ElapsedMilliseconds;
            totalTime += sw.ElapsedMilliseconds;

            // Step 2: Parse GLDL
            Log("[LevelGen] Step 2: Parsing GLDL constraints");
            sw.Restart();
            Parser.Parse(gldlCode, _constraints);
            Log($"[LevelGen] Parsed {_constraints.Count} constraints");

            if (_constraints.Count == 0)
            {
                Debug.LogWarning("[LevelGen] No valid constraints parsed!");
                yield break;
            }
            sw.Stop();
            times["GLDL_PAR"] = sw.ElapsedMilliseconds;
            totalTime += sw.ElapsedMilliseconds;

            // Step 3: Create initial level state
            Log("[LevelGen] Step 3: Initializing random level state");
            sw.Restart();
            currentLevelState = InitializeRandomState(_constraints);
            Log($"[LevelGen] Initialized {currentLevelState.Facilities.Count} facilities");

            sw.Stop();
            times["INIT_LEV"] = sw.ElapsedMilliseconds;
            totalTime += sw.ElapsedMilliseconds;

            // [추가] Path 생성 및 LevelState에 할당
            if (pathGenerator != null)
            {
                var pathData = pathGenerator.GeneratePath(levelBounds);
                currentLevelState.PathData = pathData; // LevelState에 PathData 필드가 있어야 함!

                // [추가] 길 위의 나무 삭제 로직 실행
                pathGenerator.RemoveFacilitiesOnPath(currentLevelState, _constraints);
            }

            // Step 4: Optimize
            if (enableOptimization)
            {
                Log($"[LevelGen] Step 4: Running optimization ({optimizer.GetType().Name})");
                sw.Restart();

                LevelState optimizedState = null;
                yield return StartCoroutine(optimizer.Optimize(currentLevelState, _constraints, result => {
                    optimizedState = result;
                }));
                currentLevelState = optimizedState;

                Log($"[LevelGen] Optimization Complete! Final Metric: {currentLevelState.totalMetric:F2}");
                sw.Stop();
                times["OPTI"] = sw.ElapsedMilliseconds;
                totalTime += sw.ElapsedMilliseconds;
            }
            else
            {
                Log("[LevelGen] Optimization skipped (disabled)");
            }

            // Step 5: Spawn facilities in Unity scene
            Log("[LevelGen] Step 5: Spawning facilities in Unity scene");
            sw.Restart();
            facilitySpawner.SpawnFacilities(currentLevelState);
            sw.Stop();
            times["SPWAN_FAC"] = sw.ElapsedMilliseconds;
            totalTime += sw.ElapsedMilliseconds;

            Log("[LevelGen] ========== Level Generation Complete! ==========");

            // Output time log
            if (enableTimeLog)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("===== TIME RESULT =====");
                sb.AppendLine($"Facilities : {currentLevelState.Facilities.Count}");
                sb.AppendLine($"Total Time : {totalTime} ms");
                sb.AppendLine($"STEP 1 GLDL Generation  : {times["GLDL_GEN"]} ms");
                sb.AppendLine($"STEP 2 GLDL Parsing     : {times["GLDL_PAR"]} ms");
                sb.AppendLine($"STEP 3 Init Level       : {times["INIT_LEV"]} ms");
                sb.AppendLine($"STEP 4 Optimization     : {times["OPTI"]} ms");
                sb.AppendLine($"STEP 5 Spawn Facilities : {times["SPWAN_FAC"]} ms");

                Debug.Log(sb.ToString());
            }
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

        [ContextMenu("Test Generate Level")]
        void TestGenerateLevel()
        {
            GenerateLevelButton();
        }
    }
}
