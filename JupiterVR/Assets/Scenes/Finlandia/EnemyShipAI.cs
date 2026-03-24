// 【最終版・直進特化】EnemyShipAI.cs
using UnityEngine;

public class EnemyShipAI : MonoBehaviour
{
    [Tooltip("敵船が前進する速度")]
    public float moveSpeed = 15f;

    [Header("爆発エフェクト")]
    public GameObject explosionPrefab;

    private Vector3 targetPosition; // 最終的な目標地点
    private bool hasTarget = false;

    void Start()
    {
        // プレイヤーの船を探し出す (あなたの船のスクリプト名に合わせてください)
        ManualSway playerShip = FindObjectOfType<ManualSway>();
        if (playerShip != null)
        {
            Transform playerTransform = playerShip.transform;

            // --- ★★★ あなたの「衝突回避ロジック」と、「通り過ぎる知性」の、完璧な融合 ★★★ ---

            // 1. 左右どちらに避けるかを、ランダムに決定する（あなたの完璧なコード）
            float sideOffset = Random.Range(30f, 60f) * (Random.value > 0.5f ? 1f : -1f);

            // 2. プレイヤーの「現在の位置」の「少し横」を、まず「通過点」として計算
            Vector3 passPoint = playerTransform.position + (playerTransform.right * sideOffset);

            // 3. 自分が生まれた場所から、その「通過点」へ向かう「方向」を計算
            Vector3 direction = (passPoint - transform.position).normalized;

            // 4. 最終的な目標地点を、「通過点」ではなく、「通過点のはるか1000m先」に設定！
            targetPosition = passPoint + (direction * 500f);

            hasTarget = true;

            // 5. 最初に、目標地点の方向を、まっすぐ向く
            
        }
        else
        {
            Debug.LogError("プレイヤーの船が見つかりません！");
            hasTarget = false;
        }
    }

    void Update()
    {
        if (GameManager.Instance == null || GameManager.IsPaused || !hasTarget)
        {
            return;
        }

        // --- ★★★ 脇目も振らず、ただひたすら、決めた目標に向かって前進するだけ ★★★ ---
        transform.position -= transform.forward * moveSpeed * Time.deltaTime;
        if (GameManager.Instance.playerTransform != null &&
            Vector3.Distance(transform.position, GameManager.Instance.playerTransform.position) > 400f)
        {
            Destroy(gameObject);
        }

    }

    // 砲弾が衝突した時の処理は、以前のままで完璧です
    void OnCollisionEnter(Collision collision)
    {
        // 衝突してきた相手が「砲弾」なら...
        if (collision.gameObject.CompareTag("Cannonball"))
        {
            Debug.Log("敵船に命中！撃沈！");

            // ...自分自身（敵船）は、ただ消滅するだけ！
            Destroy(gameObject);

            // (爆発エフェクトの生成や、砲弾の破壊は、もうCannonball.csの仕事)
        }
    }
}