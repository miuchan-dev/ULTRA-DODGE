using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("移動設定")]
    public float laneDistance = 2.0f; 
    public float sideSpeed = 15f;      
    
    [Header("身体の傾き演出")]
    public float turnAngle = 20f;      
    public float tiltAngle = 12f;      

    private int currentLane = 0;       
    private float targetX = 0f;        
    private bool isDead = false;
    private Animator anim; 

    [Header("シールド設定")]
    public GameObject shieldVisual; 
    private bool hasShield = false;
    private bool isInvincible = false;

    [Header("EMPボム設定")]
    public GameObject empWavePrefab; 

    [Header("サウンド")]
    public AudioSource seSource;       
    public AudioClip moveClip;         
    public AudioClip crashClip;        

    [Header("エフェクト")]
    public GameObject deathEffectPrefab; 

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
    }

    public void StartRunningAnimation()
    {
        if (anim != null)
        {
            anim.SetBool("isRunning", true);
            anim.speed = 1f; // アニメーション再生再開
        }
    }

    // ★追加：ポーズ時にキャラクターの動きをピタッと静止させる！
    public void OnPauseGame()
    {
        if (anim != null)
        {
            anim.speed = 0f; // アニメーションを一時停止
        }
    }

    void Update()
    {
        // ★重要：ポーズ中（ScoreManager.isPaused）は操作を完全に遮断する！
        if (!ScoreManager.isGameStarted || ScoreManager.isGameOver || isDead || ScoreManager.isPaused) return;

        // スペースキーで電脳EMPボム発動
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ScoreManager sm = Object.FindFirstObjectByType<ScoreManager>();
            if (sm != null && sm.TryUseBomb())
            {
                FireEmpBomb();
            }
        }

        int previousLane = currentLane; 

        // 左レーンへの移動
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (currentLane > -1)
            {
                currentLane--;
                PlaySE(moveClip);
                CheckJustDodge(previousLane);
            }
        }
        // 右レーンへの移動
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (currentLane < 1)
            {
                currentLane++;
                PlaySE(moveClip);
                CheckJustDodge(previousLane);
            }
        }

        // 位置の移動
        targetX = currentLane * laneDistance;
        Vector3 targetPosition = new Vector3(targetX, transform.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * sideSpeed);

        // 身体の傾き・旋回アニメーション
        float xDiff = targetPosition.x - transform.position.x;
        float targetYRot = Mathf.Clamp(xDiff * 15f, -turnAngle, turnAngle);
        float targetZRot = Mathf.Clamp(-xDiff * 10f, -tiltAngle, tiltAngle);

        Quaternion targetRotation = Quaternion.Euler(0, targetYRot, targetZRot);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * sideSpeed);
    }

    void PlaySE(AudioClip clip)
    {
        if (seSource != null && clip != null)
        {
            seSource.PlayOneShot(clip);
        }
    }

    public void TakeLaserDamage()
    {
        if (isDead || isInvincible) return;

        if (hasShield)
        {
            hasShield = false;
            if (shieldVisual != null) shieldVisual.SetActive(false);
            StartCoroutine(ShieldBreakRoutine());
            return;
        }

        isDead = true;
        StartCoroutine(GameOverSequence());
    }

    void FireEmpBomb()
    {
        PlaySE(crashClip); 

        if (empWavePrefab != null)
        {
            Instantiate(empWavePrefab, transform.position + Vector3.up * 0.1f, Quaternion.identity);
        }

        Obstacle[] allObstacles = Object.FindObjectsByType<Obstacle>(FindObjectsSortMode.None);
        foreach (Obstacle obs in allObstacles)
        {
            if (obs.transform.position.z > -2f && obs.transform.position.z < 30f)
            {
                if (deathEffectPrefab != null)
                {
                    Instantiate(deathEffectPrefab, obs.transform.position, Quaternion.identity);
                }
                Destroy(obs.gameObject);
            }
        }

        if (SettingsManager.isScreenShakeEnabled)
        {
            StartCoroutine(EmpCameraShake());
        }
    }

    IEnumerator EmpCameraShake()
    {
        Vector3 originalPos = Camera.main.transform.localPosition;
        float elapsed = 0.0f;
        while (elapsed < 0.2f)
        {
            float x = Random.Range(-0.5f, 0.5f) * 0.4f;
            float y = Random.Range(-0.5f, 0.5f) * 0.4f;
            Camera.main.transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        Camera.main.transform.localPosition = originalPos;
    }

    void CheckJustDodge(int oldLane)
    {
        float oldLaneX = oldLane * laneDistance;
        Obstacle[] obstacles = Object.FindObjectsByType<Obstacle>(FindObjectsSortMode.None);

        foreach (Obstacle obs in obstacles)
        {
            if (obs.isDodged) continue;

            if (Mathf.Abs(obs.transform.position.x - oldLaneX) < 0.5f)
            {
                float currentSpeed = obs.baseSpeed * ScoreManager.GameSpeed;
                float timeToHit = obs.transform.position.z / currentSpeed;

                if (timeToHit > 0.05f && timeToHit <= 0.18f)
                {
                    obs.isDodged = true;
                    Object.FindFirstObjectByType<ScoreManager>().TriggerJustDodge(true);
                    break;
                }
                else if (timeToHit > 0.18f && timeToHit <= 0.35f)
                {
                    obs.isDodged = true;
                    Object.FindFirstObjectByType<ScoreManager>().TriggerJustDodge(false);
                    break;
                }
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Core") && !isDead)
        {
            Destroy(other.gameObject);
            Object.FindFirstObjectByType<ScoreManager>().TriggerCoreGet();
            return;
        }

        if (other.CompareTag("Shield") && !isDead)
        {
            Destroy(other.gameObject);
            hasShield = true;
            if (shieldVisual != null) shieldVisual.SetActive(true);
            Object.FindFirstObjectByType<ScoreManager>().TriggerShieldGet();
            return;
        }

        if (other.CompareTag("Obstacle") && !isDead)
        {
            if (isInvincible) return; 

            if (hasShield)
            {
                hasShield = false;
                if (shieldVisual != null) shieldVisual.SetActive(false);
                Destroy(other.gameObject);
                StartCoroutine(ShieldBreakRoutine());
                return;
            }

            isDead = true;
            StartCoroutine(GameOverSequence());
        }
    }

    IEnumerator ShieldBreakRoutine()
    {
        isInvincible = true;
        PlaySE(crashClip);

        if (SettingsManager.isScreenShakeEnabled)
        {
            Vector3 originalPos = Camera.main.transform.localPosition;
            float elapsed = 0.0f;
            while (elapsed < 0.15f)
            {
                float x = Random.Range(-0.5f, 0.5f) * 0.2f;
                float y = Random.Range(-0.5f, 0.5f) * 0.2f;
                Camera.main.transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            Camera.main.transform.localPosition = originalPos;
        }

        yield return new WaitForSeconds(0.8f);
        isInvincible = false;
    }

    IEnumerator GameOverSequence()
    {
        PlaySE(crashClip);

        Renderer[] allRenderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer r in allRenderers)
        {
            r.enabled = false;
        }

        if (deathEffectPrefab != null)
        {
            Vector3 effectPos = transform.position + Vector3.up * 0.8f;
            GameObject effect = Instantiate(deathEffectPrefab, effectPos, Quaternion.identity);

            ParticleSystem ps = effect.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                var main = ps.main;
                main.startColor = ScoreManager.CurrentObstacleColor;
            }
        }

        if (SettingsManager.isScreenShakeEnabled)
        {
            Vector3 originalPos = Camera.main.transform.localPosition;
            float elapsed = 0.0f;
            float duration = 0.2f; 
            float magnitude = 0.3f; 

            while (elapsed < duration)
            {
                float x = Random.Range(-1f, 1f) * magnitude;
                float y = Random.Range(-1f, 1f) * magnitude;
                Camera.main.transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);
                elapsed += Time.unscaledDeltaTime; 
                yield return null;
            }
            Camera.main.transform.localPosition = originalPos;
        }

        yield return new WaitForSecondsRealtime(0.5f);
        
        Object.FindFirstObjectByType<ScoreManager>().EndGame();
    }
}