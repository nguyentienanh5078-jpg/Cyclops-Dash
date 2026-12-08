using UnityEngine;

public class WinGate : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player == null) return;
        GameManager.Instance.WinLevel();
    }
}