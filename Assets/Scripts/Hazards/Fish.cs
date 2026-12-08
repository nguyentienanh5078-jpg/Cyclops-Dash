using UnityEngine;

public class Fish : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Collider2D damageCollider;
    [SerializeField] private float smallDuration = 1f;
    [SerializeField] private float bigDuration = 1f;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private bool isBig;
    private float timer;

    private void Start()
    {
        SetSmall();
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
        timer += Time.deltaTime;
        if (!isBig)
        {
            if (timer >= smallDuration)
            {
                SetBig();
            }
        }
        else
        {
            if (timer >= bigDuration)
            {
                SetSmall();
            }
        }
    }

    private void SetSmall()
    {
        isBig = false;
        timer = 0f;
        animator.SetBool("IsBig", false);
        damageCollider.enabled = false;
    }

    private void SetBig()
    {
        isBig = true;
        timer = 0f;
        animator.SetBool("IsBig", true);
        damageCollider.enabled = true;
        AudioManager.Instance?.PlaySFX(SoundType.Fish);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isBig)
            return;
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null)
            return;
        player.TakeDamage();
    }
}