using UnityEngine;
using UnityEngine.UI; 
using TMPro; 

public class VRButton : MonoBehaviour
{
    public enum ButtonType
    {
        Pause,
        Skip,
        Back, 
        Like  
    }
    public ButtonType buttonType;

   
    private bool canBePressed = true;
    private float cooldownDuration = 3.0f; 
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerHand"))
        {
           
            if (GameManager.Instance != null && GameManager.IsUiInteractable)
            {
                Debug.Log(gameObject.name + " was touched, sending command to GameManager.");

                switch (buttonType)
                {
                    case ButtonType.Pause:
                        GameManager.Instance.TogglePause();
                        break;
                    case ButtonType.Skip:
                        GameManager.Instance.SkipToNextTrack();
                        break;
                    case ButtonType.Back:
                        GameManager.Instance.BackToPreviousTrack();
                        break;
                    case ButtonType.Like:
                        GameManager.Instance.ToggleLikeForCurrentSong();
                        break;
                }
            }
        }
    }

    void Update()
    {
        if (buttonType == ButtonType.Like)
        {
            Image likeButtonImage = GetComponent<Image>();
            if (likeButtonImage != null && GameManager.Instance != null && GameManager.Instance.musicSource.clip != null)
            {
                bool isLiked = GameManager.Instance.IsSongLiked(GameManager.Instance.musicSource.clip);
                likeButtonImage.color = isLiked ? Color.red : Color.gray;
            }
        }

   
        if (buttonType == ButtonType.Pause)
        {
            TextMeshProUGUI pauseText = GetComponentInChildren<TextMeshProUGUI>();
            if (pauseText != null && GameManager.Instance != null)
            {
                pauseText.text = GameManager.IsPaused ? " Start" : "Pause";
            }
        }
    }
}