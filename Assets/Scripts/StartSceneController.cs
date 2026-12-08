
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class StartSceneController : MonoBehaviour
{
    [Header("Fade")]
    [SerializeField] private Image fadePanel;
    [SerializeField] private float fadeDuration = 1.5f;
    [Header("Scene")]
    [SerializeField] private string homeSceneName = "HomeScene";
    private bool isStarting = false;
    public void StartGame()
    {
        if (isStarting) return;
        StartCoroutine(FadeAndLoadScene());
    }
    private IEnumerator FadeAndLoadScene()
    {
        isStarting = true;
        fadePanel.gameObject.SetActive(true);
        Color color = fadePanel.color;
        color.a = 0;
        fadePanel.color = color;
        float elapsed = 0;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Clamp01(elapsed / fadeDuration);
            fadePanel.color = color;
            yield return null;
        }
        color.a = 1;
        fadePanel.color = color;
        SceneManager.LoadScene(homeSceneName);
    }
}
