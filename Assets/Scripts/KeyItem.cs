using UnityEngine;

public class KeyItem : MonoBehaviour
{
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerInteractor interactor = collision.GetComponent<PlayerInteractor>();
        if (interactor != null)
        {
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;

            audioSource.PlayOneShot(audioSource.clip);

            interactor.PickUpKey();
            Destroy(gameObject, 0.5f); // Destory the key
        }
    }
}
