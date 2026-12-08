using System.Collections;
using NUnit.Framework;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;
    [SerializeField] private float moveSpeed = 15f;
    [SerializeField] private LayerMask obstacleMask;

    [SerializeField] private GameObject idleVisual;
    [SerializeField] private GameObject dashVisual;

    [SerializeField] private TrailRenderer trailRenderer;
    [SerializeField] private GameObject deathEffectPrefab;
    [SerializeField] private GameObject shieldVisual;
    [SerializeField] private float shieldDuration = 10f;
    [SerializeField] private float shieldDurationPerLevel = 5f;
    public float ShieldTimer => shieldTimer;
    public float ShieldDuration => shieldDuration;
    public bool HasShield => hasShield;

    private bool hasShield;
    private float shieldTimer;
    private Vector2 currentDirection;
    private bool isMoving;
    private Vector3 lastSafePosition;

    [Header("Collectible Detection")]
    [SerializeField] private LayerMask collectibleMask;
    private void Awake()
    {
        Instance = this;
        int level = PlayerPrefs.GetInt("ShieldLevel", 1);
        shieldDuration += (level - 1) * shieldDurationPerLevel;
    }

    void Start()
    {
        lastSafePosition = transform.position;
        shieldVisual.SetActive(false);
        idleVisual.SetActive(true);
        dashVisual.SetActive(false);
        trailRenderer.emitting = false;
    }

    private void Update()
    {
        if (hasShield)
        {
            shieldTimer -= Time.deltaTime;
            if (shieldTimer <= 0f)
            {
                DisableShield();
            }
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TryActivateShield();
        }
        if (isMoving) return;

        if (Input.GetKeyDown(KeyCode.W))
            Move(Vector2.up);

        else if (Input.GetKeyDown(KeyCode.S))
            Move(Vector2.down);

        else if (Input.GetKeyDown(KeyCode.A))
            Move(Vector2.left);

        else if (Input.GetKeyDown(KeyCode.D))
            Move(Vector2.right);
    }

    
    private void Move(Vector2 direction)
    {
        currentDirection = direction;
        RotatePlayer(direction);
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            direction,
            100f,
            obstacleMask
        );

        if (!hit.collider) return;
        Vector2 targetPosition = hit.point - direction * 0.5f;
        AudioManager.Instance?.PlaySFX(SoundType.Dash);
        StartDashEffect();
        StartCoroutine(MoveRoutine(
            targetPosition,
            hit.collider.CompareTag("Wall")
        ));
    }

    private IEnumerator MoveRoutine(Vector2 targetPosition, bool hitWall)
    {
        isMoving = true;

        while (Vector2.Distance(transform.position, targetPosition) > 0.01f)
        {
            Vector2 oldPosition = transform.position;

            Vector2 newPosition = Vector2.MoveTowards(
                oldPosition,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            CheckCollectibles(oldPosition, newPosition);

            transform.position = newPosition;

            yield return null;
        }

        Vector2 oldFinalPosition = transform.position;

        CheckCollectibles(oldFinalPosition, targetPosition);

        transform.position = targetPosition;

        if (hitWall)
        {
            AudioManager.Instance?.PlaySFX(SoundType.WallImpact);
        }

        lastSafePosition = transform.position;

        StopDashEffect();

        isMoving = false;
    }

    public bool IsDead { get; private set; }
    public void TakeDamage()
    {
        if (IsDead) return;
        if (hasShield)
        {
            BreakShield();
            return;
        }
        IsDead = true;
        Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
        GameManager.Instance.LoseLevel();
        Destroy(gameObject);
        
    }

    private void RotatePlayer(Vector2 direction)
    {
        if (direction == Vector2.right)
            transform.rotation = Quaternion.Euler(0, 0, 90);

        else if (direction == Vector2.down)
            transform.rotation = Quaternion.Euler(0, 0, 0);

        else if (direction == Vector2.left)
            transform.rotation = Quaternion.Euler(0, 0, 270);

        else if (direction == Vector2.up)
            transform.rotation = Quaternion.Euler(0, 0, 180);
    }

    private void StartDashEffect()
    {
        idleVisual.SetActive(false);
        dashVisual.SetActive(true);
        trailRenderer.emitting = true;
    }
    private void StopDashEffect()
    {
        dashVisual.SetActive(false);
        idleVisual.SetActive(true);
        trailRenderer.emitting = false;
    }
    public void Bounce(BounceType type, Vector3 bouncePadPosition)
    {
        transform.position = bouncePadPosition;
        Vector2 newDirection = currentDirection;

        if(type == BounceType.Slash)
        {
            if(currentDirection == Vector2.right)
                newDirection = Vector2.up;

            else if(currentDirection == Vector2.up)
                newDirection = Vector2.right;

            else if(currentDirection == Vector2.left)
                newDirection = Vector2.down;

            else if(currentDirection == Vector2.down)
                newDirection = Vector2.left;
        }
        else
        {
            if(currentDirection == Vector2.right)
                newDirection = Vector2.down;

            else if(currentDirection == Vector2.down)
                newDirection = Vector2.right;

            else if(currentDirection == Vector2.left)
                newDirection = Vector2.up;

            else if(currentDirection == Vector2.up)
                newDirection = Vector2.left;
        }
        StopAllCoroutines();
        isMoving = false;
        Move(newDirection);
    }
    private bool isTeleporting;
    public void Teleport(Vector3 destination)
    {
        if (isTeleporting)
            return;
        isTeleporting = true;
        StopAllCoroutines();
        transform.position = destination;
        isMoving = false;
        Invoke(nameof(ContinueAfterTeleport), 0.05f);
    }
    private void ContinueAfterTeleport()
    {
        isMoving = false;
        Move(currentDirection);
        Invoke(nameof(ResetTeleport), 0.01f);
    }
    private void ResetTeleport()
    {
        isTeleporting = false;
    }
    public void TryActivateShield()
    {
        if (hasShield)
            return;
        if (CoinManager.Instance == null)
            return;
        if (!CoinManager.Instance.SpendShield())
        {
            AudioManager.Instance?.PlaySFX(SoundType.ErrorNotification);
            return;
        }
        hasShield = true;
        shieldTimer = shieldDuration;
        AudioManager.Instance?.PlaySFX(SoundType.PowerUp);
        shieldVisual.SetActive(true);
    }
    private void BreakShield()
    {
        DisableShield();
        StopAllCoroutines();
        transform.position = lastSafePosition;
        isMoving = false;
        StopDashEffect();
    }
    private void DisableShield()
    {
        hasShield = false;
        shieldTimer = 0f;
        shieldVisual.SetActive(false);
    }
    private void CheckCollectibles(Vector2 start, Vector2 end)
    {
        Vector2 direction = end - start;
        float distance = direction.magnitude;

        if (distance <= 0f) return;

        RaycastHit2D[] hits = Physics2D.BoxCastAll(
            start,
            GetComponent<BoxCollider2D>().size,
            transform.eulerAngles.z,
            direction.normalized,
            distance,
            collectibleMask
        );

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null) continue;

            hit.collider.SendMessage(
                "OnTriggerEnter2D",
                GetComponent<Collider2D>(),
                SendMessageOptions.DontRequireReceiver
            );
        }
    }
}