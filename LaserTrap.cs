using UnityEngine;
using System.Collections;

public class LaserTrap : MonoBehaviour
{
    [Header("パーツ参照")]
    public GameObject warningLine; 
    public GameObject laserBeam;   

    [Header("サウンド（任意）")]
    public AudioClip laserAimClip;  // ★照準音（ピピピッ！）
    public AudioClip laserFireClip; // ★ビーム発射音（ズドォォン！）

    [Header("トラップ間隔設定")]
    public float minCooldown = 12f; 
    public float maxCooldown = 18f; 

    public static bool isLaserActive = false; 
    private int targetLane = 0;

    void Start()
    {
        if (warningLine != null) warningLine.SetActive(false);
        if (laserBeam != null) laserBeam.SetActive(false);
        isLaserActive = false;

        StartCoroutine(LaserLoop());
    }

    IEnumerator LaserLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(minCooldown, maxCooldown);
            yield return new WaitForSeconds(waitTime);

            if (!ScoreManager.isGameStarted || ScoreManager.isGameOver || ScoreManager.GameSpeed < 1.3f)
            {
                continue;
            }

            targetLane = Random.Range(-1, 2);
            transform.position = new Vector3(targetLane * 2.0f, 0, 0);

            ScoreManager sm = Object.FindFirstObjectByType<ScoreManager>();

            // フェーズ1：照準・警告点滅（1.2秒間）
            isLaserActive = true;
            if (sm != null) sm.PlaySE(laserAimClip); // ★照準警報音を鳴らす！

            if (warningLine != null)
            {
                warningLine.SetActive(true);
                float timer = 0f;
                while (timer < 1.2f)
                {
                    timer += Time.deltaTime;
                    warningLine.SetActive((Mathf.FloorToInt(timer * 12f) % 2) == 0);
                    yield return null;
                }
                warningLine.SetActive(false);
            }

            // フェーズ2：極太ビーム発射！（0.4秒間）
            if (sm != null) sm.PlaySE(laserFireClip); // ★ビーム発射音を鳴らす！

            if (laserBeam != null)
            {
                laserBeam.SetActive(true);
                VaporizeObstaclesInLane(targetLane);

                float fireTimer = 0f;
                while (fireTimer < 0.4f)
                {
                    fireTimer += Time.deltaTime;
                    CheckPlayerHit();
                    yield return null;
                }
                laserBeam.SetActive(false);
            }

            isLaserActive = false;
        }
    }

    void CheckPlayerHit()
    {
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            if (Mathf.Abs(player.transform.position.x - (targetLane * 2.0f)) < 0.7f)
            {
                player.TakeLaserDamage();
            }
        }
    }

    void VaporizeObstaclesInLane(int lane)
    {
        float laneX = lane * 2.0f;
        Obstacle[] obstacles = Object.FindObjectsByType<Obstacle>(FindObjectsSortMode.None);
        foreach (Obstacle obs in obstacles)
        {
            if (Mathf.Abs(obs.transform.position.x - laneX) < 0.5f)
            {
                Destroy(obs.gameObject);
            }
        }
    }
}