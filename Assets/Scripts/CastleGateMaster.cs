using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CastleGateMaster : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    [SerializeField] private AudioSource audioSource;
    private bool isOpening;

    public GameObject gate;
    public event Action OnGateOpened;

    Dictionary<string, bool> buttonStates = new Dictionary<string, bool>()
    {
        {"left", false},
        {"right", false}
    };

    public void RegisterButtonPressed(string id, bool state)
    {
        if (buttonStates.ContainsKey(id))
        {
            buttonStates[id] = state;
        }

        if (buttonStates.All(button => button.Value))
        {
            ChangeGateState(false);
            OnGateOpened?.Invoke();
        }
        else if (!gate.activeInHierarchy)
        {
            ChangeGateState(true);
        }
    }

    private void OnEnable()
    {
        GateButton.OnButtonStateChanged += RegisterButtonPressed;
    }

    private void OnDisable()
    {
        GateButton.OnButtonStateChanged -= RegisterButtonPressed;
    }

    private void ChangeGateState(bool gateIsActive)
    {
        if (isOpening || gate == null && !gate.activeInHierarchy)
        {
            return;
        }

        StartCoroutine(PlaySoundAndChangeGate(gateIsActive));
    }

    private System.Collections.IEnumerator PlaySoundAndChangeGate(bool gateIsActive)
    {
        audioSource.PlayOneShot(clip);
        yield return new WaitForSeconds(clip.length);

        gate.SetActive(gateIsActive);
    }
}
