using UnityEngine;

public class FinlandiaConductor : MonoBehaviour
{
    [Header("参照")]
    public Transform batonHand; // RightHandAnchor
    public Transform cannonBarrel;
    public GameObject cannonballPrefab;

    [Header("大砲の性能")]
    public float launchForce = 2000f;

    [Header("指揮の感度")]
    public float activationSpeed = 2.0f;
    public float cooldown = 0.5f;

    private Vector3 previousPosition;
    private bool canFire = true;

    public static float CurrentConductingIntensity { get; private set; } = 0f;

    void Start()
    {
        if (batonHand != null) previousPosition = batonHand.position;
    }

    void Update()
    {
        if (GameManager.IsPaused) return;
        if (batonHand == null) return;

        float speed = Vector3.Distance(batonHand.position, previousPosition) / Time.deltaTime;
        previousPosition = batonHand.position;


        if (canFire && speed > activationSpeed)
        {
            FireCannon();
            StartCoroutine(CooldownRoutine());
        }

        float targetIntensity = Mathf.Clamp01(speed / activationSpeed);
        CurrentConductingIntensity = Mathf.Lerp(CurrentConductingIntensity, targetIntensity, Time.deltaTime);

#if UNITY_EDITOR
        // Unityエディタで再生している時だけ、このコードが有効になる
        if (Input.GetKeyDown(KeyCode.K))
        {
            Debug.Log("DEBUG: Firing cannon by key press!");
            FireCannon();
        }
#endif
    }

    void FireCannon()
    {
        if (cannonBarrel == null || cannonballPrefab == null) return;

        Debug.Log("Fire Cannon!");

        // 砲弾を、砲口の位置と向きで、ただ生成するだけ。
        // 発射の命令は、砲弾自身が出す！
        Instantiate(cannonballPrefab, cannonBarrel.position, cannonBarrel.rotation);
    }

    System.Collections.IEnumerator CooldownRoutine()
    {
        canFire = false;
        yield return new WaitForSeconds(cooldown);
        canFire = true;
    }
}