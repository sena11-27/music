// 【フィンランディア専用】FinlandiaDrifterSpawner.cs
using UnityEngine;

public class FinlandiaDrifterSpawner : MonoBehaviour
{
    [Header("参照")]
    public AudioSpectrumManager audioManager;
    public Transform playerTransform;
    public GameObject[] driftingObjectPrefabs; // 漂流させるプレハブ（立方体、球体など）

    [Header("生成設定")]
    public float spawnInterval = 1.0f; // 1秒に1個、生成
    public float spawnRadius = 60f; // プレイヤーの周囲80mの範囲

    private float spawnTimer;

    void Update()
    {
        if (GameManager.IsPaused) return;
        if (audioManager == null || playerTransform == null) return;

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            SpawnDrifter();
            spawnTimer = 0;
        }
    }

    void SpawnDrifter()
    {
        if (driftingObjectPrefabs.Length == 0) return;

        // --- ★★★ ここからが、新しい、Y軸固定の生成ロジック ★★★ ---

        // 1. プレイヤーの周囲、半径(spawnRadius)の「水平な円」の中の、ランダムな点を計算
        //    (insideUnitSphereではなく、insideUnitCircleを使うのがポイント！)
        Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;

        // 2. プレイヤーの現在のX,Z座標に、そのランダムな点を足し合わせる
        //    高さ（Y）は、ひとまずプレイヤーと同じ高さにしておく
        Vector3 spawnPosition = new Vector3(randomCircle.x, 0, randomCircle.y) + playerTransform.position;

        // 3. 最後に、Y座標を、あなたの指定した「-13」に、強制的に固定する！
        spawnPosition.y =   -1f;

        // -----------------------------------------------------------

        GameObject prefabToSpawn = driftingObjectPrefabs[Random.Range(0, driftingObjectPrefabs.Length)];
        GameObject drifter = Instantiate(prefabToSpawn, spawnPosition, Random.rotation);

        drifter.AddComponent<DriftingObject>();
    }
}