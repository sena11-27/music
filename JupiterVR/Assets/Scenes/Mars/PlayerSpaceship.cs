using UnityEngine;

public class PlayerSpaceship : MonoBehaviour
{
    private int currentPhase = 1;

    [Header("フェーズ2：アステロイド回避")]
    public float avoidanceSpeed = 0.5f;
    public float avoidanceRange = 15.0f;

    void Update()
    {
        if (GameManager.IsPaused) return;

        if (currentPhase == 2)
        {
            // 第2幕：サイン波を使って、左右にゆっくりと自動で旋回・回避運動
            float sway = Mathf.Sin(Time.time * avoidanceSpeed) * avoidanceRange;

            // 現在のワールド座標のXだけを、滑らかに揺らす
            // Lerpを使うことで、急な動きを防ぐ
            Vector3 targetPosition = new Vector3(sway, transform.position.y, transform.position.z);
            transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * 2.0f);
        }
    }

    // Directorから、現在のフェーズを教えてもらうための窓口
    public void SetPhase(int phase)
    {
        this.currentPhase = phase;
    }
}