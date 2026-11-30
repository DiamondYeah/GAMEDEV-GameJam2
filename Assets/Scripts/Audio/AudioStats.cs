using UnityEngine;

[CreateAssetMenu(fileName = "AudioStats", menuName = "Scriptable Objects/AudioStats")]
public class AudioStats : ScriptableObject
{
    [Header("Audio Clip")]
    [Tooltip("Name of audio clip")]
    public string audioName;
    [Tooltip("Audio clip attached to scriptable object")]
    public AudioClip audio;

    [Space(14)]

    [Header("Audio Settings")]
    [SerializeField]
    [Tooltip("Minimum audio pitch to make playing of sound less repetitive")]
    [Range(0.0f, 1f)]
    private float minPitchVarience = 0.85f;
    [Tooltip("Maximum audio pitch to make playing of sound less repetitive")]
    [SerializeField]
    [Range(0.0f, 1f)]
    private float maxPitchVarience = 1f;
    [SerializeField]
    [Tooltip("Minimum audio volume to make playing of loudness random")]
    [Range(0.0f, 1f)]
    private float minVolumeVarience = 0.8f;
    [SerializeField]
    [Tooltip("Maximum audio volume to make playing of loudness random")]
    [Range(0.0f, 1f)]
    private float maxVolumeVarience = 1f;
    [SerializeField]
    [Tooltip("Distance of sound from audio source")]
    [Range(0.0f, 40f)]
    private float maxSoundDistance = 10f;
    [SerializeField]
    [Tooltip("Determines if audio loops or not")]
    private bool isLooping = false;

    public float getRandomPitch()
    {
        return Random.Range(minPitchVarience, maxPitchVarience);
    }

    public float getRandomVolume()
    {
        return Random.Range(minVolumeVarience, maxVolumeVarience);
    }

    public float getMaxSoundDistance()
    {
        return maxSoundDistance;
    }

    public bool getIsLooping()
    {
        return isLooping;
    }

}
