using UnityEngine;
using UnityEngine.UI;

public class AlarmUIDisplay : MonoBehaviour
{
    [SerializeField, Tooltip("Red overlay on the minimap")]
    private Image redOverlay;

    [SerializeField, Tooltip("AudioSource for alarm")]
    private AudioSource alarmAudio;

    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField, Range(0f, 1f)] private float minAlpha = 0.15f;
    [SerializeField, Range(0f, 1f)] private float maxAlpha = 0.6f;

    private bool alarmActive;

    private void Awake()
    {
        if (redOverlay != null) redOverlay.gameObject.SetActive(false);
        if (alarmAudio != null) alarmAudio.Stop();
    }

    private void OnEnable()
    {
        EventManager.EncounteredSystemError += HandleSystemChange;
        EventManager.FixedSystemError += HandleSystemChange;
        Refresh();
    }

    private void OnDisable()
    {
        EventManager.EncounteredSystemError -= HandleSystemChange;
        EventManager.FixedSystemError -= HandleSystemChange;
    }

    private void HandleSystemChange(MonitorSystem system, SystemState state)
    {
        if (system == MonitorSystem.Alarm) Refresh();
    }

    private void Refresh()
    {
        if (MonitorErrorManager.Instance == null) return;

        alarmActive = MonitorErrorManager.Instance.GetState(MonitorSystem.Alarm).isBroken;

        if(redOverlay != null)
        {
            redOverlay.gameObject.SetActive(alarmActive);
        }

        if(alarmAudio != null)
        {
            if (alarmActive)
            {
                if (!alarmAudio.isPlaying) alarmAudio.Play();
            }
            else
            {
                alarmAudio.Stop();
            }
        }
    }

    private void Update()
    {
        if (!alarmActive) return;

        float t = Mathf.PingPong(Time.time * pulseSpeed, 1f);
        Color c = redOverlay.color;
        c.a = Mathf.Lerp(minAlpha, maxAlpha, t);
        redOverlay.color = c;
    }
}