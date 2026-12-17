using System;
using UnityEngine;

public class AmbienceTrigger : MonoBehaviour
{
    [SerializeField] private AudioClip bottomClip;
    [SerializeField] private AudioClip topClip;

    private BoxCollider2D boxCollider;

    public event Action<AmbienceTrigger> OnEntered;
    public event Action<AmbienceTrigger> OnExited;

    public AudioClip BottomClip => bottomClip;
    public AudioClip TopClip => topClip;

    public float MiddleY => boxCollider.bounds.center.y;
    public (float startY, float endY) Boundaries => (boxCollider.bounds.min.y, boxCollider.bounds.max.y);

    void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>()
        ;
        if (bottomClip == null || topClip == null)
        {
            throw new Exception("No audio clips associated with transition zone.");
        }

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            OnEntered?.Invoke(this);
            Debug.Log($"Trigger Enter called for {this.name}. Event sent.");
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            OnExited?.Invoke(this);
            Debug.Log($"Trigger Exit called for {this.name}. Event sent.");
        }
    }
}
