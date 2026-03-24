using UnityEngine;
public class Conductor : MonoBehaviour
{
    public static Color ConductingColor { get; private set; }
    [Header("参照")]
    public AudioSource musicSource;
    public Transform batonHand;
    [Header("指揮の感度設定")]
    public float maxConductingSpeed = 3.0f;
    public float smoothing = 5.0f;

    [Header("宇宙の反応設定")]
    [Tooltip("指揮をしていない時の、星空の通常の色合い")]
    public Color baseSkyColor = Color.white;
    [Tooltip("指揮が最大の時の、星空の輝く色")]
    public Color peakSkyColor = Color.yellow;

   
    [Header("光の大きさの制御")]
    [Tooltip("指揮をしていない時の、光の基本の強さ")]
    public float baseExposure = 1.0f;
    [Tooltip("指揮が最大の時の、光の最大の強さ")]
    public float peakExposure = 1.5f;

    [Header("オブジェクトの色彩設定")]
    [Tooltip("指揮をしていない時の、オブジェクトの基本色")]
    public Color baseObjectColor = Color.cyan;
    [Tooltip("指揮が最大の時の、オブジェクトの輝く色")]
    public Color peakObjectColor = Color.white;
    // ------------------------------------

    private Vector3 previousLocalPosition;
    private float conductingIntensity = 0f;
    private Material skyboxMaterial; 

    void Start()
    {
        if (batonHand != null)
        {
            
            previousLocalPosition = batonHand.localPosition;
        }
        
        skyboxMaterial = RenderSettings.skybox;
    }

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsReady) return;
        if (batonHand == null || musicSource == null || skyboxMaterial == null) return;

        float speed = Vector3.Distance(batonHand.localPosition, previousLocalPosition) / Time.deltaTime;
        previousLocalPosition = batonHand.localPosition;

        float targetIntensity = Mathf.Clamp01(speed / maxConductingSpeed);
        conductingIntensity = Mathf.Lerp(conductingIntensity, targetIntensity, Time.deltaTime * smoothing);

        
        musicSource.volume = 1.0f + (conductingIntensity * 0.2f);

        
        Color currentSkyColor = Color.Lerp(baseSkyColor, peakSkyColor, conductingIntensity);

        
        float currentExposure = Mathf.Lerp(baseExposure, peakExposure, conductingIntensity);

        
        skyboxMaterial.SetColor("_Tint", currentSkyColor);
        skyboxMaterial.SetFloat("_Exposure", currentExposure);
        Color currentObjectColor = Color.Lerp(baseObjectColor, peakObjectColor, conductingIntensity);
        
        ConductingColor = currentObjectColor;
    }
}