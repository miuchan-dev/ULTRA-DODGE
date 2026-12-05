using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Rendering.Universal;

public class SettingsManager : MonoBehaviour
{
    [Header("UIパネル")]
    public GameObject settingsPanel;
    public GameObject openSettingsButton;
    public GameObject creditPanel; 
    public GameObject subtitleTextObj; 

    [Header("スライダー")]
    public Slider bgmSlider;
    public Slider seSlider; 

    [Header("オーディオ")]
    public AudioSource bgmSource;
    public AudioSource seSource; 

    [Header("画面揺れ設定")]
    public TextMeshProUGUI shakeButtonText; 
    public static bool isScreenShakeEnabled = true; 

    [Header("エフェクト（Post Processing）設定")]
    public TextMeshProUGUI postProcessButtonText; 
    // ★改善：初期状態を「true (ON)」に変更！
    public static bool isPostProcessingEnabled = true; 

    void Start()
    {
        // 1. 音量設定の読み込み
        float savedBGM = PlayerPrefs.GetFloat("BGMVolume", 1.0f);
        if (bgmSlider != null) bgmSlider.value = savedBGM;
        if (bgmSource != null) bgmSource.volume = savedBGM;

        float savedSE = PlayerPrefs.GetFloat("SEVolume", 1.0f);
        if (seSlider != null) seSlider.value = savedSE;
        if (seSource != null) seSource.volume = savedSE;

        // 2. 画面揺れ設定の読み込み
        isScreenShakeEnabled = PlayerPrefs.GetInt("ScreenShake", 1) == 1;
        UpdateShakeButtonText();

        // 3. ★改善：初回起動時のデフォルトを「1 (ON)」に変更！
        isPostProcessingEnabled = PlayerPrefs.GetInt("PostProcessing", 1) == 1;
        ApplyPostProcessingSetting();
        UpdatePostProcessButtonText();

        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (creditPanel != null) creditPanel.SetActive(false);
    }

    public void OnBGMVolumeChanged()
    {
        if (bgmSource != null) bgmSource.volume = bgmSlider.value;
        PlayerPrefs.SetFloat("BGMVolume", bgmSlider.value);
    }

    public void OnSEVolumeChanged()
    {
        if (seSource != null) seSource.volume = seSlider.value;
        PlayerPrefs.SetFloat("SEVolume", seSlider.value);
    }

    public void ToggleScreenShake()
    {
        isScreenShakeEnabled = !isScreenShakeEnabled;
        PlayerPrefs.SetInt("ScreenShake", isScreenShakeEnabled ? 1 : 0);
        UpdateShakeButtonText();
    }

    void UpdateShakeButtonText()
    {
        if (shakeButtonText != null)
        {
            shakeButtonText.text = isScreenShakeEnabled ? "画面揺れ: <color=#00FF88>ON</color>" : "画面揺れ: <color=#FF1744>OFF</color>";
        }
    }

    public void TogglePostProcessing()
    {
        isPostProcessingEnabled = !isPostProcessingEnabled;
        PlayerPrefs.SetInt("PostProcessing", isPostProcessingEnabled ? 1 : 0);
        ApplyPostProcessingSetting();
        UpdatePostProcessButtonText();
    }

    void ApplyPostProcessingSetting()
    {
        if (Camera.main != null)
        {
            var cameraData = Camera.main.GetUniversalAdditionalCameraData();
            if (cameraData != null)
            {
                cameraData.renderPostProcessing = isPostProcessingEnabled;
            }
        }
    }

    void UpdatePostProcessButtonText()
    {
        if (postProcessButtonText != null)
        {
            postProcessButtonText.text = isPostProcessingEnabled ? "エフェクト: <color=#00FF88>ON</color>" : "エフェクト: <color=#FF1744>OFF</color>";
        }
    }

    public void OpenCredit() { if (creditPanel != null) creditPanel.SetActive(true); }
    public void CloseCredit() { if (creditPanel != null) creditPanel.SetActive(false); }

    public void OpenSettings() 
    { 
        if (settingsPanel != null) settingsPanel.SetActive(true); 
        if (openSettingsButton != null) openSettingsButton.SetActive(false); 
        if (subtitleTextObj != null) subtitleTextObj.SetActive(false); 
    }

    public void CloseSettings() 
    { 
        if (settingsPanel != null) settingsPanel.SetActive(false); 
        if (creditPanel != null) creditPanel.SetActive(false);
        if (openSettingsButton != null) openSettingsButton.SetActive(true); 
        if (subtitleTextObj != null && !ScoreManager.isGameStarted) subtitleTextObj.SetActive(true); 
    }
}