using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private bool isGameEnded;
    private void Awake()
    {
        Instance = this;
    }
    public void WinLevel()
    {
        if (isGameEnded) return;
        isGameEnded = true;
        AudioManager.Instance?.PlaySFX(SoundType.LevelComplete);
        UIManager.Instance.ShowWinPanel();
        Time.timeScale = 0f;
    }
    public void LoseLevel()
    {
        if (isGameEnded) return;
        isGameEnded = true;
        AudioManager.Instance?.StopMusic();
        AudioManager.Instance?.PlaySFX(SoundType.LevelFailed);
        UIManager.Instance.ShowLosePanel();
    }
}