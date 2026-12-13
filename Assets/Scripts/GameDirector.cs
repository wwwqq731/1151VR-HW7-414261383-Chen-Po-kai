using UnityEngine;
using UnityEngine.UI;

public class GameDirector : MonoBehaviour
{
    public static GameDirector Instance { get; private set; }
    public Text moneyText;
    public Text timerText;
    public GameObject gameOverPanel;
    public Text finalScoreText;
    [Min(1f)] public float gameLength = 60f;
    public bool IsGameOver { get; private set; }
    private int money;
    private float timeLeft;

    private void Awake()
    {
        Instance = this;
        timeLeft = gameLength;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        UpdateUI();
    }

    private void Update()
    {
        if (IsGameOver) return;
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            IsGameOver = true;
            if (finalScoreText != null) finalScoreText.text = "最終分數：" + money;
            if (gameOverPanel != null) gameOverPanel.SetActive(true);
        }
        UpdateUI();
    }

    public void AddMoney(int amount)
    {
        if (IsGameOver) return;
        money += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (moneyText != null) moneyText.text = "金錢：" + money;
        if (timerText != null) timerText.text = "剩餘時間：" + Mathf.CeilToInt(timeLeft) + " 秒";
    }
}
