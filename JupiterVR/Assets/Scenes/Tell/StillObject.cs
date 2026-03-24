using UnityEngine;

public class StillObject : MonoBehaviour
{
    private AudioSpectrumManager audioManager;
    private Material objectMaterialInstance;
    private Color startColor;

    private TellSceneDirector director;
    private Transform playerTransform;
    private Rigidbody rb;
    private Vector3 initialPosition;

    [Header("フェーズ2,6：周回運動の設定")]
    public float orbitSpeed = 5.0f;

    [Header("フェーズ3,5：跳ねる動きの設定")]
    public float bounceHeight = 0.5f;
    public float bounceSpeed = 3.0f;

    [Header("フェーズ4,7：波打つ動きの設定")]
    public float waveAmplitude = 1.0f;
    public float waveSpeed = 2.0f;

    [Header("オブジェクトの種類")]
    public bool isCube = true; 

    [Header("色彩設定")]
    [Tooltip("通常時の、静かな色")]
    public Color baseColor = new Color(0.2f, 0.3f, 0.4f, 0.5f); 
    [Tooltip("音が鳴った時に輝く、ピークの色")]
    public Color peakColor = Color.white;
    [Tooltip("色の変化の滑らかさ")]
    public float colorChangeSpeed = 8.0f;
    [Tooltip("どのくらいの音量で最大に輝くか、感度を調整")]
    public float glowSensitivity = 8000f;

    void Start()
    {
        audioManager = FindObjectOfType<AudioSpectrumManager>();
        var renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            objectMaterialInstance = renderer.material;
            objectMaterialInstance.color = baseColor;
        }

        var rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;

        director = FindObjectOfType<TellSceneDirector>();
        playerTransform = FindObjectOfType<OVRCameraRig>().transform;
        rb = GetComponent<Rigidbody>();
        initialPosition = transform.position;
    }

    void Update()
    {
        if (GameManager.IsPaused || audioManager == null || objectMaterialInstance == null || director == null) return;

        Color targetColor = TellSceneDirector.CurrentTargetColor;

        objectMaterialInstance.color = Color.Lerp(objectMaterialInstance.color, targetColor, Time.deltaTime * 5f);


        if (rb != null && !rb.isKinematic)
        {
            return;
        }

        int currentPhase = director.GetCurrentPhase();

        Vector3 newPosition = initialPosition; 

        switch (currentPhase)
        {
            case 2:
            case 6:
                
                transform.RotateAround(playerTransform.position, Vector3.up, orbitSpeed * Time.deltaTime);
                break;

            case 3:
            case 5:
                
                transform.RotateAround(playerTransform.position, Vector3.up, orbitSpeed * Time.deltaTime);
                Vector3 currentPos_phase3 = transform.position;
                currentPos_phase3.y = initialPosition.y + Mathf.Sin(Time.time * bounceSpeed) * bounceHeight;
                transform.position = currentPos_phase3;
                break;

            case 4:
            case 7:
                
                transform.RotateAround(playerTransform.position, Vector3.up, orbitSpeed * Time.deltaTime * 2.5f); // 少し速く
                Vector3 currentPos_phase4 = transform.position;
                currentPos_phase4.y = initialPosition.y + Mathf.Sin(Time.time * waveSpeed) * waveAmplitude;
                transform.position = currentPos_phase4;
                break;

            case 1:
            default:
                
                break;
        }
    }
}