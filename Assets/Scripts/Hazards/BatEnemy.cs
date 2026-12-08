using UnityEngine;

public class BatEnemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;

    [SerializeField] private bool moveHorizontal = true;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;
    private Vector2 moveDirection;

    private void Start()
    {
        moveDirection =
            moveHorizontal ?
            Vector2.right :
            Vector2.up;
    }

    private void Update()
    {
        if (FreezeManager.Instance.IsFrozen)
        {
            spriteRenderer.color = new Color(0.5f, 1f, 1f);
            animator.speed = 0f;
            return;
        }
        animator.speed = 1f;
        spriteRenderer.color = Color.white;
        transform.Translate(
            moveDirection * moveSpeed * Time.deltaTime,
            Space.World
        );
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Wall"))
            return;
        AudioManager.Instance?.PlaySFX(SoundType.WallImpact);
        moveDirection *= -1;
        FlipSprite();
    }

    private void FlipSprite()
    {
        Vector3 scale = transform.localScale;

        scale.x *= -1;

        transform.localScale = scale;
    }
}