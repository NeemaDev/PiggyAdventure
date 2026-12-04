using System;
using UnityEngine;

public class TreasureChestInteraction : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject treasureLidOpen;
    [SerializeField] private GameObject treasureLidClosed;
    [SerializeField] private GameObject goldenApple;

    public void Interact()
    {
        Debug.Log("Switching treasure lid states");
        SetVisibility(true, treasureLidOpen);
        SetVisibility(false, treasureLidClosed);
        SetVisibility(true, goldenApple);
    }

    private void Start()
    {
        SetVisibility(false, treasureLidOpen);
        SetVisibility(true, treasureLidClosed);
        SetVisibility(false, goldenApple);
    }

    private void SetVisibility(bool state, GameObject gameObject)
    {
        if (gameObject?.activeSelf != state)
        {
            gameObject.SetActive(state);
        }
        else
        {
            Debug.Log($"Could not change state of {gameObject.name}. Reference is null or its already in the passed state");
        }
    }

}
