using UnityEngine;

public class CoinController : MonoBehaviour
{
    [Header("硬幣參數")]
    public float dropSpeed = 4.0f;
    public int coinValue = 10;
    public float destroyY = -2.0f;

    void Update()
    {
        // 從上方往下掉落
        transform.Translate(0f, -dropSpeed * Time.deltaTime, 0f, Space.World);

        // 掉出畫面自動銷毀
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // 被角色接住時觸發事件，通知角色加錢並銷毀硬幣
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null)
        {
            player.CatchCoin(coinValue);
            Destroy(gameObject);
        }
    }
}