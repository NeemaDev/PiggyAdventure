using System;
using UnityEngine;

public class BridgeLock : MonoBehaviour, IInteractable
{
    public GameObject Bridge;
    public event Action bridgeActive;

    public void Interact()
    {
        Unlock();
    }

    private void Unlock()
    {
        if (Bridge != null)
        {
            Bridge.SetActive(true);
            Debug.Log("Invoking bridge active;");
            bridgeActive?.Invoke();
        }
        else
        {
            Debug.Log("Can't activate bridge. Bridge is null.");
        }

        var parent = transform.parent.gameObject;
        if (parent != null)
        {
            Destroy(parent);
        }
        else
        {
            Debug.Log("Can't destroy Bridge Lock. Parent is null.");
        }
    }
}
