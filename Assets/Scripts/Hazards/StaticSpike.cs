using UnityEngine;

public class StaticSpike : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player =
            other.GetComponent<PlayerController>();

        if (player == null)
            return;

        player.TakeDamage();
    }
}