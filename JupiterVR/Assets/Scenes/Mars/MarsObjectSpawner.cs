using UnityEngine;
using System.Collections.Generic;

public class MarsObjectSpawner : MonoBehaviour
{
    [Header("参照")]
    public AudioSpectrumManager audioManager;
    public MarsSceneDirector director;
    public Transform playerTransform;
    

    [Header("生成するプレハブ")]
    public GameObject cubePrefab;
    public GameObject spherePrefab;

    [Header("生成設定")]
    public float spawnInterval = 0.5f;
    public float phase1_SpawnDistance = 150f;
    public float phase3_SpawnRadius = 80f;

    private float spawnTimer;

    void Update()
    {
        if (GameManager.IsPaused || audioManager == null || director == null) return;

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            SpawnObject();
            spawnTimer = 0;
        }
    }

    void SpawnObject()
    {
        GameObject prefabToSpawn = (Random.value > 0.5f) ? cubePrefab : spherePrefab;
        if (prefabToSpawn == null) return;

        Vector3 spawnPosition;
        int currentPhase = director.GetCurrentPhase();

        // --- ★★★ フェーズに応じて、生成位置のルールを変える ★★★ ---
        if (currentPhase == 1 || currentPhase == 2)
        {
            // 第1幕：プレイヤーの前方遠くに、帯状に生成
            float x = Random.Range(-80f, 80f);
            float y = Random.Range(-40f, 40f);
            spawnPosition = playerTransform.TransformPoint(new Vector3(x, y, phase1_SpawnDistance));
        }
        else if (currentPhase == 3)
        {
            // 第3幕：火星の周囲に、球状に生成
            if (director.marsTransform == null) return;
            spawnPosition = director.marsTransform.position + (Random.insideUnitSphere * phase3_SpawnRadius);
        }
        else
        {
            // それ以外のフェーズでは、生成しない
            return;
        }

        GameObject spawnedObject = Instantiate(prefabToSpawn, spawnPosition, Random.rotation);
        var marsObject = spawnedObject.AddComponent<MarsObject>();
        marsObject.Initialize(currentPhase, this.director);
    }
}