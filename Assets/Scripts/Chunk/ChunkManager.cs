using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Class that manages the logic flow for chunk spawning
public class ChunkManager : MonoBehaviour
{
    [Header("Chunk Property")]
    [SerializeField] public int chunkSize;
    [SerializeField] public int chunkLoadRadius;

    [Header("References")]
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject testPlane;
    [SerializeField] private ChunkSpawner chunkSpwnr;


    private ChunkCoordProvider chunkCoord;
    private List<Vector2Int> unLoadedChunks;

    // Start is called before the first frame update
    void Start()
    {
        chunkCoord = GetComponent<ChunkCoordProvider>();
        unLoadedChunks = new List<Vector2Int>();

        if (chunkCoord != null)
            chunkCoord.SetChunkProperty(chunkSize, chunkLoadRadius);

        if (chunkSpwnr != null)
            chunkSpwnr.SetChunkSize(chunkSize);
    }

    // Update is called once per frame
    void Update()
    {
        if (chunkCoord != null && chunkSpwnr != null)
        {
            // Check chunks of around player
            unLoadedChunks = chunkCoord.CheckUnloadedChunk(player.transform.position);

            // Spawn call
            foreach (Vector2Int pos in unLoadedChunks)
            {
                Debug.Log($"[ChunkMGR] Called Spawner at ({pos.x},{pos.y})");
                StartCoroutine(chunkSpwnr.GenerateLevel(pos));
                //SpawnTestPlane(pos, chunkSize);
            }
        }
    }

    // Test function for Spawning unloaded chunk
    void SpawnTestPlane(Vector2Int pos, int width)
    {
        Vector3 spawnPos = new Vector3(pos.x, 5, pos.y);
        GameObject instance = Instantiate(testPlane, spawnPos, default);
        instance.name = $"TestPlane_{pos.x}_{pos.y}";
    }
}
