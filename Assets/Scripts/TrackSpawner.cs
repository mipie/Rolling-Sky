using System.Collections.Generic;
using UnityEngine;

public class TrackSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject safeStartPrefab;
    public GameObject[] roadPrefab;
    public Transform playerTransform;
    public GameObject starPrefab;
    
    [Header("Configuration")]
    public float plotZ = 0f;
    public float blockLength = 1f;
    public int initialBlocks = 50;
    public int safeZone = 30;

    public float accelerationByLevel = 0.5f;
    public int dalleBetweenEachLevel = 10;
    private int _dallesDestroyed = 0;
    
    private readonly List<GameObject> _activeBlocks = new List<GameObject>();
    private GameObject _currentCollectible;

    private readonly float[] _lanes = { -2f, -1f, 1f, 2f }; // 0 exclu (centre)
    
    private void Start()
    {
        for (var i = 0; i < 15; i++)
            SpawnBlock(safeStartPrefab);

        for (var i = 15; i < initialBlocks; i++)
            SpawnRandomBlock();

        SpawnCollectible();
    }

    private void Update()
    {
        if (playerTransform.position.z - safeZone > (plotZ - (initialBlocks * blockLength)))
        {
            SpawnRandomBlock();
            DeleteOldBlock();
        }

        if (_currentCollectible == null)
            SpawnCollectible();
    }

    private void SpawnCollectible()
    {
        float minDistanceAhead = 10f; // distance minimum devant le joueur

        // Filtrer les dalles qui ne sont pas des trous et qui sont assez loin devant le joueur
        List<GameObject> validBlocks = _activeBlocks.FindAll(b => 
            b != null && !b.name.Contains("Hole") && b.transform.position.z > playerTransform.position.z + minDistanceAhead);

        if (validBlocks.Count == 0) return;

        GameObject randomBlock = validBlocks[Random.Range(0, validBlocks.Count)];

        // Filtrer les lanes avec un obstacle par nom
        List<float> availableLanes = new List<float>(_lanes);
        foreach (float lane in _lanes)
        {
            Vector3 checkPos = new Vector3(lane, randomBlock.transform.position.y + 0.25f, randomBlock.transform.position.z);
            Collider[] hits = Physics.OverlapSphere(checkPos, 0.4f);
            foreach (Collider hit in hits)
            {
                if (hit.gameObject.name.Contains("Obstacle"))
                {
                    availableLanes.Remove(lane);
                    break;
                }
            }
        }

        if (availableLanes.Count == 0) return;

        float randomLane = availableLanes[Random.Range(0, availableLanes.Count)];

        Vector3 spawnPosition = new Vector3(
            randomLane,
            randomBlock.transform.position.y + 0.25f,
            randomBlock.transform.position.z
        );

        _currentCollectible = Instantiate(starPrefab, spawnPosition, Quaternion.identity);
    }
    
    private void SpawnRandomBlock()
    {
        var randomIndex = Random.Range(0, roadPrefab.Length);
        SpawnBlock(roadPrefab[randomIndex]);
    }

    private void SpawnBlock(GameObject prefabToSpawn)
    {
        GameObject block = Instantiate(prefabToSpawn, new Vector3(0, 0, plotZ), Quaternion.identity);
        _activeBlocks.Add(block);
        plotZ += blockLength;
    }

    private void DeleteOldBlock()
    {
        if (_activeBlocks.Count > 0)
        {
            Destroy(_activeBlocks[0]);
            _activeBlocks.RemoveAt(0);
            
            _dallesDestroyed++;

            if (_dallesDestroyed >= dalleBetweenEachLevel)
            {
                _dallesDestroyed = 0;
                StartAcceleration();
            }
        }
    }

    private void StartAcceleration()
    {
        var playerScript = playerTransform.GetComponent<PlayerController>();
        if (playerScript != null)
        {
            playerScript.IncreaseSpeed(accelerationByLevel);
        }
    }
}