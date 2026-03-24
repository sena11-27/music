using UnityEngine;

public class WaltzObject : MonoBehaviour
{
    private AudioSpectrumManager audioManager;
    private Material objectMaterialInstance;
    private Vector3 initialScale;
    private int currentPhase = 1;
    private bool hasHatched = false; 
    private GameObject instrumentInstance;

    [Header("色彩設定")]
    public Color baseColor = Color.cyan;
    public Color peakColor = Color.white;

    [Header("脈動と回転")]
    public float pulseAmount = 1.5f;
    public float maxRotationSpeed = 90.0f;

    void Start()
    {
        audioManager = FindObjectOfType<AudioSpectrumManager>();
        initialScale = transform.localScale;
        var renderer = GetComponent<Renderer>();
        if (renderer != null) objectMaterialInstance = renderer.material;
    }

    public void SetPhase(int phase)
    {
        this.currentPhase = phase;

        if (phase == 4 && hasHatched)
        {
            GetComponent<Renderer>().enabled = true;
            if (instrumentInstance != null) Destroy(instrumentInstance);
            hasHatched = false;
        }
    }

    public void Hatch(GameObject instrumentPrefab)
    {
        if (hasHatched || instrumentPrefab == null) return;

        var renderer = GetComponent<Renderer>();
        if (renderer == null)
        {
            Debug.LogWarning(gameObject.name + "にはRendererがないため、孵化できません。");
            return; 
        }
        hasHatched = true;
        renderer.enabled = false; 

        instrumentInstance = Instantiate(instrumentPrefab, transform.position, Quaternion.identity, transform);
        var dancer = instrumentInstance.AddComponent<WaltzInstrumentDancer>();
        dancer.Initialize(transform);
    }

    void Update()
    {
        if (GameManager.IsPaused || audioManager == null) return;

        if (!hasHatched)
        {
      
            float beat = Mathf.Clamp01(audioManager.beatValue * 20f);
            float targetScale = 1.0f + (beat * (pulseAmount - 1.0f));
            transform.localScale = Vector3.Lerp(transform.localScale, initialScale * targetScale, Time.deltaTime * 5f);

         
            if (objectMaterialInstance != null)
            {
                Color targetColor = Color.Lerp(baseColor, peakColor, WaltzConductor.ConductingIntensity);
                objectMaterialInstance.color = Color.Lerp(objectMaterialInstance.color, targetColor, Time.deltaTime * 5f);
            }

            if (currentPhase >= 2)
            {
                float loudness = Mathf.Clamp01(audioManager.overallLoudness * 5000f);
                transform.Rotate(Vector3.up, loudness * maxRotationSpeed * Time.deltaTime);
            }
        }
    }
}