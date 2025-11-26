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

using System.Diagnostics;
using Debug = UnityEngine.Debug;
using System.Text;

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

        [Header("References")]
        [SerializeField] private LLMConnector llmConnector;
        [SerializeField] private OptimizationEngine optimizer;
        [SerializeField] private FacilitySpawner facilitySpawner;


        [Header("Optimization Settings")]

        [SerializeField] private bool enableOptimization = true;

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
            //if (facilitySpawner == null)
                //facilitySpawner = FindObjectOfType<FacilitySpawner>();

            Debug.Log("[LevelGen] All references initialized.");

            times.Add("GLDL_GEN", -1L);
            times.Add("GLDL_PAR", -1L);
            times.Add("INIT_LEV", -1L);
            times.Add("OPTI", -1L);
            times.Add("SPWAN_FAC", -1L);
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
        
            //Task<string> gldlTask = llmConnector.GetResponse(PromptBuilder.BuildSystemPrompt(userPrompt));
            //string gldlCode = await gldlTask;
            string gldlCode = @"player = PredefinedFacility|position=(0,0,0);rotation=(0,0,0)
ghost = NewFacility|count=10;tags=['enemy','ghost','undead'];dimensions=(1,2,1)
bed = NewFacility|count=15;tags=['furniture','hospital'];dimensions=(2,1,3)
wheelchair = NewFacility|count=10;tags=['furniture','hospital'];dimensions=(0.8,1.2,0.8)
medical_cart = NewFacility|count=12;tags=['equipment','hospital'];dimensions=(1,1.5,0.7)
cabinet = NewFacility|count=8;tags=['furniture','cover'];dimensions=(1.5,2,0.8)
pillar = NewFacility|count=5;tags=['structure','cover'];dimensions=(1,3,1)
PlaceInRange|facility=ghost;minPosition=(-25,0,-25);maxPosition=(25,5,25)
PlaceInRange|facility=bed;minPosition=(-25,0,-25);maxPosition=(25,5,25)
PlaceInRange|facility=wheelchair;minPosition=(-25,0,-25);maxPosition=(25,5,25)
PlaceInRange|facility=medical_cart;minPosition=(-25,0,-25);maxPosition=(25,5,25)";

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
            sw.Stop();
            times["GLDL_PAR"] = sw.ElapsedMilliseconds;
            totalTime += sw.ElapsedMilliseconds;

            // Step 3: Create initial level state
#if LOG_GENERATE_LEVEL
            Debug.Log("[LevelGen] Step 3: Initializing random level state");
#endif

            StartCoroutine(GenerateLevel());
        }

        private IEnumerator GenerateLevel()
        {
            LevelState state = new LevelState();
            LevelStateMemory bestState = new LevelStateMemory();
            
            state.Init(levelBounds);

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
                    default:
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
    }
}
