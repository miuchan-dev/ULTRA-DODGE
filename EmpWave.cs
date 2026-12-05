using UnityEngine;

public class EmpWave : MonoBehaviour
{
    private float timer = 0f;
    private float duration = 0.35f; // 0.35秒で一気に広がる

    void Update()
    {
        timer += Time.unscaledDeltaTime;
        // 一瞬で半径25mまで巨大化！
        float scale = Mathf.Lerp(1f, 30f, timer / duration);
        transform.localScale = new Vector3(scale, 0.05f, scale);

        if (timer >= duration)
        {
            Destroy(gameObject);
        }
    }
}