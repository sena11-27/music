using UnityEngine;

public class InstrumentMover : MonoBehaviour
{
    private AudioSpectrumManager audioManager;
    private Renderer objectRenderer;
    private Material objectMaterialInstance;
    private Vector3 initialScale;
    private Vector3 initialPosition, targetPosition, rotationAxis;
    private float rotationSpeed, minSpeed = 1.0f, maxSpeed = 5.0f, acceleration = 3.0f, currentSpeed;
    public float nearClipDistance =  10.0f, expansionFactor =  8.0f;
    private float colorChangeSpeed = 5.0f; 

    void Start()
    {
        audioManager = FindObjectOfType<AudioSpectrumManager>();
        initialScale = transform.localScale;
        objectRenderer = GetComponentInChildren<Renderer>();
        
        if (objectRenderer != null)
        {
            objectMaterialInstance = objectRenderer.material;
        }
        // ------------------------------------
        currentSpeed = minSpeed;
        initialPosition = transform.position;
        Vector3 directionFromCenter = initialPosition.normalized;
        Vector3 expansionVector = new Vector3(directionFromCenter.x, directionFromCenter.y, 0).normalized * expansionFactor;
        Vector3 passBehindPoint = directionFromCenter * -nearClipDistance;
        targetPosition = passBehindPoint + expansionVector;
        rotationAxis = Random.onUnitSphere;
        rotationSpeed = Random.Range(10f, 30f);
    }

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsReady) return;
        if (GameManager.IsPaused) return;
        if (audioManager == null) return;

        float loudness = Mathf.Clamp01(audioManager.overallLoudness * 5000f);
        float targetSpeed = Mathf.Lerp(minSpeed, maxSpeed, loudness);
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, acceleration * Time.deltaTime);

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, currentSpeed * Time.deltaTime);
        transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime);

        float beat = Mathf.Clamp01(audioManager.beatValue * 10f);
        transform.localScale = Vector3.Lerp(transform.localScale, initialScale * (1f + beat), Time.deltaTime * 10f);
        
        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            Destroy(gameObject);
            return;
        }

        if (objectMaterialInstance != null)
        {
            Color targetColor = Conductor.ConductingColor;
            objectMaterialInstance.color = Color.Lerp(objectMaterialInstance.color, targetColor, Time.deltaTime * colorChangeSpeed);
        }


        Transform player = FindObjectOfType<OVRCameraRig>().transform;
        if (player != null)
        {
            if (Vector3.Distance(transform.position, player.position) > 150f)
            {
                Destroy(gameObject);
            }
        }


    }
}


  
       