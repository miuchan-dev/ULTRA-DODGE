using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("プレハブ設定")]
    public GameObject obstaclePrefab; // 防壁プレハブ
    public GameObject corePrefab;     // エナジーコアのプレハブ
    public GameObject shieldPrefab;   // シールドのプレハブ

    [Header("出現間隔設定")]
    public float baseInterval = 0.75f; // 基本の出現間隔
    public float minInterval = 0.30f;  // 最小間隔（極限ラッシュ時）
    private float timer;

    void Update()
    {
        if (!ScoreManager.isGameStarted || ScoreManager.isGameOver) return;

        timer += Time.deltaTime;
        float currentInterval = Mathf.Max(minInterval, baseInterval / ScoreManager.GameSpeed);

        if (timer > currentInterval)
        {
            Spawn();
            timer = 0;
        }
    }

    void Spawn()
    {
        float speed = ScoreManager.GameSpeed;

        // 1. 序盤（最初の約4秒）は単発のみで安全に慣れさせる
        if (speed < 1.25f)
        {
            SpawnSingle();
        }
        else
        {
            // ★重要：警報レーザー稼働中は、必ず逃げ込めるレーンを確保するため「単発のみ」に制限！（詰み防止）
            if (LaserTrap.isLaserActive)
            {
                SpawnSingle();
            }
            else
            {
                // 単発(40%) または ゲート(60%)
                if (Random.value < 0.40f) SpawnSingle();
                else SpawnGate();
            }
        }

        // 2. アイテムの抽選投下
        float itemRand = Random.value;
        if (itemRand < 0.04f)
        {
            // 4%の確率でシールド投下（激レア！）
            SpawnShield();
        }
        else if (itemRand < 0.28f)
        {
            // 24%の確率でエナジーコア投下
            SpawnCore();
        }
    }

    void SpawnSingle()
    {
        int lane = Random.Range(-1, 2);

        // 中盤以降（スピード1.3倍以上）なら、約50%の確率で「動く防壁」に進化！
        if (ScoreManager.GameSpeed >= 1.3f && Random.value < 0.50f)
        {
            int targetLane = (lane == 0) ? (Random.value > 0.5f ? 1 : -1) : 0;
            CreateMovingObstacle(lane, targetLane);
        }
        else
        {
            CreateObstacle(lane);
        }
    }

    void SpawnGate()
    {
        // 1レーンだけ「安全な穴」を決める
        int safeLane = Random.Range(-1, 2);

        // 安全なレーン以外の2レーンに防壁を配置
        for (int l = -1; l <= 1; l++)
        {
            if (l != safeLane)
            {
                CreateObstacle(l);
            }
        }

        // ゲート通過後は、次の敵との間に少しだけ安全な隙間を空ける
        timer = -0.08f;
    }

    void SpawnCore()
    {
        if (corePrefab == null) return;
        int lane = Random.Range(-1, 2);
        float x = lane * 2.0f;
        Vector3 spawnPos = new Vector3(x, 0.7f, 45f);
        Instantiate(corePrefab, spawnPos, Quaternion.identity);
    }

    void SpawnShield()
    {
        if (shieldPrefab == null) return;
        int lane = Random.Range(-1, 2);
        float x = lane * 2.0f;
        Vector3 spawnPos = new Vector3(x, 0.7f, 45f);
        Instantiate(shieldPrefab, spawnPos, Quaternion.identity);
    }

    void CreateObstacle(int lane)
    {
        float x = lane * 2.0f;
        Vector3 spawnPos = new Vector3(x, 0.7f, 42f);
        Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
    }

    void CreateMovingObstacle(int startLane, int targetLane)
    {
        float startX = startLane * 2.0f;
        float targetX = targetLane * 2.0f;
        Vector3 spawnPos = new Vector3(startX, 0.7f, 42f);
        GameObject obsObj = Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);

        Obstacle obs = obsObj.GetComponent<Obstacle>();
        if (obs != null)
        {
            obs.isMoving = true;
            obs.startX = startX;
            obs.targetX = targetX;
        }
    }
}