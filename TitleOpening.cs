using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class TitleOpening : MonoBehaviour
{
    [Header("UIパーツ")]
    public GameObject openingPanel;          
    public Image blackScreenImage;           
    public TextMeshProUGUI bootText;         
    public TextMeshProUGUI typeSubtitleText; 

    [Header("タイトル画面の本体")]
    public GameObject titleTextObj;          
    public GameObject pressSpaceTextObj;     

    [Header("サウンド")]
    public AudioClip typingClip; // ★追加：タイピング（キータッチ）音

    public static bool canStartGame = false;
    public static bool hasPlayedOpening = false; 

    void Start()
    {
        if (hasPlayedOpening)
        {
            FinishOpeningInstant();
            return;
        }

        hasPlayedOpening = true;
        canStartGame = false; 
        StartCoroutine(PlayOpeningSequence());
    }

    IEnumerator PlayOpeningSequence()
    {
        canStartGame = false;

        openingPanel.SetActive(true);
        blackScreenImage.enabled = true;
        blackScreenImage.color = Color.black;
        bootText.gameObject.SetActive(true);
        typeSubtitleText.gameObject.SetActive(true);
        typeSubtitleText.text = "";
        titleTextObj.SetActive(false);
        pressSpaceTextObj.SetActive(false);

        string[] logs = new string[]
        {
            "> INITIALIZING NEURAL SYSTEM...",
            "> ACCESSING CYBER HIGHWAY [PORT 8080]...",
            "> OVERRIDE COMPLETE."
        };

        for (int i = 0; i < logs.Length; i++)
        {
            bootText.text = logs[i];
            yield return new WaitForSecondsRealtime(0.9f);
        }

        bootText.gameObject.SetActive(false);
        yield return new WaitForSecondsRealtime(0.5f);

        blackScreenImage.color = Color.white; 
        titleTextObj.SetActive(true); 

        float flashTimer = 0f;
        float flashDuration = 1.0f;
        while (flashTimer < flashDuration)
        {
            flashTimer += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(1f, 0f, flashTimer / flashDuration);
            blackScreenImage.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }

        blackScreenImage.enabled = false;
        openingPanel.SetActive(false);
        yield return new WaitForSecondsRealtime(0.3f);

        // --- ★フェーズ3：サブタイトルの重厚タイピング演出（音付き！） ---
        string fullSubtitle = "―  A N   I N T E L L I G E N T   R U N N E R  ―";
        
        // 音を鳴らすためにScoreManagerを探しておく
        ScoreManager sm = Object.FindFirstObjectByType<ScoreManager>();

        for (int i = 0; i <= fullSubtitle.Length; i++)
        {
            typeSubtitleText.text = fullSubtitle.Substring(0, i);

            // ★空白（スペース）以外の文字が打ち出された時だけ音を鳴らす！（リアルさUP）
            if (i < fullSubtitle.Length && fullSubtitle[i] != ' ')
            {
                if (sm != null && typingClip != null)
                {
                    sm.PlaySE(typingClip);
                }
            }

            yield return new WaitForSecondsRealtime(0.06f);
        }

        yield return new WaitForSecondsRealtime(0.5f);

        pressSpaceTextObj.SetActive(true);
        canStartGame = true; 
    }

    void FinishOpeningInstant()
    {
        if (bootText != null) bootText.gameObject.SetActive(false);
        if (blackScreenImage != null) blackScreenImage.enabled = false;
        if (openingPanel != null) openingPanel.SetActive(false);

        titleTextObj.SetActive(true);
        typeSubtitleText.gameObject.SetActive(true);
        typeSubtitleText.text = "―  A N   I N T E L L I G E N T   R U N N E R  ―";
        pressSpaceTextObj.SetActive(true);

        canStartGame = true; 
    }
}