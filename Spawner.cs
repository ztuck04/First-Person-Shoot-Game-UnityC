using UnityEngine;
using System.Collections; // for IEnumerator

public class Spawner : MonoBehaviour
{
    // assigned in inspector
    public GameObject enemyPrefab;
    public Transform[] patrolPoints_Enemy1;
    public Transform[] patrolPoints_Enemy2;
    public Transform[] patrolPoints_Enemy3;
    public Transform[] patrolPoints_Enemy4;
    public Transform[] patrolPoints_Enemy5;
public float respawnDelay = 3f;

    private void Start()
    {
        SpawnEnemy(1); // enemy type 1
        SpawnEnemy(2);
        SpawnEnemy(3);
        SpawnEnemy(4);
        SpawnEnemy(5);  



    }

    void SpawnEnemy(int enemyType)
    { // beginning of game

        Transform[] patrolPoints = GetPatrolPoints(enemyType);
        if (patrolPoints == null) { Debug.LogError("Patrol points array is null!"); return; }

        if (patrolPoints.Length == 0) { Debug.LogError("Patrol points array is empty!"); return; }


        Vector3 spawnPos = patrolPoints[0].position;
      //  Debug.Log($"Spawner: Spawning enemy type {enemyType} at {patrolPoints[0].name}");

        if (enemyPrefab == null) { Debug.LogError("Enemy prefab not assigned!"); return; }

        GameObject newEnemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
       // Debug.Log($"Spawned enemy of type {enemyType} at {spawnPos}");

        EnemyMovement movement = newEnemy.GetComponentInChildren<EnemyMovement>();
        if (movement == null) { Debug.LogError("Enemy prefab missing EnemyMovement!"); return; }
       
        movement.patrolPoints = patrolPoints;
        movement.patrolSetup = true; // now the enemy can start patrolling

        EnemyHealth health = newEnemy.GetComponentInChildren<EnemyHealth>();
        if (health == null) { Debug.LogError("Enemy prefab missing EnemyHealth!"); return; }
        health.spawner = this;
        health.enemyType = enemyType;

        //Debug.Log($"Spawned enemy type {enemyType}: root pos={newEnemy.transform.position}, child positions:");
        //foreach (Transform c in newEnemy.GetComponentsInChildren<Transform>())
        //    Debug.Log($"  {c.name}: {c.position}");


        //Debug.Log($"Enemy Type {enemyType} assigned {patrolPoints.Length} patrol points:");
        //for (int i = 0; i < patrolPoints.Length; i++)
        //{
        //    Debug.Log($"   Point {i + 1}: {patrolPoints[i].name} at {patrolPoints[i].position}");
        //}
        //Debug.Log($"Set EnemyHealth.enemyType = {enemyType} ");


    }

    public void Respawn(int enemyType)
    {
        StartCoroutine(RespawnCoroutine(enemyType));
    }

    private IEnumerator RespawnCoroutine( int enemyType)
    {
        yield return new WaitForSeconds(respawnDelay);

        Transform[] patrolPoints = GetPatrolPoints(enemyType);
        Vector3 spawnPoint = patrolPoints[0].position;
        GameObject newEnemy = Instantiate(enemyPrefab, spawnPoint, Quaternion.identity);// respawn at first patrol point

        //assigning patrol points to new enemy
        EnemyMovement movement = newEnemy.GetComponentInChildren<EnemyMovement>();
        movement.patrolPoints = patrolPoints;
        movement.patrolSetup = true; // now the enemy can start patrolling

        //assigning spawner and enemy type to new enemy
        EnemyHealth health = newEnemy.GetComponentInChildren<EnemyHealth>();
        health.spawner = this;
        health.enemyType = enemyType;
        //health.spawnPosition = spawnPos;
    }

    private Transform[] GetPatrolPoints(int enemyType)
    {
        switch (enemyType)
        {
            case 1: return patrolPoints_Enemy1;
            case 2: return patrolPoints_Enemy2;
            case 3: return patrolPoints_Enemy3;
            case 4: return patrolPoints_Enemy4;
            case 5: return patrolPoints_Enemy5;
            default: return new Transform[0];
        }
    }
}
