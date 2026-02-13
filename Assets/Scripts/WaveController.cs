using UnityEngine;

public class WaveController : MonoBehaviour
{
    public Transform[] spawnPoint;

    private Wave wave;
    private int SpawnEnemies = 0;
    private float nextSpawnTime = 0;


    public void ChangeWave(Wave wave)
    {
        this.wave = wave;
        SpawnEnemies = 0;
        nextSpawnTime = Time.time;
    }

    public bool IsComplete()
    { 
        return SpawnEnemies >= wave.enemyCount;
    
    }



    void Update()
    {
        float t = Time.time;
        if (SpawnEnemies < wave.enemyCount && t > nextSpawnTime)
        {
            Spawn();
            SpawnEnemies++;
            nextSpawnTime = t + wave.spawnInterval;
        }
    }


    void Spawn()
    {
        int enemyIndex = Random.Range(0, wave.enemyPrefebs.Length);
        int pointIndex = Random.Range(0, spawnPoint.Length);

        var prefab = wave.enemyPrefebs[enemyIndex];
        var point = spawnPoint[pointIndex];

        Instantiate(prefab, point.position, Quaternion.Euler(0, 180, 0));

        
    
    }

}
