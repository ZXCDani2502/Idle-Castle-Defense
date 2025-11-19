using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour {

    //[HideInInspector]
    public List<GameObject> spawnedEnemies;
    [SerializeField] GameObject EnemyPrefab;

    [SerializeField] float spawnRate = 2f;
    [SerializeField] float spawnRadius = 15f;
    float spawnTimer;


    void Awake() => spawnedEnemies = new();

    void Update() {
        if (spawnTimer < 1/spawnRate) spawnTimer += Time.deltaTime;
        else {
            Spawn();
            spawnTimer = 0;
        }
    }

    void Spawn() {
        spawnedEnemies.Add( Instantiate(EnemyPrefab, Random.insideUnitCircle.normalized * spawnRadius, 
            Quaternion.identity, GameObject.Find("Enemies").transform));
    }
}
