using System;
using UnityEngine;

public class PlayerMechanics : MonoBehaviour, IDrainable, IKillable
{
    PlayerStats stats;

    public Vector2 Position => transform.position;
    public event Action<float> notifyBraveryUpdate;

    private void Awake()
    {
        stats = GetComponentInParent<PlayerStats>();

        if (stats == null)
        {
            throw new System.NullReferenceException("No player stats found.");
        }
    }

    public void Die()
    {
        if (stats != null && !stats.isGodMode)
        {
            Destroy(gameObject, 0.05f);
        }
    }

    public void DrainBravery(float amount)
    {
        if (stats != null && !stats.isGodMode)
        {
            stats.bravery -= amount;

            UpdateUi();

            if (stats.bravery <= 0)
            {
                Debug.Log("Bravery drained. You Dead.");
                Die();
            }
        }
    }

    public void RestoreBravery(float amount)
    {
        if (stats != null && stats.bravery < stats.maxBravery)
        {
            stats.bravery = Mathf.Min(stats.bravery + amount, stats.maxBravery);

            UpdateUi();
        }
    }

    private void UpdateUi()
    {
        float normalizedBravery = stats.maxBravery > 0 ? Mathf.Clamp01(stats.bravery / stats.maxBravery) : 0f;
        notifyBraveryUpdate?.Invoke(normalizedBravery);
    }
}
