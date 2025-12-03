using System;
using System.Linq;
using System.Reflection;
using System.Text;
using GLDL;
using UnityEngine; // Assuming GLDL.Constraints namespace

namespace LLM
{
    public static class PromptBuilder
    {
        [Header("Prefab Database")]
        [SerializeField] static private FacilityDatabase facilityDatabase;

        public static string BuildSystemPrompt(string userRequest, FacilityDatabase facilityDatabase)
        {
            var facilityList = facilityDatabase.GetAllFacilityTypes();
            string facil_str = string.Join(",", facilityList);

            StringBuilder prompt = new StringBuilder();

            prompt.AppendLine("You are a GLDL generator. Translate user request into GLDL code.");
            prompt.AppendLine("Output ONLY the code block. No conversational text.");

            prompt.AppendLine("--- Syntax ---");
            prompt.AppendLine("enemy = NewFacility|count=20;tags=['enemy'];dimensions=(1,1,2)");
            prompt.AppendLine("item = NewFacility|count=5;tags=['item'];dimensions=(1,1,1)");
            prompt.AppendLine("obstacle = NewFacility|count=30;tags=['obstacle'];dimensions=(2,1,1)");
            prompt.AppendLine("tree = NewFacility|count=1000;tags=['tree'];dimensions=(1,1,1)");
            prompt.AppendLine("OnPath|facility=tree");
            prompt.AppendLine("PlaceAroundPosition|facility=tree;position=(0,0,0);radius=50");

            prompt.AppendLine("--- Rules ---");
            prompt.AppendLine("1. Define facilities (NewFacility/PredefinedFacility) BEFORE using them in constraints.");
            prompt.AppendLine("2. Use facility names relevant to the request (e.g., tree, enemy).");

            prompt.AppendLine("--- User Request ---");
            prompt.AppendLine(userRequest);

            //prompt.AppendLine("You are an AI assistant that generates Game Level Description Language (GLDL) code based on user requests.");
            //prompt.AppendLine("GLDL is used to define facilities and their spatial relationships and constraints within a game level.");
            //prompt.AppendLine("Your goal is to translate natural language requests into valid GLDL code.");
            //prompt.AppendLine();
            //prompt.AppendLine("--- GLDL Syntax Guide ---");
            //prompt.AppendLine();

            // Dynamically add constraint definitions
            //prompt.AppendLine("## Constraint Types:");
            //prompt.AppendLine();
            //prompt.Append(GenerateConstraintDefinitions());
            //prompt.AppendLine();

            //prompt.AppendLine("--- Example GLDL Code ---");
            //prompt.AppendLine();
            //prompt.AppendLine("player = PredefinedFacility|position=(0,0,0);rotation=(0,0,0)");
            //prompt.AppendLine("enemy = NewFacility|count=5;tags=['enemy','aggressive'];dimensions=(1,1,2)");
            //prompt.AppendLine("cover = NewFacility|count=3;tags=['cover'];dimensions=(2,1,1)");
            //prompt.AppendLine("Near|facility1=player;facility2=enemy;distance=10");
            //prompt.AppendLine("Far|facility1=player;facility2=cover;distance=5");
            //prompt.AppendLine("CanSee|facility1=player;facility2=enemy");
            //prompt.AppendLine("Focus|facility1=enemy;facility2=player");
            //prompt.AppendLine("OnPath|facility=tree;");
            //prompt.AppendLine("PlaceAroundPosition|facility=enemy;position=(0,0,0);radius=15");
            //prompt.AppendLine("PlaceInRange|facility=cover;min_pos=(-10,0,-10);max_pos=(10,0,10)");
            //prompt.AppendLine();
            //prompt.AppendLine("--- Instructions ---");
            //prompt.AppendLine("- Do not include any conversational text or explanations.");
            //prompt.AppendLine("- OnPath|facility=tree; is necessary.");
            //prompt.AppendLine("- Ensure all facility names used in constraints are either defined with NewFacility or PredefinedFacility.");
            //prompt.AppendLine("- Use appropriate facility names, counts, tags, dimensions, positions, rotations, distances, and axes based on the user's request.");
            //prompt.AppendLine("- If a constraint requires a facility, ensure it is defined first.");
            //prompt.AppendLine("- For dimensions, use dimensions=(width,height,depth).");
            //prompt.AppendLine("- For positions and rotations, use position=(x,y,z), rotation=(x,y,z).");
            //prompt.AppendLine("- If distance is not specified for Near/Far, use default values (Near: 5, Far: 10).");
            //prompt.AppendLine("- If radius is not specified for PlaceAroundPosition, use default value (5).");
            //prompt.AppendLine("- If min_pos/max_pos are not specified for PlaceInRange, use default values (min_pos=(-10,0,-10), max_pos=(10,0,10)).");
            //prompt.AppendLine("- If axis is not specified for Alignment, use default value ('x').");
            //prompt.AppendLine("- If the user asks for something that cannot be expressed in GLDL, respond with an empty GLDL code block.");
            //prompt.AppendLine($"- Use only {facilityList.Count} Objects : {facil_str}");
            //prompt.AppendLine();
            //prompt.AppendLine("--- User Request ---");
            //prompt.AppendLine(userRequest);

            return prompt.ToString();
        }

        private static string GenerateConstraintDefinitions()
        {
            StringBuilder definitions = new StringBuilder();
            Assembly assembly = Assembly.GetExecutingAssembly(); // Or Assembly.GetAssembly(typeof(Constraint));

            // Find all types that inherit from GLDL.Constraints.Constraint
            var constraintTypes = assembly.GetTypes()
                                          .Where(type => type.IsClass && !type.IsAbstract && type.IsSubclassOf(typeof(Constraint)))
                                          .OrderBy(type => type.Name);

            foreach (var type in constraintTypes)
            {
                definitions.AppendLine($"### {type.Name}:");
                
                // Extract summary from custom attribute
                string summary = type.GetCustomAttribute<GLDLDescriptionAttribute>()?.Description ?? "";
                if (!string.IsNullOrEmpty(summary))
                {
                    definitions.AppendLine($"- Description: {summary.Trim()}");
                }

                // List properties
                var properties = type.GetFields(BindingFlags.Public | BindingFlags.Instance)
                                     .Where(field => !field.IsDefined(typeof(HideInInspector))) // Optional: hide Unity-specific fields
                                     .OrderBy(field => field.Name);

                if (properties.Any())
                {
                    definitions.AppendLine("  - Parameters:");
                    foreach (var prop in properties)
                    {
                        definitions.AppendLine($"    - `{prop.Name}={prop.FieldType.Name}`");
                    }
                }
                definitions.AppendLine();
            }

            return definitions.ToString();
        }
    }
}