using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CastleGateMaster : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Animator gateAnimator;

    private static readonly int openHash = Animator.StringToHash("open");
    private static readonly int closeHash = Animator.StringToHash("close");
    private bool isOpen;

    public event Action OnGateOpened;

    Dictionary<string, bool> buttonStates = new Dictionary<string, bool>()
    {
        {"left", false},
        {"right", false}
    };

    private void OnEnable()
    {
        GateButton.OnButtonStateChanged += RegisterButtonPressed;
    }

    private void OnDisable()
    {
        GateButton.OnButtonStateChanged -= RegisterButtonPressed;
    }

    public void RegisterButtonPressed(string id, bool state)
    {
        if (buttonStates.ContainsKey(id))
        {
            buttonStates[id] = state;
        }

        if (buttonStates.All(button => button.Value))
        {
            if (!isOpen)
            {
                isOpen = true;
                ChangeGateState(true);
                OnGateOpened?.Invoke();
            }
        }
        else if (isOpen)
        {
            // Handle deactivating a button after gate was opened.
            isOpen = false;
            ChangeGateState(false);
        }
    }

    private void ChangeGateState(bool gateIsOpen)
    {
        if (gateIsOpen)
        {
            gateAnimator.ResetTrigger(closeHash);
            gateAnimator.SetTrigger(openHash);
        }
        else
        {
            gateAnimator.ResetTrigger(openHash);
            gateAnimator.SetTrigger(closeHash);
        }

        StartCoroutine(PlaySoundAndChangeGate());
    }

    private System.Collections.IEnumerator PlaySoundAndChangeGate()
    {
        audioSource.PlayOneShot(clip);
        yield return new WaitForSeconds(clip.length);
    }
}
