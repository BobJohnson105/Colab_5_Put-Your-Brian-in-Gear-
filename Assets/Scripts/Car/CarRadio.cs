using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CarRadio : MonoBehaviour
{
    [Header("Stations (drag your music clips in here)")]
    public AudioClip[] stations;

    [Header("Random station / power")]
    public bool randomPowerOn = true;
    public Vector2 powerOnDelay = new Vector2(1f, 15f);
    public bool randomStationChange = true;
    public Vector2 stationChangeDelay = new Vector2(10f, 30f);

    [Header("Volume")]
    [Range(0f, 1f)] public float volume = 0.5f;
    [Range(0f, 1f)] public float minVolume = 0.1f;
    [Range(0f, 1f)] public float maxVolume = 1f;
    public float volumeStep = 0.1f;           // change per button press
    public float volumeChangeSpeed = 0.5f;    // how fast it slides to a new volume

    [Header("Random volume")]
    public bool randomVolumeChange = true;
    public Vector2 volumeChangeDelay = new Vector2(15f, 45f);

    [Header("Status (read only)")]
    public bool isOn;
    public int currentStation;

    private AudioSource source;
    private float timer;
    private float volumeTimer;
    private float targetVolume;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;

        targetVolume = Mathf.Clamp(volume, minVolume, maxVolume);
        volume = targetVolume;
        source.volume = volume;
    }

    void Start()
    {
        ResetTimer();
        ResetVolumeTimer();
    }

    void Update()
    {
        UpdateVolume();
        UpdateRandomStationAndPower();
    }

    public void TogglePower()
    {
        if (isOn) PowerOff();
        else PowerOn();
    }

    public void NextStation()
    {
        if (!isOn || !HasStations()) return;
        PlayStation((currentStation + 1) % stations.Length);
        ResetTimer();
    }

    public void PreviousStation()
    {
        if (!isOn || !HasStations()) return;
        PlayStation((currentStation - 1 + stations.Length) % stations.Length);
        ResetTimer();
    }

    public void VolumeUp()
    {
        targetVolume = Mathf.Clamp(targetVolume + volumeStep, minVolume, maxVolume);
        ResetVolumeTimer();
        Debug.Log($"[{name}] Volume UP -> {Mathf.RoundToInt(targetVolume * 100)}%", this);
    }

    public void VolumeDown()
    {
        targetVolume = Mathf.Clamp(targetVolume - volumeStep, minVolume, maxVolume);
        ResetVolumeTimer();
        Debug.Log($"[{name}] Volume DOWN -> {Mathf.RoundToInt(targetVolume * 100)}%", this);
    }

    public void PowerOn()
    {
        if (!HasStations()) return;
        isOn = true;
        PlayStation(currentStation);
        ResetTimer();
        ResetVolumeTimer();
        Debug.Log($"[{name}] Radio ON", this);
    }

    public void PowerOff()
    {
        isOn = false;
        source.Stop();
        ResetTimer();
        Debug.Log($"[{name}] Radio OFF", this);
    }

    void UpdateVolume()
    {
        // Random volume changes only while the radio is on
        if (isOn && randomVolumeChange)
        {
            volumeTimer -= Time.deltaTime;
            if (volumeTimer <= 0f)
            {
                targetVolume = Random.Range(minVolume, maxVolume);
                Debug.Log($"[{name}] Volume randomly changing -> {Mathf.RoundToInt(targetVolume * 100)}%", this);
                ResetVolumeTimer();
            }
        }

        // Slide smoothly toward the target so it doesn't jump
        volume = Mathf.MoveTowards(volume, targetVolume, volumeChangeSpeed * Time.deltaTime);
        source.volume = volume;
    }

    void UpdateRandomStationAndPower()
    {
        if (stations == null || stations.Length == 0) return;

        if (isOn && !randomStationChange) return;
        if (!isOn && !randomPowerOn) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        if (isOn) RandomStation();
        else PowerOn();

        ResetTimer();
    }

    void RandomStation()
    {
        if (stations.Length < 2) return;

        int next;
        do { next = Random.Range(0, stations.Length); }
        while (next == currentStation);

        PlayStation(next);
    }

    void PlayStation(int index)
    {
        currentStation = index;
        AudioClip clip = stations[index];

        if (clip == null)
        {
            Debug.LogWarning($"[{name}] Station {index} has no clip assigned", this);
            source.Stop();
            return;
        }

        source.clip = clip;
        source.loop = true;
        source.Play();
        source.time = Random.Range(0f, clip.length * 0.9f);

        Debug.Log($"[{name}] Station {index + 1}/{stations.Length}: {clip.name}", this);
    }

    bool HasStations()
    {
        if (stations == null || stations.Length == 0)
        {
            Debug.LogWarning($"[{name}] No stations assigned", this);
            return false;
        }
        return true;
    }

    void ResetTimer()
    {
        Vector2 range = isOn ? stationChangeDelay : powerOnDelay;
        timer = Random.Range(range.x, range.y);
    }

    void ResetVolumeTimer()
    {
        volumeTimer = Random.Range(volumeChangeDelay.x, volumeChangeDelay.y);
    }
}