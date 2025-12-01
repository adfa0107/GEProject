using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Class that returns the center coordinates of unloaded chunks from the player's position
public class ChunkCoordProvider : MonoBehaviour
{
    private HashSet<Vector2Int> loadedChunks;

    private int chunkSize;
    private int chunkLoadRadius;

    // Start is called before the first frame update
    void Start()
    {
        loadedChunks = new HashSet<Vector2Int>();
    }

    public void SetChunkProperty(int cSize, int cLoadRadius)
    {
        chunkSize = cSize;
        chunkLoadRadius = cLoadRadius;
    }

    public List<Vector2Int> CheckUnloadedChunk(Vector3 playerPos)
    {
        List<Vector2Int> result = new List<Vector2Int>();

        int originX = Mathf.FloorToInt(playerPos.x) / chunkSize - chunkLoadRadius;
        int originY = Mathf.FloorToInt(playerPos.z) / chunkSize - chunkLoadRadius;
        Vector2Int pointer = new Vector2Int(originX, originY);
        Vector2Int offset = new Vector2Int(chunkSize / 2, chunkSize / 2);

        for (int i = 0; i< chunkLoadRadius*2+1; i++)
        {
            pointer.x = originX;
            for (int j = 0; j < chunkLoadRadius*2+1; j++)
            {
                if (loadedChunks.Add(pointer))
                {
                    result.Add(pointer*chunkSize + offset);
                }
                pointer.x++;
            }
            pointer.y++;
        }

        return result;
    }
}
