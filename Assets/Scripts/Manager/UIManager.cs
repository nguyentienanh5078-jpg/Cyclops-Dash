using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] private Image star1;
    [SerializeField] private Image star2;
    [SerializeField] private Image star3;
    [SerializeField] private Sprite grayStar;
    [SerializeField] private Sprite yellowStar;
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject cdPanel;
    [SerializeField] private TMP_Text cdText;
    [Header("Win Panel")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TMP_Text levelText;
    //[SerializeField] private TMP_Text dotText;
    [SerializeField] private TMP_Text bonusText;
    [SerializeField] private Image dotProgressBar;
    [SerializeField] private Image winStar1;
    [SerializeField] private Image winStar2;
    [SerializeField] private Image winStar3;

    [Header("Lose Panel")]
    [SerializeField] private GameObject losePanel;
    [SerializeField] private TMP_Text loseStageText;

    [SerializeField] private Image shieldFill;
    [SerializeField] private TMP_Text shieldCountText;
    [SerializeField] private Image freezeFill;
    [SerializeField] private Image doubleCoinFill;

    [SerializeField] private GameObject shieldBar;
    [SerializeField] private GameObject freezeBar;
    [SerializeField] private GameObject doubleCoinBar;
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        star1.sprite = grayStar;
        star2.sprite = grayStar;
        star3.sprite = grayStar;
        UpdateCoin(CoinManager.Instance.Coins);
        UpdateShieldCount(CoinManager.Instance.Shields);
        pausePanel.SetActive(false);
        cdPanel.SetActive(false);
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        shieldBar.SetActive(false);
        freezeBar.SetActive(false);
        doubleCoinBar.SetActive(false);
    }
    private void Update()
    {
        UpdateBoosterBars();
    }

    public void UpdateStars(int stars)
    {
        if (stars >= 1)
            star1.sprite = yellowStar;
        if (stars >= 2)
            star2.sprite = yellowStar;
        if (stars >= 3)
            star3.sprite = yellowStar;
    }
    public void UpdateCoin(int coins)
    {
        coinText.text = coins.ToString();
    }
    public void PauseGame()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }
    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        StartCoroutine(ResumeCountdown());
    }
    private IEnumerator ResumeCountdown()
    {
        cdPanel.SetActive(true);
        cdText.text = "3";
        yield return new WaitForSecondsRealtime(1f);
        cdText.text = "2";
        yield return new WaitForSecondsRealtime(1f);
        cdText.text = "1";
        yield return new WaitForSecondsRealtime(1f);
        cdPanel.SetActive(false);
        Time.timeScale = 1f;
    }
    public void ShowWinPanel()
    {
        winPanel.SetActive(true);
        int currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);
        levelText.text = "STAGE " + currentLevel;
       //dotText.text = LevelManager.Instance.CollectedDots +" / " +LevelManager.Instance.TotalDots;
        dotProgressBar.fillAmount = (float)LevelManager.Instance.CollectedDots / LevelManager.Instance.TotalDots;
        UpdateWinStars(LevelManager.Instance.CollectedStars);
        int currentStars = Mathf.Clamp(LevelManager.Instance.CollectedStars, 0, 3);
        string saveKey = "BestStars_Level_" + currentLevel;
        int bestStars = PlayerPrefs.GetInt(saveKey, 0);
        if (currentStars > bestStars)
        {
            PlayerPrefs.SetInt(saveKey, currentStars);
            PlayerPrefs.Save();
        }
        if(LevelManager.Instance.GiveDotBonus())
        {
            bonusText.text = "+50 COINS BONUS";
        }
        else
        {
            bonusText.text = "NO BONUS";
        }
    }
    public void UpdateDotProgress(int collected, int total)
    {
        dotProgressBar.fillAmount = (float)collected / total;
    }
    public void UpdateWinStars(int stars)
    {
        winStar1.sprite =
            stars >= 1 ? yellowStar : grayStar;
        winStar2.sprite =
            stars >= 2 ? yellowStar : grayStar;
        winStar3.sprite =
            stars >= 3 ? yellowStar : grayStar;
    }
    public void ShowLosePanel()
    {
        losePanel.SetActive(true);
        int currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);
        loseStageText.text = "STAGE " + currentLevel;
        Time.timeScale = 0f;
    }
    public void RetryLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void BackToHome()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("HomeScene");
    }
    private void UpdateBoosterBars()
    {
        // SHIELD
        if (PlayerController.Instance != null)
        {
            bool active = PlayerController.Instance.HasShield;
            shieldBar.SetActive(active);

            if (active && PlayerController.Instance.ShieldDuration > 0)
            {
                shieldFill.fillAmount =
                    PlayerController.Instance.ShieldTimer /
                    PlayerController.Instance.ShieldDuration;
            }
        }

        // FREEZE
        if (FreezeManager.Instance != null)
        {
            bool active = FreezeManager.Instance.IsFrozen;
            freezeBar.SetActive(active);

            if (active && FreezeManager.Instance.FreezeDuration > 0)
            {
                freezeFill.fillAmount =
                    FreezeManager.Instance.FreezeTimer /
                    FreezeManager.Instance.FreezeDuration;
            }
        }

        // DOUBLE COIN
        if (CoinManager.Instance != null)
        {
            bool active = CoinManager.Instance.DoubleCoinActive;
            doubleCoinBar.SetActive(active);

            if (active && CoinManager.Instance.DoubleCoinDuration > 0)
            {
                doubleCoinFill.fillAmount =
                    CoinManager.Instance.DoubleCoinTimer /
                    CoinManager.Instance.DoubleCoinDuration;
            }
        }
    }
    public void UpdateShieldCount(int amount)
    {
        if (shieldCountText != null)
        {
            shieldCountText.text = amount.ToString();
        }
    }
}
