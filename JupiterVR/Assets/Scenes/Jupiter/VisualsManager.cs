using UnityEngine;

public class VisualsManager : MonoBehaviour
{

    public static Color CurrentTargetColor { get; private set; }

    [Header("参照")]
    public AudioSpectrumManager audioManager;

    [Header("演出モードの切り替え")]
    public VisualizationMode currentMode = VisualizationMode.SimpleGlow;
    public enum VisualizationMode { SimpleGlow, Orchestration }

    [Header("色の設定")]
    public Color baseColor = new Color(0.5f, 0.8f, 1f, 0.5f);

    [Header("Simple Glowモードの設定")]
    public Color simplePeakColor = new Color(1f, 1f, 1f, 0.9f);

    [Header("Orchestrationモードの設定")]
    public Color fluteColor = new Color(0.8f, 1f, 1f, 0.8f);
    public Color stringsColor = new Color(0.6f, 0.8f, 1f, 0.9f);
    public Color brassColor = new Color(1f, 0.9f, 0.6f, 0.9f);


    void Update()
    {
        if (audioManager == null) return;
        Color calculatedColor;
        switch (currentMode)
        {
            case VisualizationMode.SimpleGlow:
                float loudnessGlow = Mathf.Clamp01(audioManager.overallLoudness * 8000f);
                calculatedColor = Color.Lerp(baseColor, simplePeakColor, loudnessGlow);
                break;
            case VisualizationMode.Orchestration:
                calculatedColor = baseColor;
                calculatedColor = Color.Lerp(calculatedColor, fluteColor, Mathf.Clamp01(audioManager.fluteLevel * 800f));
                calculatedColor = Color.Lerp(calculatedColor, stringsColor, Mathf.Clamp01(audioManager.stringsLevel * 600f));
                calculatedColor = Color.Lerp(calculatedColor, brassColor, Mathf.Clamp01(audioManager.hornLevel * 500f));
                calculatedColor = Color.Lerp(calculatedColor, brassColor, Mathf.Clamp01(audioManager.trumpetLevel * 700f));
                break;
            default:
                calculatedColor = baseColor;
                break;
        }

    }
}