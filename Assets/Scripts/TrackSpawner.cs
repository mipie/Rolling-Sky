using System.Collections.Generic;
using UnityEngine;

public class TrackSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject safeStartPrefab;
    public GameObject[] roadPrefab;
    public Transform playerTransform;
    
    [Header("Configuration")]
    public float plotZ = 0f;
    public float blockLength = 1f;
    public int initialBlocks = 50;
    public int safeZone = 30;

    private List<GameObject> activeBlocks = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 15; i++)
        {
            SpawnBlock(safeStartPrefab);
        }

        for (int i = 15; i < initialBlocks; i++)
        {
            spawnRandomBlock();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (playerTransform.position.z - safeZone > (plotZ - (initialBlocks * blockLength)))
        {
            spawnRandomBlock();
            DeleteOldBlock();
        }
    }

    void spawnRandomBlock()
    {
        int randomIndex = Random.Range(0,roadPrefab.Length);
        SpawnBlock(roadPrefab[randomIndex]);
    }

    void SpawnBlock(GameObject prefabToSpawn)
    {
        GameObject block = Instantiate(prefabToSpawn, new Vector3(0,0,plotZ), Quaternion.identity);
        activeBlocks.Add(block);
        plotZ += blockLength;
    }

    void DeleteOldBlock()
    {
        Destroy(activeBlocks[0]);
        activeBlocks.RemoveAt(0);
    }
}
