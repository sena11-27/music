using UnityEngine;

public class MarsConductor : MonoBehaviour
{
    public static float CurrentConductingIntensity { get; private set; } = 0f;

    [Header("参照")]
    public Transform batonHand; // RightHandAnchor
    private Material skyboxMaterialInstance; // Directorから受け取る

    [Header("指揮の感度設定")]
    public float maxConductingSpeed = 3.0f;
    public float smoothing = 5.0f;

    [Header("スカイボックスの明るさ設定")]
    public float baseExposure = 1.0f;
    public float peakExposure = 2.0f;

    private Vector3 previousHandPosition;
    private MarsSceneDirector director;

    void Start()
    {
        // 自分の親であるDirectorを探し出し、そのスカイボックスマテリアルを借りる
        director = GetComponent<MarsSceneDirector>();
        if (director != null)
        {
            // ★注意：DirectorのStart()より後に呼ばれることを祈る
            // 本当は、Directorから直接SetMaterialメソッドを呼んでもらう方が安全
            skyboxMaterialInstance = RenderSettings.skybox;
        }

        if (batonHand != null) previousHandPosition = batonHand.localPosition;
    }

    void Update()
    {
        if (GameManager.IsPaused || batonHand == null) return;

        // --- 指揮の強さ(CurrentConductingIntensity)を計算 ---
        float speed = Vector3.Distance(batonHand.localPosition, previousHandPosition) / Time.deltaTime;
        previousHandPosition = batonHand.localPosition;
        float targetIntensity = Mathf.Clamp01(speed / maxConductingSpeed);
        CurrentConductingIntensity = Mathf.Lerp(CurrentConductingIntensity, targetIntensity, Time.deltaTime * smoothing);

        // --- ★★★ 宇宙の輝きを、指揮の強さでコントロール ★★★ ---
        if (skyboxMaterialInstance != null)
        {
            // Lerpで、基本の明るさと、ピークの明るさの間を変化させる
            float currentExposure = Mathf.Lerp(baseExposure, peakExposure, CurrentConductingIntensity);
            skyboxMaterialInstance.SetFloat("_Exposure", currentExposure);
        }
    }
}