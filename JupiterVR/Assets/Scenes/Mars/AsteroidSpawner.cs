using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    [Header("参照")]
    public GameObject[] asteroidPrefabs; // 複数の岩プレハブ
    public Transform playerTransform;

    [Header("生成設定")]
    public float spawnInterval = 0.5f;
    public float spawnDistance = 200f;
    public float spawnAreaWidth = 100f;
    public float spawnAreaHeight = 50f;

    private float spawnTimer;

    void Update()
    {
        if (GameManager.IsPaused || playerTransform == null) return;

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            SpawnAsteroid();
            spawnTimer = 0;
        }
    }

    void SpawnAsteroid()
    {
        if (asteroidPrefabs.Length == 0) return;

        // プレイヤーの前方、遠くの、ランダムな位置を計算
        float x = Random.Range(-spawnAreaWidth, spawnAreaWidth);
        float y = Random.Range(-spawnAreaHeight, spawnAreaHeight);
        Vector3 spawnPos = playerTransform.position + new Vector3(x, y, spawnDistance);

        GameObject prefabToSpawn = asteroidPrefabs[Random.Range(0, asteroidPrefabs.Length)];
        GameObject asteroid = Instantiate(prefabToSpawn, spawnPos, Random.rotation);

        // アステロイドは、その場に留まる（動かさない）
        // 一定時間後に消滅
        Destroy(asteroid, 20f);
    }
}