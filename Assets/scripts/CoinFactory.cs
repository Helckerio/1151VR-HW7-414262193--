using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [Header("硬幣 Prefab 綁定")]
    public GameObject goldCoinPrefab;
    public GameObject silverCoinPrefab;
    public GameObject copperCoinPrefab;

    [Header("可調整參數 (Interval / Speed / Rate)")]
    public float interval = 0.8f;
    public float speed = 4.0f;
    [Range(0f, 1f)]
    public float goldRate = 0.15f;    // 金幣機率 15%
    [Range(0f, 1f)]
    public float silverRate = 0.35f;  // 銀幣機率 35%（其餘 50% 為銅幣）

    [Header("生成範圍")]
    public float minX = -5.5f;
    public float maxX = 5.5f;
    public float spawnY = 7.0f;

    public bool isSpawning = true;
    private float delta = 0f;

    void Update()
    {
        if (!isSpawning)
        {
            return;
        }

        delta += Time.deltaTime;
        if (delta >= interval)
        {
            delta = 0f;
            SpawnCoin();
        }
    }

    private void SpawnCoin()
    {
        float r = Random.value;
        GameObject prefabToSpawn;

        if (r < goldRate)
        {
            prefabToSpawn = goldCoinPrefab;
        }
        else if (r < goldRate + silverRate)
        {
            prefabToSpawn = silverCoinPrefab;
        }
        else
        {
            prefabToSpawn = copperCoinPrefab;
        }

        if (prefabToSpawn == null)
        {
            return;
        }

        float randomX = Random.Range(minX, maxX);
        GameObject coin = Instantiate(prefabToSpawn, new Vector3(randomX, spawnY, 0f), prefabToSpawn.transform.rotation);

        CoinController controller = coin.GetComponent<CoinController>();
        if (controller != null)
        {
            controller.dropSpeed = speed;
        }
    }
}