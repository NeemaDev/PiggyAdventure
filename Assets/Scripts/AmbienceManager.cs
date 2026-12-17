using System;
using System.Collections.Generic;
using UnityEngine;

public class AmbienceManager : MonoBehaviour
{
    [SerializeField] private AudioSource bottomSource;
    [SerializeField] private AudioSource topSource;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private List<AmbienceTrigger> availableTransitionZones;

    private AmbienceTrigger activeTransitionZone;

    void Start()
    {
        if (bottomSource == null || topSource == null)
        {
            throw new Exception("One of the input audio sources is not set.");
        }

        if (availableTransitionZones == null || availableTransitionZones.Count == 0)
        {
            throw new Exception("Transitions zones are not set in ambience manager.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (activeTransitionZone != null)
        {
            UpdateVolumes();
        }
    }

    void OnEnable()
    {
        // Subscribe to events.   
        foreach (AmbienceTrigger trigger in availableTransitionZones)
        {
            trigger.OnEntered += HandleEntered;
            trigger.OnExited += HandleExited;
        }
    }

    void OnDisable()
    {
        // Unsubscibe.
        foreach (AmbienceTrigger trigger in availableTransitionZones)
        {
            trigger.OnEntered -= HandleEntered;
            trigger.OnExited -= HandleExited;
            Debug.Log("Subscribed to trigger");
        }
    }

    void HandleEntered(AmbienceTrigger triggerZone)
    {
        Debug.Log($"Handle entered called for {triggerZone.name}.");
        activeTransitionZone = triggerZone;

        // If an already-playing clip belongs on the opposite side, swap the two sources so it keeps playing.
        if (topSource.clip == triggerZone.BottomClip || bottomSource.clip == triggerZone.TopClip)
        {
            (bottomSource, topSource) = (topSource, bottomSource);
        }

        EnsurePlaying(bottomSource, triggerZone.BottomClip);
        EnsurePlaying(topSource, triggerZone.TopClip);
        UpdateVolumes();
    }

    void HandleExited(AmbienceTrigger triggerZone)
    {
        Debug.Log($"Handle exited called for {triggerZone.name}.");
        if (activeTransitionZone != triggerZone)
        {
            return;
        }


        bool exitedTop = playerTransform.position.y >= triggerZone.MiddleY;
        AudioSource keepSource = exitedTop ? topSource : bottomSource;
        AudioSource stopSource = exitedTop ? bottomSource : topSource;

        keepSource.volume = 1f;
        stopSource.Stop();
        stopSource.volume = 0f;
        stopSource.clip = null;

        activeTransitionZone = null;
    }

    private void UpdateVolumes()
    {
        (float starY, float endY) = activeTransitionZone.Boundaries;

        float blendFactor = Mathf.InverseLerp(starY, endY, playerTransform.position.y);

        bottomSource.volume = 1f - blendFactor;
        topSource.volume = blendFactor;
    }

    private void EnsurePlaying(AudioSource source, AudioClip clip)
    {
        if (source.clip != clip || !source.isPlaying)
        {
            source.clip = clip;
            source.loop = true;
            source.Play();
        }
    }

}
