using System.Collections;
using UnityEditor.Rendering;
using UnityEngine;

public class HealItem : MonoBehaviour
{
    [SerializeField] private float healAmount = 10f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        IDrainable potentialTarget = collision.GetComponent<IDrainable>();

        if (potentialTarget != null)
        {
            potentialTarget.RestoreBravery(healAmount);

            // Hide the object and collider as soon as the player touches is.
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;

            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(audioSource.clip);
            Destroy(gameObject, audioSource.clip.length / audioSource.pitch);
        }
    }
}
