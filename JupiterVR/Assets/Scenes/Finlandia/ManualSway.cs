// 【最終版・手動制御】ManualSway.cs
using UnityEngine;

public class ManualSway : MonoBehaviour
{
    [Header("揺れの設定")]
    [Tooltip("船が前後にどれくらい傾くか（角度）")]
    [Range(0f, 10f)]
    public float pitchAmount = 2.0f; // X軸の揺れ幅
    [Tooltip("前後の揺れの速さ")]
    public float pitchSpeed = 0.5f;

    [Space(10)]
    [Tooltip("船が左右にどれくらい傾くか（角度）")]
    [Range(0f, 10f)]
    public float rollAmount = 1.5f; // Z軸の揺れ幅
    [Tooltip("左右の揺れの速さ")]
    public float rollSpeed = 0.4f;

    public FinlandiaConductor conductor;

    private Quaternion initialRotation;

    void Start()
    {
        initialRotation = transform.localRotation;
        OVRCameraRig cameraRig = FindObjectOfType<OVRCameraRig>();
        if (cameraRig != null)
        {
            // OVRCameraRigInteraction または OVRCameraRig の一番親のオブジェクトを取得
            Transform playerParent = cameraRig.transform.root;
            if (playerParent != null)
            {
                // カメラリグの親を、この船（自分自身）に設定する
                playerParent.SetParent(this.transform, true); // trueでワールド座標を維持
            }
        }
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.IsPaused)
        {
            return; // Pause中は、揺れない
        }

        // --- 1. 時間の経過を使って、2つの異なる「波」を計算 ---
        // PerlinNoiseを使うと、より自然で、予測不能な揺れになります
        float pitchWave = (Mathf.PerlinNoise(Time.time * pitchSpeed, 0.0f) - 0.5f) * 2f; // -1から1の範囲
        float rollWave = (Mathf.PerlinNoise(0.0f, Time.time * rollSpeed) - 0.5f) * 2f; // -1から1の範囲

        float intensity = (conductor != null) ?  FinlandiaConductor.CurrentConductingIntensity : 0f;

        // 指揮の強さ(0～1)に応じて、揺れの角度を最大で2倍までブースト！
        float boost = 1.0f + intensity;

        float targetPitch = pitchWave * pitchAmount * boost;
        float targetRoll = rollWave * rollAmount * boost;

        // --- 2. 計算した波を使って、それぞれの軸の目標角度を決定 ---
        targetPitch = pitchWave * pitchAmount; // 例: -2度から+2度
        targetRoll = rollWave * rollAmount;  // 例: -1.5度から+1.5度

        // --- 3. 船の「初期の向き」に、計算した2つの傾きを合成して適用 ---
        transform.localRotation = initialRotation * Quaternion.Euler(targetPitch, 0, targetRoll);
    }
}