using UnityEngine;

public class CoinItem : MonoBehaviour
{
    public int value = 10;
    public float fallSpeed = 5f;
    public float destroyY = -7f;

    [Header("Sound")]
    public AudioClip collectSound;
    [Range(0f, 1f)]
    public float soundVolume = 1f;

    private bool collected = false;

    void Update()
    {
        if (GameDirector.Instance != null &&
            GameDirector.Instance.IsGameOver)
            return;

        // 向下掉落
        transform.Translate(
            Vector3.down * fallSpeed * Time.deltaTime,
            Space.World
        );

        // 掉出画面自动销毁
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            // 播放收集音效
            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    collectSound,
                    transform.position,
                    soundVolume
                );
            }

            // 增加金钱
            GameDirector.Instance.AddMoney(value);

            // 销毁硬币
            Destroy(gameObject);
        }
    }
}