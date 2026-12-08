using UnityEngine;

public class SpikeTriggerZone : MonoBehaviour
{
    [SerializeField] private SpikeTrap spike;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            spike.ActivateSpike();
        }
    }
}