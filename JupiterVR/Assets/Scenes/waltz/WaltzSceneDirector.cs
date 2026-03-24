using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class WaltzSceneDirector : MonoBehaviour
{
    [Header("コア参照")]
    public Transform playerTransform; 
    public WaltzConductor conductor;

    [Header("孵化させる楽器")]
    public GameObject violinPrefab;
    public GameObject flutePrefab;
    public GameObject harpPrefab;

    [Header("演出のタイミング（秒）")]
    public float phase2_StartTime = 52f;
    public float phase3_StartTime = 90f;
    public float phase4_StartTime = 223f;
    public float phase5_StartTime = 313f;

    [Header("★UI参照")]
    public Button pauseButton;
    public Button skipButton;
    public TextMeshProUGUI pauseButtonText;

    private int currentPhase = 0;
    private AudioSource musicSource;
    private List<WaltzObject> allWaltzObjects = new List<WaltzObject>();

    void Start()
    {
        if (GameManager.Instance != null)
        {
            musicSource = GameManager.Instance.musicSource;
        }

        if (GameManager.Instance != null) musicSource = GameManager.Instance.musicSource;

        allWaltzObjects.AddRange(FindObjectsOfType<WaltzObject>());

        TextMeshProUGUI pauseButtonText = pauseButton.GetComponentInChildren<TextMeshProUGUI>();

        pauseButton.onClick.AddListener(() => {
            GameManager.Instance.TogglePause();
            if (pauseButtonText != null) pauseButtonText.text = GameManager.IsPaused ? "Start" : "Pause";
        });
        skipButton.onClick.AddListener(() => GameManager.Instance.SkipToNextTrack());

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
    }

    void TransitionToPhase(int phase)
    {
        currentPhase = phase;
        Debug.Log("Transitioning to Waltz's Phase " + phase);

        foreach (var obj in allWaltzObjects)
        {
            if (obj != null) obj.SetPhase(phase);
        }

        if (phase == 3 || phase == 5)
        {
            List<GameObject> instrumentsToHatch = new List<GameObject> { violinPrefab, flutePrefab, harpPrefab };
            int hatchCount = (phase == 5) ? allWaltzObjects.Count : 3; 
            for (int i = 0; i < hatchCount; i++)
            {
                if (i < allWaltzObjects.Count && i < instrumentsToHatch.Count)
                {
                    allWaltzObjects[i]?.Hatch(instrumentsToHatch[i]);
                }
            }
        }
    }

    public　int GetCurrentPhase()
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