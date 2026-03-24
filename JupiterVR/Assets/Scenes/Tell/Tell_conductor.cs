using UnityEngine;
using System.Collections;

public class Tell_Conductor : MonoBehaviour
{
    [Header("参照")]
    public Transform batonHand; 
    [Header("指揮（振り）の検出設定")]
    [Tooltip("この速度以上で指揮棒を振った瞬間に、能力が発動します")]
    public float activationSpeed = 2.0f;
    [Tooltip("一度発動したら、次まで最低でもこの秒数だけ待ちます（連発防止）")]
    public float cooldown = 0.5f;

    private Vector3 previousPosition;
    private bool canConduct = true; 

    [Header("指揮の能力設定")]
    public float effectiveRange = 10.0f;
    public float launchForce = 50.0f;

    void Start()
    {

        if (batonHand != null)
        {
            
            previousPosition = batonHand.position;
        }
    }

    private float currentSpeed; 

    void Update()
    {
        if (GameManager.IsPaused || batonHand == null) return;

        currentSpeed = Vector3.Distance(batonHand.position, previousPosition) / Time.deltaTime;
        previousPosition = batonHand.position;

       
        if (canConduct && currentSpeed > activationSpeed)
        {
            Conduct(currentSpeed);
            StartCoroutine(CooldownRoutine());
        }
    }

    IEnumerator CooldownRoutine()
    {
        canConduct = false;
        yield return new WaitForSeconds(cooldown);
        canConduct = true;
    }

    void Conduct(float conductSpeed)
    {
        Debug.Log("Conduct with speed: " + conductSpeed);

        Vector3 batonPosition = batonHand.position;
        Vector3 batonDirection = batonHand.forward;

        StillObject[] allObjects = FindObjectsOfType<StillObject>();

        foreach (var obj in allObjects)
        {
            Vector3 toObject = obj.transform.position - batonPosition;
            if (toObject.magnitude < effectiveRange && Vector3.Angle(batonDirection, toObject) < 30.0f)
            {
                var rb = obj.GetComponent<Rigidbody>();
                if (rb == null) continue;

                rb.isKinematic = false;
                rb.useGravity = true; 

                float baseForce = launchForce;

                float powerBonus = (conductSpeed - activationSpeed) * 20f; 
                float finalForce = baseForce + powerBonus;
                float massMultiplier = obj.isCube ? 2.0f : 0.5f;
                rb.AddForce(batonDirection * finalForce * massMultiplier, ForceMode.Impulse);

                StartCoroutine(ReturnToStillness(rb, 5.0f));
            }
        }
    }

    System.Collections.IEnumerator ReturnToStillness(Rigidbody rb, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false; 
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        
    }
}