using UnityEngine;

public class LoopingScenery : MonoBehaviour
{
    public float baseSpeed = 10f; // 障害物と同じ基本速度
    public float loopDistance = 60f; // 4本分のループ間隔（15m × 4）

    void Update()
    {
        // ゲームが動いていない時は止める
        if (!ScoreManager.isGameStarted || ScoreManager.isGameOver) return;

        // ゲームの加速に合わせて手前（-Z方向）に移動
        float currentSpeed = baseSpeed * ScoreManager.GameSpeed;
        transform.Translate(Vector3.back * currentSpeed * Time.deltaTime);

        // プレイヤーの後ろ（Z < -10）に通り過ぎたら、奥（+60m先）へワープして無限ループ！
        if (transform.position.z < -10f)
        {
            transform.position += new Vector3(0, 0, loopDistance);
        }
    }
}