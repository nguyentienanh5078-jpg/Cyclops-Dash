using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;
    private int coins;
    public int Coins => coins;
    private int shields;
    public int Shields => shields;
    private bool doubleCoinActive;
    private float doubleCoinTimer;
    private float doubleCoinDuration;

    public bool DoubleCoinActive => doubleCoinActive;
    public float DoubleCoinTimer => doubleCoinTimer;
    public float DoubleCoinDuration => doubleCoinDuration;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadCoins();
            LoadShields();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Update()
    {
        if (!doubleCoinActive)
            return;

        doubleCoinTimer -= Time.deltaTime;

        if (doubleCoinTimer <= 0)
        {
            doubleCoinActive = false;
        }
    }

    public void AddCoins(int amount)
    {
        if (doubleCoinActive)
        {
            amount *= 2;
        }
        coins += amount;
        SaveCoins();
        UIManager.Instance?.UpdateCoin(coins);
    }
    public bool SpendCoins(int amount)
    {
        if (coins < amount)
            return false;
        coins -= amount;
        SaveCoins();
        UIManager.Instance?.UpdateCoin(coins);
        return true;
    }
    private void SaveCoins()
    {
        PlayerPrefs.SetInt("Coins", coins);
    }
    private void LoadCoins()
    {
        coins = PlayerPrefs.GetInt("Coins", 0);
    }
    public void ActivateDoubleCoin(float duration)
    {
        doubleCoinActive = true;
        doubleCoinTimer = duration;
        doubleCoinDuration = duration;
    }
    public void AddShields(int amount)
    {
        shields += amount;
        SaveShields();
        UIManager.Instance?.UpdateShieldCount(shields);
    }
    public bool SpendShield()
    {
        if (shields <= 0)
            return false;
        shields--;
        SaveShields();
        UIManager.Instance?.UpdateShieldCount(shields);
        return true;
    }

    private void SaveShields()
    {
        PlayerPrefs.SetInt("OwnedShields", shields);
        PlayerPrefs.Save();
    }

    private void LoadShields()
    {
        shields = PlayerPrefs.GetInt("OwnedShields", 0);
    }
}