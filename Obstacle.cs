using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("移動速度")]
    public float baseSpeed = 10f; 

    [HideInInspector] public bool isDodged = false;

    // ★スライド移動用パラメータ
    [HideInInspector] public bool isMoving = false;
    [HideInInspector] public float startX = 0f;
    [HideInInspector] public float targetX = 0f;

    void Start()
    {
        Renderer ren = GetComponent<Renderer>();
        if (ren != null)
        {
            ren.material.color = ScoreManager.CurrentObstacleColor;
            ren.material.EnableKeyword("_EMISSION");
            ren.material.SetColor("_EmissionColor", ScoreManager.CurrentObstacleColor * 1.5f);
        }
    }

    void Update()
    {
        float currentSpeed = baseSpeed * ScoreManager.GameSpeed;
        transform.Translate(Vector3.back * currentSpeed * Time.deltaTime);

        // ★スライド移動：Zが42mから18mに近づく間に、隣のレーンへスムーズに車線変更する！
        if (isMoving)
        {
            float progress = Mathf.InverseLerp(30f, 10f, transform.position.z);
            float newX = Mathf.Lerp(startX, targetX, Mathf.SmoothStep(0f, 1f, progress));
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
        }

        if (transform.position.z < -5)
        {
            Destroy(gameObject);
        }
    }
}