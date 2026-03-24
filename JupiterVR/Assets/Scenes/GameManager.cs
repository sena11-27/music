
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static bool IsUiInteractable { get; private set; } = true;
    private float uiCooldown = 2.0f;

    public static GameManager Instance { get; private set; }

    public bool IsReady { get; private set; } = false;

    private List<AudioClip> likedSongs = new List<AudioClip>();

    [Header("プレイリスト")]
    public SongSceneProfile[] playlist;
    private int currentTrackIndex = 0;

    [Header("コア参照オブジェクト")]
    public Transform playerTransform;

    public AudioSource musicSource { get; private set; }
    public static bool IsPaused { get; private set; }

    public AudioSource GetMusicSource() { return musicSource; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = false;
        }
        
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
        IsReady = true;
    }
    private void ResetUiCooldown()
    {
        IsUiInteractable = true;
    }

    void Start()
    {
        if (playlist.Length > 0)
        {
            LoadAndPlayTrack(currentTrackIndex);
        }
    }

    void Update()
    {
        if (IsPaused || musicSource == null || !musicSource.isPlaying) return;
        if (musicSource.time >= musicSource.clip.length - 0.5f)
        {
            if (!IsInvoking("SkipToNextTrack"))
            {
                Invoke("SkipToNextTrack", 2.0f);
            }
        }
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.N))
        {
            Debug.Log("DEBUG: Skipping to next track by key press!");
            SkipToNextTrack();
        }
#endif
    }

    void LoadAndPlayTrack(int trackIndex)
    {
        if (trackIndex >= playlist.Length)
        {
            Debug.Log("プレイリストが終了しました。");
            return;
        }
        var oldDirector = FindObjectOfType<JupiterSceneDirector>();
        if (oldDirector != null)
        {
            Destroy(oldDirector.gameObject);
        }
        var oldDirector2 = FindObjectOfType<TellSceneDirector>();
        if (oldDirector2 != null)
        {
            Destroy(oldDirector2.gameObject);
        }
        currentTrackIndex = trackIndex;
        SongSceneProfile currentProfile = playlist[trackIndex];


        SceneManager.LoadScene(currentProfile.sceneName);

        musicSource.clip = currentProfile.audioClip;
        musicSource.Play();

        if (trackIndex >= playlist.Length)
        {
            Debug.Log("プレイリストの最後までスキップしました。アプリケーションを終了します。");
            Application.Quit(); 
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; 
#endif
            return;
        }
    }

    public void TogglePause()
    {
        if (!IsUiInteractable) return;
        IsPaused = !IsPaused;
        if (IsPaused) musicSource.Pause();
        else musicSource.UnPause();
        IsUiInteractable = false;
        Invoke("ResetUiCooldown", uiCooldown);
    }



    public void SkipToNextTrack()
    {
        if (!IsUiInteractable) return;

        CancelInvoke("SkipToNextTrack");

        int nextTrackIndex = (currentTrackIndex + 1) % playlist.Length;
        LoadAndPlayTrack(nextTrackIndex);
        IsUiInteractable = false;
        Invoke("ResetUiCooldown", uiCooldown);
    }

    public void BackToPreviousTrack()
    {
        if (!IsUiInteractable) return;

        CancelInvoke("SkipToNextTrack");

        int previousTrackIndex = (currentTrackIndex - 1 + playlist.Length) % playlist.Length;
        LoadAndPlayTrack(previousTrackIndex);

        IsUiInteractable = false;
        Invoke("ResetUiCooldown", uiCooldown);
    }

  

    public void ToggleLikeForCurrentSong()
    {
        if (!IsUiInteractable) return;

        if (musicSource == null || musicSource.clip == null) return;

        AudioClip currentClip = musicSource.clip;

        if (likedSongs.Contains(currentClip))
        {
            likedSongs.Remove(currentClip);
            Debug.Log(currentClip.name + " was un-liked.");
        }
        else
        {
            likedSongs.Add(currentClip);
            Debug.Log(currentClip.name + " was liked!");
        }
        IsUiInteractable = false;
        Invoke("ResetUiCooldown", uiCooldown);

    }
    public bool IsSongLiked(AudioClip clip)
    {
        if (clip == null) return false;
        return likedSongs.Contains(clip);
    }
}