#define LOG_GENERATE_LEVEL

using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Facilities;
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
        [SerializeField] private Bounds levelBounds = new Bounds()
        {
            center = Vector3.zero,
            size = new Vector3(1, 0, 1) * 50,
        };
        [SerializeField] private float pathThreshold;
        [SerializeField] private float pathScale;

        [Header("References")]
        [SerializeField] private LLMConnector llmConnector;
        [SerializeField] private OptimizationEngine optimizer;
        [SerializeField] private FacilitySpawner facilitySpawner;

        [Header("Optimization Settings")]

        [SerializeField] private bool enableOptimization = true;
        
        [SerializeField] private Renderer plainRenderer;

        private readonly List<Constraint> _constraints = new List<Constraint>();
        private readonly HashSet<string> _notOnPathFacilities = new HashSet<string>();
        private readonly List<FacilityGhost> _mustDeleteFacilities = new List<FacilityGhost>();
        private Path _path = new Path();

        void Awake()
        {
            // Assign references from scene
            if (llmConnector == null)
                Debug.LogError("[LevelGen] LLMConnector not assigned!");
            if (optimizer == null)
                optimizer = FindObjectOfType<OptimizationEngine>(); // Optimizer is a MonoBehaviour
            if (facilitySpawner == null)
                facilitySpawner = FindObjectOfType<FacilitySpawner>();
            
            _path.Init(pathThreshold, pathScale);

            Debug.Log("[LevelGen] All references initialized.");
        }

        private async Task GenerateLevelButton()
        {
#if LOG_GENERATE_LEVEL
            Debug.Log("[LevelGen] ========== Starting Level Generation ==========");
#endif
        
            // Step 1: Generate GLDL from prompt via LLM
#if LOG_GENERATE_LEVEL
            Debug.Log($"[LevelGen] Step 1: Generating GLDL from prompt: '{userPrompt}'");
#endif
        
            Task<string> gldlTask = llmConnector.GetResponse(PromptBuilder.BuildSystemPrompt(userPrompt, facilitySpawner.GetFacilityDatabase()));
            string gldlCode = await gldlTask;

            if (string.IsNullOrEmpty(gldlCode))
            {
#if LOG_GENERATE_LEVEL
                Debug.LogError("[LevelGen] Failed to generate GLDL code!");
#endif
                return;
            }
#if LOG_GENERATE_LEVEL
            Debug.Log($"[LevelGen] GLDL Generated:\n{gldlCode}");
#endif

            // Step 2: Parse GLDL
#if LOG_GENERATE_LEVEL
            Debug.Log("[LevelGen] Step 2: Parsing GLDL constraints");
#endif
            Parser.Parse(gldlCode, _constraints);
#if LOG_GENERATE_LEVEL
            Debug.Log($"[LevelGen] Parsed {_constraints.Count} constraints");
#endif

            if (_constraints.Count == 0)
            {
#if LOG_GENERATE_LEVEL
                Debug.LogWarning("[LevelGen] No valid constraints parsed!");
#endif
                return;
            }

            // Step 3: Create initial level state
#if LOG_GENERATE_LEVEL
            Debug.Log("[LevelGen] Step 3: Initializing random level state");
#endif

            StartCoroutine(GenerateLevel(levelBounds));
        }

        private IEnumerator GenerateLevel(Bounds bounds)
        {
            LevelState state = new LevelState();
            LevelStateMemory bestState = new LevelStateMemory();
            
            _notOnPathFacilities.Clear();
            _path.Regenerate();
            plainRenderer.sharedMaterial.mainTexture = _path.GetNoiseTexture(levelBounds);
            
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
                        Debug.Log("[LvlGenManager : Add Constraint!");
                        state.AddConstraint(constraint);
                        break;
                }
            }

            // Step 4: Optimize
            if (enableOptimization)
            {
#if LOG_GENERATE_LEVEL
                Debug.Log($"[LevelGen] Step 4: Running optimization ({optimizer.GetType().Name})");
#endif
                
                yield return StartCoroutine(optimizer.Optimize(state, bestState));
                
#if LOG_GENERATE_LEVEL
                Debug.Log($"[LevelGen] Optimization Complete! Final Metric: {bestState.TotalMetric:F2}");
#endif
            }
            else
            {
#if LOG_GENERATE_LEVEL
                Debug.Log("[LevelGen] Optimization skipped (disabled)");
#endif
            }
            
            //RemoveFacilitiesOnPath(bestState);

            // Step 5: Spawn facilities in Unity scene
#if LOG_GENERATE_LEVEL
            Debug.Log("[LevelGen] Step 5: Spawning facilities in Unity scene");
#endif
            facilitySpawner.SpawnFacilities(bestState);

#if LOG_GENERATE_LEVEL
            Debug.Log("[LevelGen] ========== Level Generation Complete! ==========");
#endif
        }

        [ContextMenu("Test Generate Level")]
        void TestGenerateLevel()
        {
            _ = GenerateLevelButton();
        }

        private void RemoveFacilitiesOnPath(LevelStateMemory state)
        {
            int count = state.Ghosts.Count;

            foreach (string facilityName in _notOnPathFacilities)
            {
                if (state.TryGetFacilities(facilityName, out IReadOnlyList<FacilityGhost> facilities))
                {
                    foreach (FacilityGhost facility in facilities)
                    {
                        if (state.Path.IsOnPath(facility.Position))
                        {
                            _mustDeleteFacilities.Add(facility);
                        }
                    }
                }
            }

            foreach (FacilityGhost facility in _mustDeleteFacilities)
            {
                state.DeleteFacility(facility);
            }
            
#if LOG_GENERATE_LEVEL
            Debug.Log($"Removed Facilities {count - state.Ghosts.Count}");
#endif
        }
    }
}
