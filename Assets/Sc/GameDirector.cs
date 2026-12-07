
using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    public static GameDirector Instance;

    [Header("Game Settings")]
    public float gameTime = 60f;

    [Header("UI References")]
    public TMP_Text moneyText;
    public TMP_Text timerText;
    public TMP_Text gameOverText;

    private int money = 0;
    private float remainingTime;

    public bool IsGameOver { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        remainingTime = gameTime;
        IsGameOver = false;

        UpdateMoneyUI();
        UpdateTimerUI();

        gameOverText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (IsGameOver) return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0)
        {
            remainingTime = 0;
            EndGame();
        }

        UpdateTimerUI();
    }

    // 接收角色通知，增加金钱
    public void AddMoney(int amount)
    {
        if (IsGameOver) return;

        money += amount;
        UpdateMoneyUI();
    }

    // 更新金钱 UI
    void UpdateMoneyUI()
    {
        moneyText.text = "Money: " + money;
    }

    // 更新倒计时 UI
    void UpdateTimerUI()
    {
        timerText.text =
            "Time: " + Mathf.CeilToInt(remainingTime);
    }

    // 游戏结束
public void EndGame()
{
    if (IsGameOver) return;

    IsGameOver = true;

    gameOverText.gameObject.SetActive(true);
    gameOverText.text =
        "Game Over!\nTotal Money: " + money;

    Debug.Log("Game Over! Total Money: " + money);
}
}
