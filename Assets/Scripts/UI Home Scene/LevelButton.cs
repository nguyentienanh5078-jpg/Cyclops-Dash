
using UnityEngine;

public class LevelButton : MonoBehaviour
{
    [SerializeField] private int levelIndex;
    public void PlayLevel()
    {
        HomeUIManager.Instance.ShowLevelInfo(levelIndex);
    }
}
