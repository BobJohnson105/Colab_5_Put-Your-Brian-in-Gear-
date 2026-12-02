using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public Transform[] lanes;

    public GameObject[] npcCars;
    public List<GameObject> obstaclesInScene = new List<GameObject>();
    public int maxObstacles;
    public float maxSpawnDelay;
    public float minSpawnDelay;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnCar());
    }

    // Update is called once per frame
    void Update()
    {
        obstaclesInScene.RemoveAll(item => item == null);
    }

    IEnumerator SpawnCar()
    {
        while(obstaclesInScene.Count < maxObstacles)
        {
            GameObject car = Instantiate(npcCars[Random.Range(0, npcCars.Length)], lanes[Random.Range(0, lanes.Length)]);
            obstaclesInScene.Add(car);
            float spawnDelay = Random.Range(minSpawnDelay, maxSpawnDelay);
            yield return new WaitForSeconds(spawnDelay);
        }
    }
}
