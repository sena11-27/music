// 【最終版・5幕構成】FinlandiaDirector.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FinlandiaDirector : MonoBehaviour
{
    [Header("コア参照")]
    public AudioSpectrumManager audioManager;
    public FinlandiaEnemySpawner enemySpawner; // 敵船の司令塔

    [Header("海と空の役者たち")]
    public Light sun;
    public Material skyboxMaterialInstance;

    [Header("演出のタイミング（秒）")]
    public float phase2_StartTime = 70.0f;
    public float phase3_StartTime = 189.0f;
    public float phase4_StartTime = 346.0f;
    public float phase5_StartTime = 452.0f;

    [Header("★UI参照")]
    public Button pauseButton;
    public Button skipButton;
    public TextMeshProUGUI pauseButtonText;

    [Header("★フェーズごとの色彩設定")]
    public Color phase1_SkyColor = Color.gray;
    public Color phase2_SkyColor = Color.white;
    public Color phase3_SkyColor = new Color(1f, 0.7f, 0.6f); // 夕焼け
    public Color phase4_SkyColor = Color.white;
    public Color phase5_SkyColor = new Color(1f, 0.7f, 0.6f); // 夕焼け

    private int currentPhase = 0;
    private AudioSource musicSource;

    void Start()
    {
        if (GameManager.Instance != null) musicSource = GameManager.Instance.musicSource;
        skyboxMaterialInstance = new Material(RenderSettings.skybox);
        RenderSettings.skybox = skyboxMaterialInstance;

        TextMeshProUGUI pauseButtonText = pauseButton.GetComponentInChildren<TextMeshProUGUI>();

        pauseButton.onClick.AddListener(() => {
            GameManager.Instance.TogglePause();
            if (pauseButtonText != null) pauseButtonText.text = GameManager.IsPaused ? "Start" : "Pause";
        });
        skipButton.onClick.AddListener(() => GameManager.Instance.SkipToNextTrack());
    }

    void Update()
    {
        if (GameManager.IsPaused || musicSource == null) return;

        int newPhase = GetCurrentPhase();
        if (newPhase != currentPhase)
        {
            TransitionToPhase(newPhase);
        }
    }

    void TransitionToPhase(int phase)
    {
        currentPhase = phase;
        Debug.Log("Transitioning to Finlandia's Phase " + phase);
        Color targetSkyColor = Color.white;

        if (phase != 1)
        {
            // 【第3幕と第5幕】：敵船の司令塔（Spawner）を、目覚めさせる！
            if (enemySpawner != null)
            {
                enemySpawner.gameObject.SetActive(true);
            }
        }
        else
        {
            // 【それ以外の幕】：司令塔を、静かに眠らせておく
            if (enemySpawner != null)
            {
                enemySpawner.gameObject.SetActive(false);
            }
        }

        switch (phase)
        {
            case 1: // 少し強い波
                targetSkyColor = phase1_SkyColor;
                // suimonoModule.waveHeight = 1.5f;
                if (sun != null) sun.intensity = 1.0f;
                break;

            case 2: // 穏やかな波、空も明るく
            case 4: // フェーズ4も、2と同じ
                targetSkyColor = phase2_SkyColor;
                // suimonoModule.waveHeight = 0.5f;
                if (sun != null) sun.intensity = 1.5f;
                break;

            case 3: // 激しい戦い
            case 5: // フェーズ5も、3と同じ
                targetSkyColor = phase3_SkyColor;
                if (sun != null) sun.color = new Color(1f, 0.7f, 0.6f); 
                break;
        }

        if (sun != null) sun.color = targetSkyColor;
        if (skyboxMaterialInstance != null) // skyboxMaterial ではなく、コピーの方
        {
            skyboxMaterialInstance.SetColor("_TintColor", targetSkyColor);
        }
    }

    int GetCurrentPhase()
    {
        if (musicSource == null) return 1;
        float time = musicSource.time;
        if (time < phase2_StartTime) return 1;
        if (time < phase3_StartTime) return 2;
        if (time < phase4_StartTime) return 3;
        if (time < phase5_StartTime) return 4;
        return 5;
    }
}