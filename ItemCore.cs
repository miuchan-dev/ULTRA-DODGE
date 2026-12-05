using UnityEngine;

public class ItemCore : MonoBehaviour
{
    public float baseSpeed = 10f;

    void Update()
    {
        // 障害物と同じ速度で手前に流れる
        float currentSpeed = baseSpeed * ScoreManager.GameSpeed;
        transform.Translate(Vector3.back * currentSpeed * Time.deltaTime, Space.World);

        // クルクルとオシャレに自転する
        transform.Rotate(Vector3.up * 180f * Time.deltaTime);

        // 画面外で消去
        if (transform.position.z < -5f)
        {
            Destroy(gameObject);
        }
    }
}