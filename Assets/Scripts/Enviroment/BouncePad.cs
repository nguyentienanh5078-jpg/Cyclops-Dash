using UnityEngine;
using UnityEngine.Rendering.Universal;

public enum BounceType
{
    Slash,  // /
    BackSlash // \
}

public class BouncePad : MonoBehaviour
{
    public BounceType bounceType;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player =
            other.GetComponent<PlayerController>();

        if (player == null)
            return;

        player.Bounce(
            bounceType,
            transform.position
        );
    }
}