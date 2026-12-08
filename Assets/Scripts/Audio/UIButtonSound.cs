using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIButtonSound : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(PlayClick);
    }
    private void PlayClick()
    {
        AudioManager.Instance?.PlaySFX(SoundType.Click);
    }
}
