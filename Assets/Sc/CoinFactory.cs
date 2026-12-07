
using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [Header("Coin Prefabs")]
    public GameObject goldPrefab;
    public GameObject silverPrefab;
    public GameObject bronzePrefab;

    [Header("Factory Settings")]
    public float interval = 1.5f;
    public float speed = 5f;

    [Header("Spawn Position")]
    public float minX = -8f;
    public float maxX = 8f;
    public float spawnY = 7f;
    public float spawnZ = 0f;

    [Header("Spawn Rate (Weight)")]
    public float goldRate = 10f;
    public float silverRate = 30f;
    public float bronzeRate = 60f;

    private float timer = 0f;

    void Update()
    {
        if (GameDirector.Instance == null ||
            GameDirector.Instance.IsGameOver)
            return;

        timer += Time.deltaTime;

        if (timer >= interval)
        {
            SpawnCoin();
            timer = 0f;
        }
    }

    void SpawnCoin()
    {
        // 随机生成位置
        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPos = new Vector3(
            randomX, spawnY, spawnZ
        );

        // 根据权重随机选择硬币
        float totalRate =
            goldRate + silverRate + bronzeRate;

        float randomValue = Random.Range(0f, totalRate);

        GameObject selectedPrefab;

        if (randomValue < goldRate)
        {
            selectedPrefab = goldPrefab;
        }
        else if (randomValue < goldRate + silverRate)
        {
            selectedPrefab = silverPrefab;
        }
        else
        {
            selectedPrefab = bronzePrefab;
        }

        // 生成物件
        GameObject coin = Instantiate(
            selectedPrefab,
            spawnPos,
            Quaternion.identity
        );

        // 设置下落速度
        CoinItem item = coin.GetComponent<CoinItem>();

        if (item != null)
        {
            item.fallSpeed = speed;
        }
    }
}
