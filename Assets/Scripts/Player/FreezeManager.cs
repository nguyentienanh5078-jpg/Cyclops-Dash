using UnityEngine;

public class FreezeManager : MonoBehaviour
{
    public static FreezeManager Instance;
    public bool IsFrozen { get; private set; }
    private float freezeTimer;
    private float freezeDuration;
    public float FreezeTimer => freezeTimer;
    public float FreezeDuration => freezeDuration;
    private void Awake()
    {
        Instance = this;
    }
    private void Update()
    {
        if (!IsFrozen)
            return;
        freezeTimer -= Time.deltaTime;
        if (freezeTimer <= 0f)
        {
            IsFrozen = false;
        }
    }
    public void ActivateFreeze(float duration)
    {
        IsFrozen = true;
        freezeTimer = duration;
        freezeDuration = duration;
    }
}