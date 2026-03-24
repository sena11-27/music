
using UnityEngine;

public class DriftingObject : MonoBehaviour
{
    private AudioSpectrumManager audioManager;
    private Material objectMaterialInstance;
    private Vector3 initialScale;

    
    [Header("色彩設定")]
    [Tooltip("通常時の、静かな基本色")]
    [ColorUsage(true, true)] 
    public Color baseColor = new Color(0.2f, 0.3f, 0.4f, 0.5f);

    [Tooltip("音楽のビートに合わせて輝く、脈動の色")]
    [ColorUsage(true, true)]
    public Color beatColor = new Color(0.5f, 0.8f, 1f, 0.7f);

    [Tooltip("指揮に合わせて輝く、ピークの色")]
    [ColorUsage(true, true)]
    public Color conductColor = Color.white;

    [Tooltip("色の変化の滑らかさ")]
    public float colorChangeSpeed = 5.0f;

    void Start()
    {
        audioManager = FindObjectOfType<AudioSpectrumManager>();
        initialScale = transform.localScale;

        var renderer = GetComponentInChildren<Renderer>();
        if (renderer != null)
        {
            objectMaterialInstance = renderer.material;
            
            objectMaterialInstance.color = baseColor;
        }

        
        var rb = gameObject.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.drag = 0.5f;

        Destroy(gameObject, 30f);
    }

    void Update()
    {
        if (GameManager.IsPaused || audioManager == null || objectMaterialInstance == null) return;

        float beat = Mathf.Clamp01(audioManager.beatValue * 10f);
        transform.localScale = Vector3.Lerp(transform.localScale, initialScale * (1f + beat * 0.5f), Time.deltaTime * 10f);

        float conductingIntensity = FinlandiaConductor.CurrentConductingIntensity;

        float beatIntensity = beat;

        Color targetColor = Color.Lerp(baseColor, beatColor, beatIntensity);

        targetColor += conductColor * conductingIntensity;

        objectMaterialInstance.color = Color.Lerp(objectMaterialInstance.color, targetColor, Time.deltaTime * colorChangeSpeed);
    }
}