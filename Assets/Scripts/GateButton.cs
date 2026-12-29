using System;
using UnityEngine;

public class GateButton : MonoBehaviour
{
    [Header("Puzzle Settings")]
    [SerializeField] private string buttonId;
    [SerializeField] private Sprite inactiveSprite;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private float triggerCooldown = 1f;

    [Header("Sound Settings")]
    [SerializeField] private AudioClip activeClip;
    [SerializeField] private AudioClip inactiveClip;

    private bool state = false;
    private float nextTriggerTime;
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;

    public static event Action<string, bool> OnButtonStateChanged;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerController>() != null && Time.time > nextTriggerTime)
        {
            nextTriggerTime = Time.time + triggerCooldown;
            state = !state;
            OnButtonStateChanged?.Invoke(buttonId, state);

            ChangeSprite();
        }
    }

    private void Awake()
    {
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        audioSource = gameObject.GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (audioSource == null)
        {
            throw new Exception($"No Audiosource available in {gameObject.name}");
        }

        if (activeClip == null)
        {
            throw new Exception($"No AudioClip for active state available in {gameObject.name}");
        }

        if (inactiveClip == null)
        {
            throw new Exception($"No AudioClip for inactive state available in {gameObject.name}");
        }
    }

    private void ChangeSprite()
    {
        if (state)
        {
            spriteRenderer.sprite = activeSprite;
            PlaySound(activeClip);
        }
        else
        {
            spriteRenderer.sprite = inactiveSprite;
            PlaySound(inactiveClip);
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
