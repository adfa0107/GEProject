using Newtonsoft.Json;
using UnityEngine;


public class GLDLLoader : MonoBehaviour
{
    private string gldlJson =
        "{\n  \"Definitions\": [\n    [\"Predefined\", \"EntryDoor\", null, \"1, 0, 0\", \"1\", \"door, entrance\", \"1.5, 0.2, 2.2\"],\n    [\"Predefined\", \"ExitDoor\", null, \"-1, 0, 0\", \"1\", \"door, exit\", \"1.5, 0.2, 2.2\"],\n    [\"Predefined\", \"OverheadCamera\", null, null, \"1\", \"camera, security\", \"0.3, 0.3, 0.3\"],\n    [\"New\", \"LargeCrate\", \"2\", \"cover, crate, large\", \"2, 2, 2\"],\n    [\"New\", \"SecurityTerminal\", \"1\", \"interactive, terminal\", \"0.8, 0.8, 1.5\"],\n    [\"Point\", \"PlayerStart\", \"1, L*0.5, 0\"],\n    [\"Point\", \"FinalGoal\", \"W-1, L*0.5, 0\"],\n    [\"Point\", \"SecurityPost\", \"W*0.7, L*0.8, 0\"]\n  ],\n  \"Constraints\": [\n    [\"PlaceByWall\", \"EntryDoor\", \"-1, 0, 0\"],\n    [\"PlaceByWall\", \"ExitDoor\", \"1, 0, 0\"],\n    [\"PlaceAroundPosition\", \"SecurityTerminal\", \"SecurityPost\"],\n    [\"PlaceAroundPosition\", \"OverheadCamera\", \"null, null, H*0.9\"],\n    [\"PlaceInRange\", \"LargeCrate\", \"W*0.2, L*0.2, 0\", \"W*0.6, L*0.6, 0\"],\n    [\"Near\", \"LargeCrate\", \"PlayerStart\"],\n    [\"Focus\", \"OverheadCamera\", \"SecurityTerminal\"],\n    [\"CanSee\", \"SecurityTerminal\", \"ExitDoor\"]\n  ]\n}";
    void Start()
    {
        GLDL gldl = JsonConvert.DeserializeObject<GLDL>(gldlJson);
        foreach (var definition in gldl.Definitions)
        {
            switch (definition[0])
            {
                case "Predefined":
                    Debug.Log($"{definition[1]}: (Position: ({definition[2]}), Orientation: {definition[3]}, Number: {definition[4]}, Tags: [{definition[5]}], Dimension: ({definition[6]}))");
                    break;
                case "New":
                    Debug.Log($"{definition[1]}: (Number: {definition[2]}, Tags: [{definition[3]}], Dimension: ({definition[4]}))");
                    break;
                case "Point":
                    Debug.Log($"{definition[1]}: (Position: ({definition[2]}))");
                    break;
            }
        }

        foreach (var constraint in gldl.Constraints)
        {
            switch (constraint[0])
            {
                case "PlaceByWall":
                    Debug.Log($"PlaceByWall(Facility: {constraint[1]}, Orientation: {constraint[2]})");
                    break;
                case "PlaceAroundPosition":
                    Debug.Log($"PlaceByWall(Facility: {constraint[1]}, Position: {constraint[2]})");
                    break;
                case "PlaceInRange":
                    Debug.Log($"PlaceByWall(Facility: {constraint[1]}, Position1: {constraint[2]}, Position2: {constraint[3]})");
                    break;
                case "Near":
                    Debug.Log($"PlaceByWall(Facility: {constraint[1]}, Facility: {constraint[2]})");
                    break;
                case "Focus":
                    Debug.Log($"PlaceByWall(Facility: {constraint[1]}, Position: {constraint[2]})");
                    break;
                case "CanSee":
                    Debug.Log($"PlaceByWall(Facility: {constraint[1]}, Facility: {constraint[2]})");
                    break;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
