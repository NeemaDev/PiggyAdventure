using System;
using UnityEngine;

public class HintTrigger : MonoBehaviour
{
    public event Action<bool> OnTrigger;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        OnTrigger.Invoke(true);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        OnTrigger.Invoke(false);
    }
}
