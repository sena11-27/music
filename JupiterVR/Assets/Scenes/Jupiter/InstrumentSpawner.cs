using UnityEngine;
using System.Collections.Generic;

public class InstrumentSpawner : MonoBehaviour
{
    [Header("参照")]
    public AudioSpectrumManager audioManager;
    public JupiterSceneDirector sceneDirector;

    [Header("生成するプレハブ")]
    public GameObject cubePrefab;
    public GameObject spherePrefab;

    [Header("生成設定")]
    public float spawnDistance = 100f;

    [Header("出現範囲の制御")]
    [Range(0f, 180f)] public float spawnFieldOfView = 160f;
    public float[] spawnHeightLevels = new float[] { -5f, 0f, 5f };


    private float currentMinInterval;
    private float currentMaxInterval;

    public void UpdateSpawnIntervals(float min, float max)
    {
        this.currentMinInterval = min;
        this.currentMaxInterval = max;
        Debug.Log($"Spawn intervals updated: Min={min}, Max={max}");
    }

    private float spawnTimer;

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsReady) return;
        if (audioManager == null || sceneDirector == null) return;

        if (GameManager.IsPaused) return;

        float loudness = Mathf.Clamp01(audioManager.overallLoudness * 5000f) ;

        float currentInterval = Mathf.Lerp(currentMaxInterval, currentMinInterval, loudness);

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= currentInterval)
        {
            SpawnInstrument();
            spawnTimer = 0;
        }
    }

    void SpawnInstrument()
    {
        if (GameManager.IsPaused) return;
        GameObject prefabToSpawn = GetInstrumentPrefab();
        if (prefabToSpawn == null) return;

        Vector3 spawnPosition;
        int currentPhase = sceneDirector.GetCurrentPhase();
        Transform player = sceneDirector.playerTransform;

        if (currentPhase == 1)
        {
            float randomAngle = Random.Range(-spawnFieldOfView / 2, spawnFieldOfView / 2);
            Quaternion spawnRotation = Quaternion.Euler(0, player.eulerAngles.y + randomAngle, 0);
            spawnPosition = player.position + (spawnRotation * Vector3.forward * spawnDistance);
            spawnPosition.y = spawnHeightLevels[Random.Range(0, spawnHeightLevels.Length)];
        }
        else if (currentPhase == 2 || currentPhase == 3)
        {
            float x = Random.Range(-20f, 20f);
            float y = Random.Range(-10f, 10f);
            float z = Random.Range(30f, 50f);
            spawnPosition = player.TransformPoint(new Vector3(x, y, z));
        }
        else 
        {
            float orbitSpeed = sceneDirector.phase4_orbitSpeed;
            float radiusX = sceneDirector.phase4_orbitRadiusX;
            float radiusZ = sceneDirector.phase4_orbitRadiusZ;
            float phase4StartTime = sceneDirector.phase4StartTime; 
            Transform jupiter = sceneDirector.jupiterTransform;

            float futureTime = (Time.time + Random.Range(2.0f, 4.0f)) - phase4StartTime;
            float orbitProgress = futureTime * orbitSpeed * Mathf.Deg2Rad;
            float x = Mathf.Sin(orbitProgress) * radiusX;
            float z = Mathf.Cos(orbitProgress) * radiusZ;

            Vector3 randomOffset = Random.insideUnitSphere * 15f;
            spawnPosition = jupiter.position + new Vector3(x, 0, z) + randomOffset;
        }

        GameObject spawnedObject = Instantiate(prefabToSpawn, spawnPosition, Random.rotation);
        var mover = spawnedObject.AddComponent<InstrumentMover>();

        if (currentPhase != 1)
        {
            mover.enabled = false;
        }
    }

    GameObject GetInstrumentPrefab()
    {
        if (Random.value > 0.5f)
        {
            return cubePrefab;
        }
        else
        {
            return spherePrefab;
        }
    }
}