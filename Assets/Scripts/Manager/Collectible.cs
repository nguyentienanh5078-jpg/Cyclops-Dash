using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField]
    private CollectibleData data;
    private void Start()
    {
        LevelManager.Instance.Register(data);
    }
        private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player == null) return;

        LevelManager.Instance.Collect(data);
        Destroy(gameObject);
    }
}