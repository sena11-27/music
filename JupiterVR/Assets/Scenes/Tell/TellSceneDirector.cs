using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class PhaseVisualProfile
{
    [Tooltip("このフェーズでの、オブジェクトの基本色")]
    public Color baseObjectColor = Color.black;
    [Tooltip("このフェーズで、音楽が最大音量の時の、オブジェクトの輝く色")]
    public Color peakObjectColor = Color.white;
    [Tooltip("このフェーズでの、オブジェクトの輝きの感度")]
    public float objectGlowSensitivity = 8000f;
}

public class  TellSceneDirector : MonoBehaviour
{

    public static Color CurrentTargetColor { get; private set; }

    

    [Header("★UI参照")]
    public Button pauseButton;
    public Button skipButton;
    public TextMeshProUGUI pauseButtonText;

    [Header("参照")]
    public AudioSpectrumManager audioManager;
    public Canvas hudCanvas;

    [Header("スカイボックス・マテリアル")]
    public Material phase1_Skybox; 
    public Material phase2_Skybox; 
    public Material phase3_Skybox; 
    public Material phase4_Skybox; 
    public Material phase5_Skybox; 
    public Material phase6_Skybox; 
    public Material phase7_Skybox; 

    [Header("★スカイボックスの遷移設定")]
    [Tooltip("スカイボックスが切り替わるのにかかる時間（秒）")]
    public float skyboxTransitionDuration = 3.0f;
    private Material transitionSkybox; 
    private float transitionTimer;
    private bool isTransitioning = false;

    [Header("演出のタイミング（秒）")]
    public float phase2_StartTime = 68f;  
    public float phase3_StartTime = 182f; 
    public float phase4_StartTime = 240f; 
    public float phase5_StartTime = 315f; 
    public float phase6_StartTime = 354f; 
    public float phase7_StartTime = 500f;  

    [Header("★各フェーズのビジュアル設定")]
    public PhaseVisualProfile[] phaseProfiles = new PhaseVisualProfile[7];
    private Material skyboxMaterialInstance;

    private int currentPhase = 0;
    private AudioSource musicSource;

    void Start()
    {

        if (GameManager.Instance != null)
        {
            musicSource = GameManager.Instance.musicSource;
        }

        if (GameManager.Instance == null || !GameManager.Instance.IsReady)
        {
            Debug.LogError("GameManagerが見つからないか、まだ準備ができていません！");
            return;
        }

        musicSource = GameManager.Instance.musicSource;
        TextMeshProUGUI pauseButtonText = pauseButton.GetComponentInChildren<TextMeshProUGUI>();

        pauseButton.onClick.AddListener(() => {
            GameManager.Instance.TogglePause();
            if (pauseButtonText != null) pauseButtonText.text = GameManager.IsPaused ? "Start" : "Pause";
        });
        skipButton.onClick.AddListener(() => GameManager.Instance.SkipToNextTrack());

        TransitionToPhase(GetCurrentPhase(), true);



    }

    void Update()
    {
        if (GameManager.IsPaused || musicSource == null) return;

        
        int newPhase = GetCurrentPhase();
        if (newPhase != currentPhase)
        {
            TransitionToPhase(newPhase, false); 
        }

        

        PhaseVisualProfile currentProfile = phaseProfiles[currentPhase - 1];

        
        float loudness = audioManager.overallLoudness;

       
        float objectGlow = Mathf.Clamp01(loudness * currentProfile.objectGlowSensitivity);
        Color finalObjectColor = Color.Lerp(currentProfile.baseObjectColor, currentProfile.peakObjectColor, objectGlow);
        CurrentTargetColor = finalObjectColor; 

    }

    void TransitionToPhase(int phase, bool instant = false)
    {
        if (currentPhase == phase && !instant) return;
        currentPhase = phase;

        Debug.Log("Transitioning to Tell's Phase " + phase);

        
        Material targetSkybox = GetSkyboxForPhase(phase);

        if (instant)
        {
            
            RenderSettings.skybox = targetSkybox;
        }
        else
        {
            
            transitionSkybox = new Material(RenderSettings.skybox);
            RenderSettings.skybox = transitionSkybox;

            
            RenderSettings.skybox = targetSkybox;

         
            transitionTimer = 0f;
            isTransitioning = true;
        }
    }

   
    Material GetSkyboxForPhase(int phase)
    {
        switch (phase)
        {
            case 1: return phase1_Skybox;
            case 2: return phase2_Skybox;
            case 3: return phase3_Skybox;
            case 4: return phase4_Skybox;
            case 5: return phase5_Skybox;
            case 6: return phase6_Skybox;
            case 7: return phase7_Skybox;
            default: return phase1_Skybox;
        }
    }


    public int GetCurrentPhase()
    {
        float time = musicSource.time;
        if (time < phase2_StartTime) return 1;
        if (time < phase3_StartTime) return 2;
        if (time < phase4_StartTime) return 3;
        if (time < phase5_StartTime) return 4;
        if (time < phase6_StartTime) return 5;
        if (time < phase7_StartTime) return 6;
        return 7; 
    }
}