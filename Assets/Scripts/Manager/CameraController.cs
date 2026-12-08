using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    private Vector3 Offset;
    void Start()
    {
        Offset = transform.position - playerTransform.position;
    }
    void Update()
    {
        if(playerTransform == null) return;
        transform.position = playerTransform.position + Offset;
    }
}
