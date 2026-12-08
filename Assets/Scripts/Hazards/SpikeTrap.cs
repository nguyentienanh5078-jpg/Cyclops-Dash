using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    [SerializeField] private GameObject spikeObject;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private bool activated;
    private bool spikeSoundPlayed;
    private float timer;

    private void Start()
    {
        spikeObject.SetActive(false);
    }
    private void Update()
    {
        if (FreezeManager.Instance.IsFrozen)
        {
            spriteRenderer.color = new Color(0.5f, 1f, 1f);
            return;
        }
        spriteRenderer.color = Color.white;

        if (!activated) return;

        timer += Time.deltaTime;

        if (timer >= 0.6f && timer < 1.2f)
        {
            spikeObject.SetActive(true);
            if (!spikeSoundPlayed)
            {
                AudioManager.Instance?.PlaySFX(SoundType.SpikeExtend);
                spikeSoundPlayed = true;
            }
        }

        if (timer >= 1.2f)
        {
            spikeObject.SetActive(false);
            activated = false;
            timer = 0f;
        }
    }
    public void ActivateSpike()
    {
        if (activated) return;
        activated = true;
        timer = 0f;
        spikeSoundPlayed = false;
    }
}
