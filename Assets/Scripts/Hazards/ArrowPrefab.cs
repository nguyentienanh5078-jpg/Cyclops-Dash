using UnityEngine;

public class Arrow : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private GameObject breakEffectPrefab;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private void Update()
    {
        if (FreezeManager.Instance.IsFrozen)
        {
            spriteRenderer.color = new Color(0.5f, 1f, 1f);
            return;
        }
        spriteRenderer.color = Color.white;
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            player.TakeDamage();

            Destroy(gameObject);

            return;
        }

        if (other.CompareTag("Wall"))
        {
            AudioManager.Instance?.PlaySFX(SoundType.WallImpact);
            Instantiate(breakEffectPrefab, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }
}