using UnityEngine;

public class FinlandiaEnemySpawner : MonoBehaviour
{
    [Header("参照")]
    public GameObject enemyShipPrefab;
    public Transform playerTransform; 

    [Header("生成設定")]
    public float spawnInterval = 15f;
    public float spawnDistance = 300f;
    public float spawnWidth = 100f;

    private float spawnTimer;

    void OnEnable()
    {
        spawnTimer = spawnInterval;
    }

    void Update()
    {
        if (GameManager.IsPaused) return;

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            SpawnEnemy();
            spawnTimer = 0;
        }
    }

    void SpawnEnemy()
    {
        if (playerTransform == null) return;

        // (生成位置の計算は、あなたのコードで完璧です)
        float randomX = Random.Range(-spawnWidth, spawnWidth);
        Vector3 spawnPos = playerTransform.position + (playerTransform.forward * spawnDistance) + (playerTransform.right * randomX);

        
        Quaternion targetRotation = Quaternion.LookRotation(playerTransform.position - spawnPos);

        // 2. その向きから、X軸とZ軸の回転（傾き）を、強制的にゼロにする！
        //    これにより、船がひっくり返る可能性を、完全に排除する
        targetRotation.eulerAngles = new Vector3(0, 0, 0);

        // 3. 計算した、安全で、水平な向きで、敵船を生成する
        Instantiate(enemyShipPrefab, spawnPos, targetRotation);
    }
}