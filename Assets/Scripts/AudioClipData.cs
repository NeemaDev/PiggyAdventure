using UnityEngine;

[System.Serializable]
public class AudioClipData
{
    public AudioClip Clip;

    [Range(0f, 1f)]
    public float MaxVolume = 1f;
}
