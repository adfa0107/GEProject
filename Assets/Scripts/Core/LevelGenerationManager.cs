using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using GLDL;
using GLDL.Constraints;
using LLM;
using Optimization;
using UnityEngine;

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


        [Header("Optimization Settings")]

        [SerializeField] private bool enableOptimization = true;

        [Header("Debug")]
        [SerializeField] private bool showDebugLogs = true;

        private LevelStateLegacy currentLevelState;
        private readonly List<Constraint> _constraints = new List<Constraint>();

        void Awake()
        {
            // Assign references from scene
            if (llmConnector == null)
                Debug.LogError("[LevelGen] LLMConnector not assigned!");
            if (optimizer == null)
                optimizer = FindObjectOfType<OptimizationEngine>(); // Optimizer is a MonoBehaviour
            if (facilitySpawner == null)
                facilitySpawner = FindObjectOfType<FacilitySpawner>();


            Debug.Log("[LevelGen] All references initialized.");
        }

        public void GenerateLevelButton()
        {
            StartCoroutine(GenerateLevel());
        }

        public IEnumerator GenerateLevel()
        {
            Log("[LevelGen] ========== Starting Level Generation ==========");
        
            // Step 1: Generate GLDL from prompt via LLM
            Log($"[LevelGen] Step 1: Generating GLDL from prompt: '{userPrompt}'");
        
            Task<string> gldlTask = llmConnector.GetResponse(PromptBuilder.BuildSystemPrompt(userPrompt));
            yield return new WaitUntil(() => gldlTask.IsCompleted);
            string gldlCode = gldlTask.Result;

            if (string.IsNullOrEmpty(gldlCode))
            {
                Debug.LogError("[LevelGen] Failed to generate GLDL code!");
                yield break;
            }
            Log($"[LevelGen] GLDL Generated:\n{gldlCode}");

            // Step 2: Parse GLDL
            Log("[LevelGen] Step 2: Parsing GLDL constraints");
            Parser.Parse(gldlCode, _constraints);
            Log($"[LevelGen] Parsed {_constraints.Count} constraints");

            if (_constraints.Count == 0)
            {
                Debug.LogWarning("[LevelGen] No valid constraints parsed!");
                yield break;
            }

            // Step 3: Create initial level state
            Log("[LevelGen] Step 3: Initializing random level state");
            currentLevelState = InitializeRandomState(_constraints);
            Log($"[LevelGen] Initialized {currentLevelState.Facilities.Count} facilities");

            // Step 4: Optimize
            if (enableOptimization)
            {
                Log($"[LevelGen] Step 4: Running optimization ({optimizer.GetType().Name})");

                LevelStateLegacy optimizedState = null;
                yield return StartCoroutine(optimizer.Optimize(currentLevelState, _constraints, result => {
                    optimizedState = result;
                }));
                currentLevelState = optimizedState;

                Log($"[LevelGen] Optimization Complete! Final Metric: {currentLevelState.totalMetric:F2}");
            }
            else
            {
                Log("[LevelGen] Optimization skipped (disabled)");
            }

            // Step 5: Spawn facilities in Unity scene
            Log("[LevelGen] Step 5: Spawning facilities in Unity scene");
            facilitySpawner.SpawnFacilities(currentLevelState);

            Log("[LevelGen] ========== Level Generation Complete! ==========");
        }

        private LevelState InitLevelState(List<Constraint> constraints)
        {
            LevelState state = new LevelState()
            {
                bounds = levelBounds
            };
            state.InitWhenNoAssign();

            foreach (Constraint constraint in constraints)
            {
                switch (constraint)
                {
                    case NewFacility newFacility:
                        state.AddNewFacility(newFacility);
                        break;
                    case PredefinedFacility predefinedFacility:
                        state.AddPredefinedFacility(predefinedFacility);
                        break;
                    default:
                        state.AddConstraint(constraint);
                        break;
                }
            }
            
            return state;
        }

        private LevelStateLegacy InitializeRandomState(List<Constraint> constraints)
        {
            LevelStateLegacy state = new LevelStateLegacy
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
                            facilityType = newFacility.name,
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
                        facilityType = predefinedFacility.name,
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
