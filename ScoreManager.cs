using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject titlePanel;     
    public GameObject gameOverPanel;  
    public GameObject settingsPanel;  
    public GameObject pausePanel;     
    public GameObject howToPlayPanel; 

    [Header("Text References")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highText;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI countdownText; 
    public TextMeshProUGUI justText;      
    public GameObject pauseHintText; 
    public TextMeshProUGUI feverText; 
    public TextMeshProUGUI warningText; 
    public TextMeshProUGUI empText; 

    [Header("EMP Bomb Visual HUD")]
    public GameObject bombHUD;          
    public Image[] bombCellFills;       

    [Header("Audio (BGM & SE)")]
    public AudioSource bgmSource;
    public AudioSource seSource;          
    public AudioClip justDodgeClip;       
    public AudioClip itemGetClip;         
    public AudioClip feverStartClip;      
    public AudioClip warningClip;         
    public AudioClip countClip;           

    [Header("FEVER Settings")]
    public int feverComboThreshold = 10; 
    public float feverDuration = 5.0f;   
    private bool isFever = false;
    private float feverTimer = 0f;
    private int feverProgress = 0;       

    [Header("EMP Bomb Settings")]
    public int bombStock = 0;           
    private int coreChargeCount = 0;    

    [Header("Cinematic Camera Settings")]
    private Vector3 playCamPos = new Vector3(0f, 5f, -7f);
    private Vector3 playCamRot = new Vector3(20f, 0f, 0f);
    private Vector3 titleCamPos = new Vector3(-1.5f, 0.7f, 3.2f); 
    private Vector3 titleCamRot = new Vector3(8f, 158f, 0f);     

    public static float GameSpeed = 1f;
    public static bool isGameStarted = false;
    public static bool isGameOver = false;
    public static bool isPaused = false; // ★外部（PlayerController）から確認できるように公開！
    public static Color CurrentObstacleColor;

    private bool isCountingDown = false; 
    private float score = 0f;
    private float highScore = 0f;
    private Coroutine justRoutine;
    private bool hasTriggeredOverdrive = false;

    private int currentCombo = 0;
    private int maxCombo = 0;
    private float comboTimer = 0f;
    private int collectedCores = 0;

    void Start()
    {
        isGameStarted = false;
        isGameOver = false;
        isPaused = false;
        isCountingDown = false;
        isFever = false;
        feverTimer = 0f;
        feverProgress = 0;
        currentCombo = 0;
        maxCombo = 0;
        collectedCores = 0;
        bombStock = 0;
        coreChargeCount = 0;
        comboTimer = 0f;
        hasTriggeredOverdrive = false;
        Time.timeScale = 0; 

        if (Camera.main != null)
        {
            Camera.main.transform.position = titleCamPos;
            Camera.main.transform.rotation = Quaternion.Euler(titleCamRot);
        }

        titlePanel.SetActive(true);
        gameOverPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        if (countdownText != null) countdownText.gameObject.SetActive(false);
        if (justText != null) justText.gameObject.SetActive(false);
        if (feverText != null) feverText.gameObject.SetActive(false);
        if (warningText != null) warningText.gameObject.SetActive(false);
        if (empText != null) empText.gameObject.SetActive(false);

        if (scoreText != null) scoreText.gameObject.SetActive(false);
        if (pauseHintText != null) pauseHintText.SetActive(false);
        if (bombHUD != null) bombHUD.SetActive(false);

        UpdateEmpUI();

        GameSpeed = 1f;
        CurrentObstacleColor = new Color(0f, 0.5f, 1f); 
        highScore = PlayerPrefs.GetFloat("HighScore", 0f);
        highText.text = "Best: " + highScore.ToString("F1");
        scoreText.text = "Score: 0.0";

        Camera.main.backgroundColor = new Color(0.1f, 0.15f, 0.25f);

        if (bgmSource != null)
        {
            bgmSource.Stop();
            bgmSource.loop = true;
            bgmSource.pitch = 1f;
        }
    }

    public void PlaySE(AudioClip clip)
    {
        if (seSource != null && clip != null)
        {
            seSource.PlayOneShot(clip);
        }
    }

    void Update()
    {
        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        if (isPaused) return;
        if (isCountingDown) return;

        if (!isGameStarted)
        {
            if (Camera.main != null)
            {
                float driftY = Mathf.Sin(Time.unscaledTime * 0.7f) * 0.05f;
                float driftX = Mathf.Cos(Time.unscaledTime * 0.5f) * 0.05f;
                Camera.main.transform.position = titleCamPos + new Vector3(driftX, driftY, 0);
            }

            if (!TitleOpening.canStartGame) return;

            if ((settingsPanel != null && settingsPanel.activeSelf) || 
                (howToPlayPanel != null && howToPlayPanel.activeSelf))
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                StartCoroutine(StartCountdownRoutine(false)); 
            }
            return;
        }

        float scoreMultiplier = 1.0f;
        if (isFever)
        {
            feverTimer -= Time.deltaTime;
            scoreMultiplier = 2.0f; 

            if (feverText != null)
            {
                feverText.text = $"★ FEVER {feverTimer:F1}s (x2) ★";
                float pulseSpeed = (feverTimer < 1.5f) ? 8f : 4f;
                float pulse = 1f + Mathf.PingPong(Time.time * pulseSpeed, 0.15f);
                feverText.transform.localScale = new Vector3(pulse, pulse, 1f);
            }

            if (feverTimer <= 0f)
            {
                isFever = false;
                feverProgress = 0; 
                if (feverText != null) feverText.gameObject.SetActive(false);
            }
        }

        score += Time.deltaTime * scoreMultiplier;
        scoreText.text = "Score: " + score.ToString("F1");

        if (score > highScore)
        {
            highScore = score;
            highText.text = "Best: " + highScore.ToString("F1");
            PlayerPrefs.SetFloat("HighScore", highScore);
        }

        if (currentCombo > 0)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0f)
            {
                currentCombo = 0;
                feverProgress = 0; 
            }
        }

        if (score >= 40f && !hasTriggeredOverdrive)
        {
            hasTriggeredOverdrive = true;
            StartCoroutine(ShowOverdriveWarning());
        }

        GameSpeed = 1f + Mathf.Sqrt(score) * 0.30f;
        CurrentObstacleColor = Color.Lerp(new Color(0f, 0.5f, 1f), new Color(1f, 0f, 0.1f), score / 60f);

        if (isFever)
        {
            Camera.main.backgroundColor = Color.Lerp(new Color(0.25f, 0.05f, 0.3f), new Color(0.1f, 0.02f, 0.2f), Mathf.PingPong(Time.time * 3f, 1f));
        }
        else
        {
            Color bgStart = new Color(0.1f, 0.15f, 0.25f);
            Camera.main.backgroundColor = Color.Lerp(bgStart, Color.black, score / 100f);
        }

        if (bgmSource != null)
        {
            float feverPitch = isFever ? 0.08f : 0f;
            float overdrivePitch = hasTriggeredOverdrive ? 0.08f : 0f;
            bgmSource.pitch = Mathf.Min(1.4f, 1f + (score / 120f) + feverPitch + overdrivePitch);
        }

        if (Input.GetKeyDown(KeyCode.P)) PauseGame();
    }

    public void TriggerCoreGet()
    {
        PlaySE(itemGetClip);
        collectedCores++;
        score += 3.0f; 

        if (bombStock < 1)
        {
            coreChargeCount++;
            if (coreChargeCount >= 3)
            {
                coreChargeCount = 3;
                bombStock = 1;
            }
            UpdateEmpUI();
        }

        if (justRoutine != null) StopCoroutine(justRoutine);
        justRoutine = StartCoroutine(ShowMessageRoutine("<color=#00FF88>CORE GET!</color> +3.0s"));
    }

    public void TriggerShieldGet()
    {
        PlaySE(itemGetClip);
        if (justRoutine != null) StopCoroutine(justRoutine);
        justRoutine = StartCoroutine(ShowMessageRoutine("<color=#00E5FF>SHIELD ACTIVE!</color>"));
    }

    public bool TryUseBomb()
    {
        if (bombStock > 0)
        {
            bombStock = 0;
            coreChargeCount = 0;
            UpdateEmpUI();
            return true;
        }
        return false;
    }

    void UpdateEmpUI()
    {
        if (bombCellFills != null && bombCellFills.Length >= 3)
        {
            for (int i = 0; i < bombCellFills.Length; i++)
            {
                Image cell = bombCellFills[i];
                if (cell == null) continue;

                if (bombStock >= 1)
                {
                    cell.fillAmount = 1f;
                    cell.color = new Color(0f, 0.9f, 1f);
                }
                else
                {
                    cell.color = new Color(0f, 1f, 0.5f);
                    cell.fillAmount = (coreChargeCount > i) ? 1f : 0f;
                }
            }
        }

        if (empText != null)
        {
            if (bombStock >= 1)
            {
                empText.gameObject.SetActive(true);
                empText.text = "<color=#00FFFF>[SPACE] EMP READY!</color>";
            }
            else
            {
                empText.gameObject.SetActive(false);
            }
        }
    }

    IEnumerator ShowMessageRoutine(string msg)
    {
        if (justText == null) yield break;
        justText.gameObject.SetActive(true);
        justText.text = msg;

        float t = 0f;
        while (t < 0.25f)
        {
            t += Time.unscaledDeltaTime;
            float scale = Mathf.Lerp(1.6f, 1.0f, t / 0.25f);
            justText.transform.localScale = new Vector3(scale, scale, 1);
            justText.alpha = 1f;
            yield return null;
        }

        yield return new WaitForSecondsRealtime(0.25f);

        t = 0f;
        while (t < 0.2f)
        {
            t += Time.unscaledDeltaTime;
            justText.alpha = Mathf.Lerp(1f, 0f, t / 0.2f);
            yield return null;
        }

        justText.gameObject.SetActive(false);
    }

    IEnumerator ShowOverdriveWarning()
    {
        PlaySE(warningClip);
        if (warningText == null) yield break;
        warningText.gameObject.SetActive(true);

        float timer = 0f;
        while (timer < 2.0f)
        {
            timer += Time.unscaledDeltaTime;
            warningText.alpha = Mathf.PingPong(timer * 8f, 1f);
            float scale = Mathf.Lerp(1.3f, 1.0f, timer / 2.0f);
            warningText.transform.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }

        warningText.gameObject.SetActive(false);
        warningText.alpha = 1f;
    }

    public void TriggerJustDodge(bool isPerfect)
    {
        PlaySE(justDodgeClip);

        float addedScore = isPerfect ? 1.0f : 0.5f;
        if (isFever) addedScore *= 2.0f;

        score += addedScore;
        currentCombo++;
        if (currentCombo > maxCombo) maxCombo = currentCombo;
        comboTimer = 2.5f;

        if (!isFever)
        {
            feverProgress++;
            if (feverProgress >= feverComboThreshold)
            {
                isFever = true;
                feverTimer = feverDuration; 
                feverProgress = 0;
                if (feverText != null) feverText.gameObject.SetActive(true);
                PlaySE(feverStartClip);
            }
        }

        if (justRoutine != null) StopCoroutine(justRoutine);
        justRoutine = StartCoroutine(ShowJustRoutine(isPerfect, addedScore, currentCombo));
    }

    IEnumerator ShowJustRoutine(bool isPerfect, float added, int combo)
    {
        if (justText == null) yield break;
        justText.gameObject.SetActive(true);

        string comboStr = combo >= 2 ? $"\n<size=70%><color=#FFA500>x{combo} COMBO!</color></size>" : "";
        justText.text = isPerfect ? $"<color=#FFD700>PERFECT!</color> +{added:F1}s" + comboStr : $"<color=#00FFFF>GREAT!</color> +{added:F1}s" + comboStr;

        float maxScale = isPerfect ? 1.7f : 1.3f;
        float t = 0f;
        while (t < 0.22f)
        {
            t += Time.unscaledDeltaTime;
            float scale = Mathf.Lerp(maxScale, 1.0f, t / 0.22f);
            justText.transform.localScale = new Vector3(scale, scale, 1);
            justText.alpha = 1f;
            yield return null;
        }

        yield return new WaitForSecondsRealtime(0.25f);

        t = 0f;
        while (t < 0.2f)
        {
            t += Time.unscaledDeltaTime;
            justText.alpha = Mathf.Lerp(1f, 0f, t / 0.2f);
            yield return null;
        }

        justText.gameObject.SetActive(false);
    }

    IEnumerator StartCountdownRoutine(bool isResuming)
    {
        isCountingDown = true;

        if (!isResuming)
        {
            titlePanel.SetActive(false); 

            // カメラの回り込み旋回（約1.3秒）
            if (Camera.main != null)
            {
                float camTimer = 0f;
                float camDuration = 1.3f;
                Vector3 startPos = Camera.main.transform.position;
                Quaternion startRot = Camera.main.transform.rotation;
                Quaternion targetRot = Quaternion.Euler(playCamRot);

                while (camTimer < camDuration)
                {
                    camTimer += Time.unscaledDeltaTime;
                    float t = Mathf.SmoothStep(0f, 1f, camTimer / camDuration);

                    Camera.main.transform.position = Vector3.Lerp(startPos, playCamPos, t);
                    Camera.main.transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
                    yield return null;
                }

                Camera.main.transform.position = playCamPos;
                Camera.main.transform.rotation = targetRot;
            }
        }
        else
        {
            pausePanel.SetActive(false);
        }

        countdownText.gameObject.SetActive(true);
        countdownText.alpha = 1.0f;

        PlaySE(countClip);

        int count = 3;
        while (count > 0)
        {
            countdownText.text = count.ToString();
            countdownText.color = Color.white;

            float animTimer = 0;
            float animDuration = 0.5f;
            while (animTimer < animDuration)
            {
                animTimer += Time.unscaledDeltaTime;
                float scale = Mathf.Lerp(2.5f, 1.0f, animTimer / animDuration);
                countdownText.transform.localScale = new Vector3(scale, scale, 1);
                yield return null;
            }

            yield return new WaitForSecondsRealtime(0.5f);
            count--;
        }

        // 「GO!」が出た瞬間にダッシュ開始！
        PlayerController p = Object.FindFirstObjectByType<PlayerController>();
        if (p != null) p.StartRunningAnimation(); 

        countdownText.text = "GO!";
        countdownText.color = Color.yellow; 
        
        float goTimer = 0;
        float goDuration = 0.5f;
        while (goTimer < goDuration)
        {
            goTimer += Time.unscaledDeltaTime;
            float scale = Mathf.Lerp(1.0f, 4.0f, goTimer / goDuration);
            countdownText.transform.localScale = new Vector3(scale, scale, 1);
            countdownText.alpha = Mathf.Lerp(1.0f, 0.0f, goTimer / goDuration);
            yield return null;
        }

        countdownText.gameObject.SetActive(false);
        countdownText.alpha = 1.0f;
        countdownText.transform.localScale = Vector3.one;
        isCountingDown = false;

        if (!isResuming) StartGame();
        else FinalizeResume();
    }

    void StartGame()
    {
        isGameStarted = true;
        Time.timeScale = 1;
        if (bgmSource != null) bgmSource.Play();

        if (scoreText != null) scoreText.gameObject.SetActive(true);
        if (pauseHintText != null) pauseHintText.SetActive(true);
        if (bombHUD != null) bombHUD.SetActive(true);

        UpdateEmpUI(); 
    }

    public void PauseGame()
    {
        if (!isGameStarted || isGameOver || isCountingDown) return;
        isPaused = true;
        Time.timeScale = 0;
        if (pausePanel != null) pausePanel.SetActive(true);
        if (bgmSource != null) bgmSource.Pause();

        // ★追加：ポーズ中はプレイヤーの走りアニメーションもピタッと静止！
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        if (player != null) player.OnPauseGame();
    }

    public void ResumeGame()
    {
        if (isCountingDown) return;
        isPaused = false;
        StartCoroutine(StartCountdownRoutine(true));
    }

    void FinalizeResume()
    {
        isPaused = false;
        Time.timeScale = 1;
        if (bgmSource != null) bgmSource.UnPause();
    }

    public void BackToTitle()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void EndGame()
    {
        isGameOver = true;
        isGameStarted = false;
        isPaused = false;
        isFever = false;
        Time.timeScale = 0; 

        if (scoreText != null) scoreText.gameObject.SetActive(false);
        if (pauseHintText != null) pauseHintText.SetActive(false);
        if (justText != null) justText.gameObject.SetActive(false);
        if (feverText != null) feverText.gameObject.SetActive(false);
        if (warningText != null) warningText.gameObject.SetActive(false);
        if (empText != null) empText.gameObject.SetActive(false);
        if (bombHUD != null) bombHUD.SetActive(false);

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        
        string comboStr = maxCombo >= 2 ? $" / MAX COMBO: {maxCombo}" : "";
        string coreStr = collectedCores > 0 ? $"\n<size=70%><color=#00FF88>CORES: {collectedCores}</color>{comboStr}</size>" : "";
        finalScoreText.text = $"Result Score: {score:F1}" + coreStr;

        if (bgmSource != null) bgmSource.Stop();
    }

    public void OpenRanking()
    {
        Debug.Log($"ランキングにスコア {score:F1} を送信予定！");
    }
}