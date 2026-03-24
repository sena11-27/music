using UnityEngine;

public class MarsObject : MonoBehaviour
{
    private int myPhase;
    private AudioSpectrumManager audioManager;
    private Material objectMaterial;
    private Vector3 initialScale;

    // ★★★ 1. 執事(Director)の連絡先を、記憶するための変数を追加 ★★★
    private MarsSceneDirector director;

    // ★★★ 2. Initializeメソッドを、執事の連絡先も受け取れるように改造 ★★★
    public void Initialize(int phase, MarsSceneDirector sceneDirector)
    {
        this.myPhase = phase;
        this.director = sceneDirector; // ★受け取った連絡先を、自分の記憶に保存！

        audioManager = FindObjectOfType<AudioSpectrumManager>();
        initialScale = transform.localScale;

        var renderer = GetComponentInChildren<Renderer>();
        if (renderer != null)
        {
            objectMaterial = renderer.material;
        }

        Destroy(gameObject, 30f);
    }


    void Update()
    {
        if (GameManager.IsPaused || audioManager == null) return;

        // --- ★★★ 音楽のビートに合わせて、脈動する（すべてのフェーズで共通） ★★★ ---
        float beat = Mathf.Clamp01(audioManager.beatValue * 15f); // 少し感度を上げる
        transform.localScale = Vector3.Lerp(transform.localScale, initialScale * (1f + beat), Time.deltaTime * 10f);

        // --- ★★★ 指揮に合わせて、色を輝かせる（すべてのフェーズで共通） ★★★ ---
        if (objectMaterial != null)
        {
            // Conductorが公開している「指揮の強さ」を読み取る
            float conductingIntensity = MarsConductor.CurrentConductingIntensity;

            // 指揮の強さに応じて、白を混ぜ込む（加算）
            // 注意：マテリアルの基本色が黒だと、うまく輝きません
            Color baseColor = objectMaterial.HasProperty("_BaseColor") ? objectMaterial.GetColor("_BaseColor") : Color.gray;
            Color boostColor = new Color(1, 1, 1, 0) * conductingIntensity * 2.0f; // より強く輝かせる

            objectMaterial.color = baseColor + boostColor;
        }

        // --- ★★★ フェーズに応じた、特別な動き ★★★ ---
        if (myPhase == 1)
        {
            // 第1幕：その場に留まり、ゆっくりと自転する
            transform.Rotate(Vector3.up, 10f * Time.deltaTime);
        }
        else if (myPhase == 3)
        {
            // 第3幕：火星の周りを、ゆっくりと公転する
            var director = FindObjectOfType<MarsSceneDirector>();
            if (director != null && director.marsTransform != null)
            {
                transform.RotateAround(director.marsTransform.position, Vector3.one, 5f * Time.deltaTime);
            }
        }
    }
}