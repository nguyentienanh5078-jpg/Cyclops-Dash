using UnityEngine;

public class DoubleCoinBooster : MonoBehaviour
{
    [SerializeField] private float duration = 10f;
    [SerializeField] private float durationPerLevel = 5f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player =
            other.GetComponent<PlayerController>();

        if (player == null) return;
        int level = PlayerPrefs.GetInt("DoubleCoinLevel", 1);
        float upgradedDuration = duration + (level - 1) * durationPerLevel;
        CoinManager.Instance.ActivateDoubleCoin(upgradedDuration);
        AudioManager.Instance?.PlaySFX(SoundType.PowerUp);
        Destroy(gameObject);
    }
}