using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MarsSceneDirector : MonoBehaviour
{
    [Header("コア参照オブジェクト")]
    public AudioSpectrumManager audioManager;
    public Transform playerTransform; 
    public MarsConductor conductor;
    public InstrumentSpawner objectSpawner; 
    public PlayerSpaceship spaceship;
    public Light MarsLight;

    [Header("このシーンの特別な役者たち")]
    public GameObject cockpitObject;
    public GameObject asteroidSpawner;
    public Transform marsTransform;

    [Header("スカイボックス設定")]
    [Tooltip("このシーンで使う、調整可能なスカイボックスマテリアル")]
    public Material sceneSkybox;

    [Header("フェーズごとのスカイボックスの色")]
    public Color phase1_SkyColor = Color.white;
    public Color phase2_SkyColor = new Color(1.0f, 0.8f, 0.5f); 
    public Color phase3_SkyColor = new Color(1.0f, 0.5f, 0.5f); 
    public Color phase4_SkyColor = Color.red;

    [Header("演出のタイミング（秒）")]
    public float phase2_StartTime = 82f; 
    public float phase3_StartTime = 138f;
    public float phase4_StartTime = 195f;
    public float endOfMusicTime = 208f; 

    private int currentPhase = 0;
    private AudioSource musicSource;
    private Material skyboxInstance;

    [Header("★UI参照")]
    public Button pauseButton;
    public Button skipButton;
    public TextMeshProUGUI pauseButtonText;

    void Start()
    {
        if (GameManager.Instance != null) musicSource = GameManager.Instance.musicSource;

        TextMeshProUGUI pauseButtonText = pauseButton.GetComponentInChildren<TextMeshProUGUI>();

        pauseButton.onClick.AddListener(() => {
            GameManager.Instance.TogglePause();
            if (pauseButtonText != null) pauseButtonText.text = GameManager.IsPaused ? "Start" : "Pause";
        });
        skipButton.onClick.AddListener(() => GameManager.Instance.SkipToNextTrack());

        skyboxInstance = new Material(sceneSkybox);
        RenderSettings.skybox = skyboxInstance;

        
     
        TransitionToPhase(GetCurrentPhase());
    }

    void Update()
    {
        if (GameManager.IsPaused || musicSource == null) return;

        int newPhase = GetCurrentPhase();
        if (newPhase != currentPhase)
        {
            TransitionToPhase(newPhase);
        }

        
        if (currentPhase == 1 || currentPhase == 2)
        {
            
            float speedBoost = MarsConductor.CurrentConductingIntensity * 20f;
            playerTransform.position += Vector3.forward * (10f + speedBoost) * Time.deltaTime;
        }
        else if (currentPhase == 3)
        {
           
            if (marsTransform != null)
            {
                playerTransform.RotateAround(marsTransform.position, Vector3.up, 2f * Time.deltaTime);
                playerTransform.LookAt(marsTransform);
            }
        }
        else if (currentPhase == 4)
        {
            
            if (marsTransform != null)
            {
                Vector3 directionToMars = (marsTransform.position - playerTransform.position).normalized;
                playerTransform.position += directionToMars * 50f * Time.deltaTime;
            }
        }

        if (MarsLight != null)
        {
            
            MarsLight.transform.position = playerTransform.position + Vector3. up *1f;
           
            MarsLight.transform.LookAt(marsTransform.position);
        }
    }

    void TransitionToPhase(int phase)
    {
        currentPhase = phase;
        Debug.Log("Transitioning to Mars' Phase " + phase);

       
        cockpitObject?.SetActive(phase < 4); 
        asteroidSpawner?.SetActive(phase == 2);
        objectSpawner?.gameObject.SetActive(phase == 1 || phase == 3);

        
        Color targetColor = Color.white;
        switch (phase)
        {
            case 1: targetColor = phase1_SkyColor; break;
            case 2: targetColor = phase2_SkyColor; break;
            case 3: targetColor = phase3_SkyColor; break;
            case 4: targetColor = phase4_SkyColor; break;
        }
        if (skyboxInstance != null) skyboxInstance.SetColor("_TintColor", targetColor);

       
        if (phase == 4)
        {
            Invoke("GoToNextSong", endOfMusicTime - phase4_StartTime);
        }

        if (MarsLight != null)
        {
            
            MarsLight.transform.position = playerTransform.position + Vector3.up * 10f;
            
            MarsLight.transform.LookAt(playerTransform.position);
        }
    }

    void GoToNextSong() { GameManager.Instance.SkipToNextTrack(); }

    public int GetCurrentPhase()
    {
        if (musicSource == null) return 1;
        float time = musicSource.time;
        if (time < phase2_StartTime) return 1;
        if (time < phase3_StartTime) return 2;
        if (time < phase4_StartTime) return 3;
        return 4;
    }
}