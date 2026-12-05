using UnityEngine;
using TMPro;

public class BlinkText : MonoBehaviour
{
    [Header("点滅の速さ")]
    public float blinkSpeed = 2.0f; // 数字を大きくすると速く点滅

    [Header("透明度の範囲")]
    [Range(0f, 1f)] public float minAlpha = 0.2f; // 一番薄いときの透明度
    [Range(0f, 1f)] public float maxAlpha = 1.0f; // 一番濃いときの透明度

    private TextMeshProUGUI tmpText;
    private Color originalColor;

    void Awake()
    {
        tmpText = GetComponent<TextMeshProUGUI>();
        if (tmpText != null)
        {
            originalColor = tmpText.color;
        }
    }

    void Update()
    {
        if (tmpText == null) return;

        // Time.unscaledTime を使用しているため、タイトル画面（時間停止中）でも滑らかに動く！
        // Mathf.PingPong で 0 〜 1 を往復
        float t = Mathf.PingPong(Time.unscaledTime * blinkSpeed, 1f);
        
        // 透明度（Alpha）を滑らかに変化（呼吸するように点滅）
        float currentAlpha = Mathf.Lerp(minAlpha, maxAlpha, t);

        Color c = tmpText.color;
        c.a = currentAlpha;
        tmpText.color = c;
    }

    // オブジェクトが非表示になったときに透明度を元に戻しておく安全処理
    void OnDisable()
    {
        if (tmpText != null)
        {
            Color c = tmpText.color;
            c.a = originalColor.a;
            tmpText.color = c;
        }
    }
}