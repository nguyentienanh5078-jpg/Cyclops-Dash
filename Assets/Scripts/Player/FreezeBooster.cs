using UnityEngine;

public class FreezeBooster : MonoBehaviour
{
    [SerializeField] private float duration = 10f;
    [SerializeField] private float durationPerLevel = 5f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player == null) return;
        int level = PlayerPrefs.GetInt("FreezeLevel", 1);
        float upgradedDuration = duration + (level - 1) * durationPerLevel;
        FreezeManager.Instance.ActivateFreeze(upgradedDuration);
        AudioManager.Instance?.PlaySFX(SoundType.PowerUp);
        Destroy(gameObject);
    }
}