using System.Collections.Generic;
using UnityEngine;

public class TileManager : MonoBehaviour
{
    [Header("Tile Prefabs")]
    public GameObject grassTilePrefab;
    public GameObject waterTilePrefab;
    public GameObject treePrefab;
    public GameObject logPrefab;

    [Header("World Settings")]
    public int numberOfLanes = 12;
    public int visibleRows = 20;
    public float rowLength = 1f;

    [Header("Spawn Chances")]
    [Range(0f, 1f)] public float treeSpawnChance = 0.3f;
    [Range(0f, 1f)] public float logSpawnChance = 0.3f;
    [Range(0f, 1f)] public float waterRowChance = 0.3f;

    private int currentRowIndex = 0;
    private Dictionary<int, List<GameObject>> activeRows = new Dictionary<int, List<GameObject>>();
    private Transform playerTransform;

    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (playerTransform == null)
        {
            Debug.LogError("Player not found! Please tag your player GameObject as 'Player'.");
            return;
        }

        // Spawn initial rows
        for (int i = 0; i < visibleRows; i++)
        {
            SpawnRow(i);
        }
        currentRowIndex = visibleRows - 1;
    }

    void Update()
    {
        if (playerTransform == null) return;

        int playerRow = Mathf.RoundToInt(playerTransform.position.z / rowLength);

        // Spawn new rows ahead
        while (currentRowIndex < playerRow + visibleRows)
        {
            currentRowIndex++;
            SpawnRow(currentRowIndex);
        }

        // Clean up rows far behind
        List<int> rowsToRemove = new List<int>();
        foreach (var kvp in activeRows)
        {
            if (kvp.Key < playerRow - 1)
            {
                foreach (var obj in kvp.Value)
                {
                    Destroy(obj);
                }
                rowsToRemove.Add(kvp.Key);
            }
        }

        foreach (int row in rowsToRemove)
        {
            activeRows.Remove(row);
        }
    }

    void SpawnRow(int rowIndex)
    {
        bool isWaterRow = (Random.value < waterRowChance);
        GameObject tilePrefab = isWaterRow ? waterTilePrefab : grassTilePrefab;

        List<GameObject> spawnedObjects = new List<GameObject>();

        for (int lane = 0; lane < numberOfLanes; lane++)
        {
            Vector3 tilePos = new Vector3(lane, 0f, rowIndex * rowLength);
            GameObject tile = Instantiate(tilePrefab, tilePos, Quaternion.identity);
            spawnedObjects.Add(tile);

            if (isWaterRow)
            {
                // Spawn log
                if (logPrefab != null && Random.value < logSpawnChance)
                {
                    Vector3 logPos = tilePos + new Vector3(0f, 0.1f, 0f); 
                    GameObject log = Instantiate(logPrefab, logPos, Quaternion.identity);

                    MovingLogs movingLog = log.GetComponent<MovingLogs>();
                    if (movingLog != null)
                    {
                        bool moveRight = Random.value > 0.5f;
                        float maxX = numberOfLanes - 1;
                        movingLog.SetDirection(moveRight);
                    }

                    spawnedObjects.Add(log);
                }
            }
            else
            {
                // Spawn tree
                if (treePrefab != null && Random.value < treeSpawnChance)
                {
                    Vector3 treePos = tilePos + new Vector3(0f, 0.5f, 0f);
                    GameObject tree = Instantiate(treePrefab, treePos, Quaternion.identity);
                    spawnedObjects.Add(tree);
                }
            }
        }

        activeRows[rowIndex] = spawnedObjects;
    }
}
