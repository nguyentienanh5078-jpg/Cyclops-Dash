using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    private int totalDots;
    private int collectedDots;
    private int collectedCoins;
    private int collectedStars;
    public int TotalDots => totalDots;
    public int CollectedDots => collectedDots;
    public int CollectedStars => collectedStars;
    private bool bonusRewarded;

    [Header("Levels")]
    [SerializeField] private GameObject[] levels;
    [SerializeField] private Transform levelRoot;
    private GameObject currentLevel;

    private void Awake()
    {
        Debug.Log("LevelManager Awake");
        Instance = this;
    }
    private void Start()
    {
        Debug.Log("Start Called");
        int currentLevel =
            PlayerPrefs.GetInt("CurrentLevel",1);
            Debug.Log("Loaded Level " + currentLevel);
        LoadLevel(currentLevel);
    }
    public void LoadLevel(int levelIndex)
    {
        Debug.Log("LoadLevel Called");
        if(currentLevel != null)
        {
            Destroy(currentLevel);
        }
        Debug.Log(levels[levelIndex - 1]);
        currentLevel = Instantiate(
            levels[levelIndex - 1],
            levelRoot
        );
    }
    public void Register(
        CollectibleData data)
    {
        switch(data.collectibleType)
        {
            case CollectibleType.Dot:
                totalDots++;
                break;
        }
    }

    public void Collect(CollectibleData data)
    {
        switch(data.collectibleType)
        {
            case CollectibleType.Dot:
                AudioManager.Instance?.PlaySFX(SoundType.DotPickup);
                collectedDots++;
                UIManager.Instance.UpdateDotProgress(
                    collectedDots,
                    totalDots
                );

                if(collectedDots >= totalDots)
                {
                    Debug.Log("All dots collected");
                }
                break;

            case CollectibleType.Coin:
                AudioManager.Instance?.PlaySFX(SoundType.CoinPickup);
                CoinManager.Instance.AddCoins(data.value);
                break;

            case CollectibleType.Star:
                AudioManager.Instance?.PlaySFX(SoundType.StarPickup);
                collectedStars += data.value;
                UIManager.Instance.UpdateStars(collectedStars);
                break;
        }
    }
    public bool GiveDotBonus()
    {
        if (bonusRewarded) return false;
        if (collectedDots < totalDots) return false;
        bonusRewarded = true;
        CoinManager.Instance.AddCoins(50);
        return true;
    }
}