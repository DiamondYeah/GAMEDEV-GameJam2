using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{

    // List of possible source types
    private enum PossibleAudios
    {
        BackgroundMusic,
        Alerted,
        ChaseMusic,
        Collect,
        Pickup,
        Stun,
        Alarm,
        Diagnosed,
        Caught,
    }

    // List of possible source types
    private enum PossibleSources
    {
        Player,
        Enemy,
        Monitor,
        Alarm,
        Background
    }


    [Header("Audios")]
    [SerializeField]
    [Tooltip("List of audio clips that are not attached to any any object to be played when a certain event occurs")]
    private Dictionary<PossibleAudios, AudioStats> audioClips = new Dictionary<PossibleAudios, AudioStats>();

    [Space(14)]

    [Header("Sources")]
    [SerializeField]
    [Tooltip("List of audio sources with their names as a reference when called when a certain event occurs")]
    private Dictionary<PossibleSources, AudioSource> audioPlayers = new Dictionary<PossibleSources, AudioSource>();


    // Singleton Instance of MonitorErrorManager that can be referenced
    public static AudioManager Instance { get; private set; }

    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    void Awake()
    {
        // Create a singleton manager by making sure only one instance exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // Add events to be observed when active
    private void OnEnable()
    {
        EventManager.UsedPickableItem += HandleItemUse;
        EventManager.PickedUpItem += () => PlayAudio(audioClips[PossibleAudios.Pickup], audioPlayers[PossibleSources.Player]);
        EventManager.CollectedCrystal += () => PlayAudio(audioClips[PossibleAudios.Collect], audioPlayers[PossibleSources.Player]);
        EventManager.FoundPlayerLocation += () => { PlayAudio(audioClips[PossibleAudios.Alerted], audioPlayers[PossibleSources.Enemy]);
                                                    PlayBackgroundAudio(audioClips[PossibleAudios.ChaseMusic], audioPlayers[PossibleSources.Background]); };
        EventManager.LostPlayerLocation += () => PlayBackgroundAudio(audioClips[PossibleAudios.BackgroundMusic], audioPlayers[PossibleSources.Background]);
        EventManager.StunnedEnemy += () => PlayAudio(audioClips[PossibleAudios.Stun], audioPlayers[PossibleSources.Enemy]);
        EventManager.AlarmActivated += () => PlayStoppableAudio(audioClips[PossibleAudios.Alarm], audioPlayers[PossibleSources.Alarm], false);
        EventManager.FixedAlarmError += () => PlayStoppableAudio(audioClips[PossibleAudios.Alarm], audioPlayers[PossibleSources.Alarm], true);
        EventManager.DiagnosedSystems += () => PlayAudio(audioClips[PossibleAudios.Diagnosed], audioPlayers[PossibleSources.Monitor]);
        EventManager.CaughtPlayer += () => PlayAudio(audioClips[PossibleAudios.Caught], audioPlayers[PossibleSources.Enemy]);
    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {
        EventManager.UsedPickableItem -= HandleItemUse;
        EventManager.CollectedCrystal -= () => PlayAudio(audioClips[PossibleAudios.Collect], audioPlayers[PossibleSources.Player]);
        EventManager.FoundPlayerLocation -= () => { PlayAudio(audioClips[PossibleAudios.Alerted], audioPlayers[PossibleSources.Enemy]);
                                                    PlayBackgroundAudio(audioClips[PossibleAudios.ChaseMusic], audioPlayers[PossibleSources.Background]); };
        EventManager.LostPlayerLocation -= () => PlayBackgroundAudio(audioClips[PossibleAudios.BackgroundMusic], audioPlayers[PossibleSources.Background]);
        EventManager.StunnedEnemy -= () => PlayAudio(audioClips[PossibleAudios.Stun], audioPlayers[PossibleSources.Enemy]);
        EventManager.AlarmActivated -= () => PlayStoppableAudio(audioClips[PossibleAudios.Alarm], audioPlayers[PossibleSources.Alarm], false);
        EventManager.FixedAlarmError -= () => PlayStoppableAudio(audioClips[PossibleAudios.Alarm], audioPlayers[PossibleSources.Alarm], true);
        EventManager.DiagnosedSystems -= () => PlayAudio(audioClips[PossibleAudios.Diagnosed], audioPlayers[PossibleSources.Monitor]);
        EventManager.CaughtPlayer -= () => PlayAudio(audioClips[PossibleAudios.Caught], audioPlayers[PossibleSources.Enemy]);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Play background music at start
        PlayBackgroundAudio(audioClips[PossibleAudios.BackgroundMusic], audioPlayers[PossibleSources.Background]);
    }

    // Update is called once per frame
    void Update()
    {

    }

    // Method handles item interaction events that were raised from Event Manager and calls corresponding audio
    private void HandleItemUse(AudioStats stats)
    {

        PlayAudio(stats, audioPlayers[PossibleSources.Player]);

    }

    // Method plays passed audio to source (with adjusted stats from AudioStats) passed to parameter. Uses PlayOneShots to avoid overwriting playing audio
    private void PlayAudio(AudioStats stats, AudioSource source)
    {
        // Don't continue if source or audio clip is null
        if (source == null || stats.audio == null)
        {
            return;
        }

        source.volume = stats.getRandomVolume();
        source.pitch = stats.getRandomPitch();
        source.maxDistance = stats.getMaxSoundDistance();
        source.loop = stats.getIsLooping();

        source.PlayOneShot(stats.audio);
    }

    // Method specifically plays background music by using Play to overwrite previous audio rather than play concurrently
    private void PlayBackgroundAudio(AudioStats stats, AudioSource source)
    {
        // Don't continue if source, audio clip is null, or is not loopinb
        if (source == null || stats.audio == null || !stats.getIsLooping())
        {
            return;
        }

        source.clip = stats.audio;
        source.volume = stats.getRandomVolume();
        source.pitch = stats.getRandomPitch();
        source.maxDistance = stats.getMaxSoundDistance();
        source.loop = stats.getIsLooping();

        source.Play();
    }

    // Method plays audio from source that can be stopped by setting stopAudio to true in parameter
    private void PlayStoppableAudio(AudioStats stats, AudioSource source, bool stopAudio = false)
    {
        // Don't continue if source, audio clip is null, or is not loopinb
        if (source == null || stats.audio == null || !stats.getIsLooping())
        {
            return;
        }

        source.clip = stats.audio;
        source.volume = stats.getRandomVolume();
        source.pitch = stats.getRandomPitch();
        source.maxDistance = stats.getMaxSoundDistance();
        source.loop = stats.getIsLooping();

        if(stopAudio)
        {
            source.Stop();
            return;
        }

        source.Play();
    }
}
