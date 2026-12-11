using UnityEngine;
using UnityEngine.UI;

public class GameDirector : MonoBehaviour
{
    [Header("UI 元件")]
    public Text moneyText;
    public Text timerText;

    [Header("控制對象")]
    public CoinFactory factory;
    public PlayerController player;

    [Header("遊戲設定")]
    public float timeLimit = 60.0f;

    private float remainingTime;
    private int money = 0;
    private bool isGameOver = false;

    void Start()
    {
        remainingTime = timeLimit;
        UpdateUI();
    }

    public void AddMoney(int amount)
    {
        if (isGameOver)
        {
            return;
        }

        money += amount;
        UpdateUI();
    }

    void Update()
    {
        if (isGameOver)
        {
            return;
        }

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            isGameOver = true;

            if (factory != null)
            {
                factory.isSpawning = false;
            }
            if (player != null)
            {
                player.canMove = false;
            }
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (moneyText != null)
        {
            moneyText.text = "Money: $" + money;
        }
        if (timerText != null)
        {
            timerText.text = "Time: " + remainingTime.ToString("F1");
        }
    }
}