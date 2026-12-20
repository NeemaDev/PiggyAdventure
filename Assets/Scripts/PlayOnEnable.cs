using System;
using UnityEngine;

public class PlayOnEnable : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip audioClip;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    void Start()
    {
        if (audioSource == null)
        {
            throw new System.Exception($"AudioSource in {gameObject.name} is null");
        }

        if (audioClip == null)
        {
            throw new System.Exception($"AudioClip in {gameObject.name} is null");
        }
    }

    void OnEnable()
    {
        audioSource.PlayOneShot(audioClip, volume);
    }
}
