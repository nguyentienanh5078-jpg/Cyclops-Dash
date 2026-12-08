using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HomeUIManager : MonoBehaviour
{
    public static HomeUIManager Instance;

    [Header("Panels")]
    [SerializeField] private GameObject levelMapPanel;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private GameObject notEnoughCoinPanel;
    [SerializeField] private GameObject purchaseSuccessfullyPanel;
    [SerializeField] private GameObject settingPanel;
    [SerializeField] private GameObject settingsPopup;
    [SerializeField] private TMP_Text coinText;

    [Header("Level Info Panel")]
    [SerializeField] private GameObject levelInfoPanel;
    [SerializeField] private TMP_Text stageText;
    [SerializeField] private Image star1;
    [SerializeField] private Image star2;
    [SerializeField] private Image star3;
    [SerializeField] private Sprite grayStar;
    [SerializeField] private Sprite yellowStar;
    [Header("QR Payment")]
    [SerializeField] private GameObject qrPaymentPanel;

    private int selectedLevel;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        ShowLevelPanel();
        settingsPopup.SetActive(false);
        levelInfoPanel.SetActive(false);
        notEnoughCoinPanel.SetActive(false);
        purchaseSuccessfullyPanel.SetActive(false);
        RefreshCoinUI();
    }
      public void RefreshCoinUI()
    {
        coinText.text = CoinManager.Instance.Coins.ToString();
    }

    public void ShowLevelPanel()
    {
        levelMapPanel.SetActive(true);
        shopPanel.SetActive(false);
        upgradePanel.SetActive(false);
        settingPanel.SetActive(false);
        RefreshCoinUI();
    }

    public void ShowShopPanel()
    {
        levelMapPanel.SetActive(false);
        shopPanel.SetActive(true);
        upgradePanel.SetActive(false);
        settingPanel.SetActive(false);
        levelInfoPanel.SetActive(false);
        notEnoughCoinPanel.SetActive(false);
        RefreshCoinUI();
    }

    public void ShowUpgradePanel()
    {
        levelMapPanel.SetActive(false);
        shopPanel.SetActive(false);
        upgradePanel.SetActive(true);
        settingPanel.SetActive(false);
        RefreshCoinUI();
    }
    public void OpenSettings()
    {
        settingsPopup.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPopup.SetActive(false);
    }

    public void ShowLevelInfo(int levelIndex)
    {
        selectedLevel = levelIndex;
        levelInfoPanel.SetActive(true);
        stageText.text = "STAGE " + levelIndex;
        int stars = PlayerPrefs.GetInt("BestStars_Level_" + levelIndex, 0);

        star1.sprite = stars >= 1 ? yellowStar : grayStar;
        star2.sprite = stars >= 2 ? yellowStar : grayStar;
        star3.sprite = stars >= 3 ? yellowStar : grayStar;
    }

    public void StartSelectedLevel()
    {
        if (selectedLevel <= 0) return;
        PlayerPrefs.SetInt("CurrentLevel", selectedLevel);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Gameplay");
    }

    public void CloseLevelInfo()
    {
        levelInfoPanel.SetActive(false);
    }
    public void BuyShield()
    {
        if (CoinManager.Instance == null)
            return;

        if (!CoinManager.Instance.SpendCoins(200))
        {
            AudioManager.Instance?.PlaySFX(SoundType.ErrorNotification);
            ShowNotEnoughCoinPanel();
            return;
        }
        CoinManager.Instance.AddShields(1);
        RefreshCoinUI();
        AudioManager.Instance?.PlaySFX(SoundType.PurchaseSuccess);
        ShowPurchaseNotification();
    }
    public void ShowNotEnoughCoinPanel()
    {
        notEnoughCoinPanel.SetActive(true);
    }
    public void CloseNotEnoughCoinPanel()
    {
        notEnoughCoinPanel.SetActive(false);
    }
    private void ShowPurchaseNotification()
    {
        purchaseSuccessfullyPanel.SetActive(true);
    }

    public void ClosePurchaseSuccessfullyPanel()
    {
        purchaseSuccessfullyPanel.SetActive(false);
    }
    public void GetFreeCoins()
    {
        if (CoinManager.Instance == null)
            return;
        CoinManager.Instance.AddCoins(200);
        RefreshCoinUI();
        AudioManager.Instance?.PlaySFX(SoundType.PurchaseSuccess);
        ShowPurchaseNotification();
    }
    public void ShowQRPayment()
    {
        qrPaymentPanel.SetActive(true);
    }

    public void CloseQRPayment()
    {
        qrPaymentPanel.SetActive(false);
    }
}