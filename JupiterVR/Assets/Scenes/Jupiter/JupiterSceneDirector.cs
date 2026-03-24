using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class JupiterSceneDirector : MonoBehaviour
{
    [Header("このシーンの主要な役者たち")]
    public InstrumentSpawner spawner;
    public Transform playerTransform;
    public Light jupiterLight;
    public Conductor conductor;
    public VisualsManager visualsManager;
    public AudioSpectrumManager audioManager;


    [Header("★UI参照")]
    public Button pauseButton;
    public Button skipButton;
    public TextMeshProUGUI pauseButtonText;

    [Header("演出のタイミング（秒）")]
    public float phase2StartTime = 95.0f;
    public float phase3StartTime = 145.0f;
    public float phase4StartTime = 175.0f;
    public float endOfMusicTime = 250.0f;

    private int currentPhase = 1;
    private AudioSource musicSource;


    [Header("第2幕の設定")]
    public float phase2_glideSpeed = 5.0f;

    [Header("第3幕：軌道へのアプローチ")]
    public float phase3_approachSpeed = 0.1f;

    [Header("第4幕の設定")]
    public Transform jupiterTransform; 
    public float phase4_orbitSpeed = 10.0f;
    public float phase4_orbitRadiusX = 90.0f; 
    public float phase4_orbitRadiusZ = 60.0f;

    [Header("★各フェーズのオブジェクト生成設定")]
    [Tooltip("第1幕での、オブジェクト生成の最小間隔")]
    public float phase1_MinInterval = 0.2f;
    [Tooltip("第1幕での、オブジェクト生成の最大間隔")]
    public float phase1_MaxInterval = 2.0f;

    [Tooltip("第2幕での、オブジェクト生成の最小間隔")]
    public float phase2_MinInterval = 1.0f;
    [Tooltip("第2幕での、オブジェクト生成の最大間隔")]
    public float phase2_MaxInterval = 3.0f;

    [Tooltip("第3幕・第4幕での、オブジェクト生成の最小間隔")]
    public float phase3_4_MinInterval = 0.1f;
    [Tooltip("第3幕・第4幕での、オブジェクト生成の最大間隔")]
    public float phase3_4_MaxInterval = 1.5f;

    void Start()
    {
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

        if (spawner != null)
        {
            spawner.UpdateSpawnIntervals(phase1_MinInterval, phase1_MaxInterval);
        }

        if (conductor != null)
        {
           
            conductor.batonHand = playerTransform.Find("OVRCameraRig/TrackingSpace/RightHandAnchor");
            conductor.musicSource = this.musicSource;
        }

        if (visualsManager != null)
        {
            
            visualsManager.audioManager = FindObjectOfType<AudioSpectrumManager>();
        }



    }

    void Update()
    {

        if (GameManager.IsPaused) return;
        if (currentPhase == 1 && musicSource.time >= phase2StartTime) TransitionToPhase(2);
        else if (currentPhase == 2 && musicSource.time >= phase3StartTime) TransitionToPhase(3);
        else if (currentPhase == 3 && musicSource.time >= phase4StartTime) TransitionToPhase(4);
        else if (currentPhase == 4 && musicSource.time >= endOfMusicTime) TransitionToPhase(5);
        int newPhase = GetCurrentPhase(); 
        if (newPhase != currentPhase)
        {
            
            if (newPhase == 5)
            {
                
                GameManager.Instance.SkipToNextTrack();

                
                return;
            }

           
            TransitionToPhase(newPhase);
        }


        if (currentPhase == 2)
            {
                
                Vector3 targetDirection = (jupiterTransform.position - playerTransform.position).normalized;
                playerTransform.position += targetDirection * phase2_glideSpeed * Time.deltaTime;
                Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
                playerTransform.rotation = Quaternion.Slerp(playerTransform.rotation, targetRotation, Time.deltaTime * 1.0f);
            }
            else if (currentPhase == 3)
            {
                
                Vector3 phase4_startPoint = GetOrbitPosition(phase4StartTime); 
                playerTransform.position = Vector3.Lerp(playerTransform.position, phase4_startPoint, phase3_approachSpeed * Time.deltaTime);
                Quaternion targetRotation = Quaternion.LookRotation(phase4_startPoint - playerTransform.position);
                playerTransform.rotation = Quaternion.Slerp(playerTransform.rotation, targetRotation, Time.deltaTime * 1.0f);
            }
            else if (currentPhase == 4)
            {
                
                playerTransform.position = GetOrbitPosition(musicSource.time);
                playerTransform.LookAt(jupiterTransform);
            }



            if (currentPhase != 1 && jupiterLight != null)
            {
                
                jupiterLight.transform.position = playerTransform.position + Vector3.up * 10f;
                
                jupiterLight.transform.LookAt(jupiterTransform.position);
            }
    }

    public void TransitionToPhase(int phase)
    {
        currentPhase = phase;
        Debug.Log("Transitioning to Phase " + phase);

        
        foreach (var mover in FindObjectsOfType<InstrumentMover>())
        {
            Destroy(mover.gameObject);
        }

        if (phase == 2)
        {
            foreach (var mover in FindObjectsOfType<InstrumentMover>())
            {
                
                mover.enabled = false; 
            }
        }
        else if (phase == 3)
        {
           
            if (spawner != null) spawner.UpdateSpawnIntervals(phase3_4_MinInterval, phase3_4_MaxInterval);
        }
        else if (phase == 4)
        {
           
            if (spawner != null) spawner.UpdateSpawnIntervals(phase3_4_MinInterval, phase3_4_MaxInterval);


        }
        if (phase == 4)
        {
            Invoke("GoToNextSong", endOfMusicTime - phase4StartTime);
        }
        

    }

    Vector3 GetOrbitPosition(float time)
    {
        float orbitProgress = (time - phase4StartTime) * phase4_orbitSpeed * Mathf.Deg2Rad;
        float x = Mathf.Sin(orbitProgress) * phase4_orbitRadiusX;
        float z = Mathf.Cos(orbitProgress) * phase4_orbitRadiusZ;
        return jupiterTransform.position + new Vector3(x, 0, z);
    }


    public int GetCurrentPhase()
    {
        if (musicSource == null) return 1;
        float time = musicSource.time;

        if (time < phase2StartTime) return 1;
        if (time < phase3StartTime) return 2;
        if (time < phase4StartTime) return 3;
        if (time < endOfMusicTime) return 4;

        
        return 5;
    }
}