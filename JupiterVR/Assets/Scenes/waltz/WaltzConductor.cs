
using UnityEngine;
public class WaltzConductor : MonoBehaviour
{
    public static float ConductingIntensity { get; private set; }

    [Header("参照")]
    public Transform batonHand;

    [Header("指揮の感度設定")]
    public float maxConductingSpeed = 3.0f;
    public float smoothing = 5.0f;

    private Vector3 previousPosition;

    void Start()
    {
        if (batonHand != null) previousPosition = batonHand.localPosition;
    }

    void Update()
    {
        if (GameManager.IsPaused || batonHand == null) return;

        float speed = Vector3.Distance(batonHand.localPosition, previousPosition) / Time.deltaTime;
        previousPosition = batonHand.localPosition;

        float targetIntensity = Mathf.Clamp01(speed / maxConductingSpeed);
        ConductingIntensity = Mathf.Lerp(ConductingIntensity, targetIntensity, Time.deltaTime * smoothing);
    }
}