using TMPro;
using UnityEngine;

public class UpgradeCardUI : MonoBehaviour
{
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text time1Text;
    [SerializeField] private TMP_Text time2Text;
    [SerializeField] private TMP_Text coinText;

    [SerializeField] private string saveKey;

    [SerializeField] private float baseDuration = 10f;
    [SerializeField] private float durationPerLevel = 5f;

    [SerializeField] private int baseCost = 200;
    [SerializeField] private int costPerLevel = 100;

    private int level;

    private void Start()
    {
        level = PlayerPrefs.GetInt(saveKey, 1);
        RefreshUI();
    }

    public void Upgrade()
    {
        int cost =
        baseCost + (level - 1) * costPerLevel;
    if (!CoinManager.Instance.SpendCoins(cost))
    {
        AudioManager.Instance?.PlaySFX(SoundType.ErrorNotification);
        HomeUIManager.Instance.ShowShopPanel();
        return;
    }
    AudioManager.Instance?.PlaySFX(SoundType.PurchaseSuccess);
    HomeUIManager.Instance.RefreshCoinUI();
    level++;
    PlayerPrefs.SetInt(saveKey, level);
    RefreshUI();
    }
    private void RefreshUI()
    {
        float currentDuration =
            baseDuration +
            (level - 1) * durationPerLevel;
        float nextDuration =
            currentDuration + durationPerLevel;
        int currentCost =
            baseCost +
            (level - 1) * costPerLevel;
        levelText.text =
            "Lv." + level;
        time1Text.text =
            currentDuration + "s";
        time2Text.text =
            nextDuration + "s";
        coinText.text =
            currentCost.ToString();
    }
}