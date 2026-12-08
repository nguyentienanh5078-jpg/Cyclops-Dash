using UnityEngine;

public class DartTrap : MonoBehaviour
{
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private Transform spawnPoint;

    [SerializeField] private float shootInterval = 2.5f;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private float timer;

    private void Update()
    {
        if (FreezeManager.Instance.IsFrozen)
        {
            spriteRenderer.color = new Color(0.5f, 1f, 1f);
            return;
        }
        spriteRenderer.color = Color.white;
        if (FreezeManager.Instance.IsFrozen) return;
        timer += Time.deltaTime;
        if (timer >= shootInterval)
        {
            timer = 0f;
            Shoot();
        }
    }

    private void Shoot()
    {
        Instantiate(
            arrowPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );
        AudioManager.Instance?.PlaySFX(SoundType.DartShoot);
    }
}