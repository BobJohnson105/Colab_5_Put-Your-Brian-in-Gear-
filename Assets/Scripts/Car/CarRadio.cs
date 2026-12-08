using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CarRadio : MonoBehaviour
{
    [Header("Stations (drag your music clips in here)")]
    public AudioClip[] stations;

    [Header("Random behaviour")]
    public bool randomPowerOn = true;
    public Vector2 powerOnDelay = new Vector2(20f, 60f);        // min/max seconds while off
    public bool randomStationChange = true;
    public Vector2 stationChangeDelay = new Vector2(10f, 30f);  // min/max seconds while on

    [Header("Status (read only)")]
    public bool isOn;
    public int currentStation;

    private AudioSource source;
    private float timer;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
    }

    void Start()
    {
        ResetTimer();
    }

    void Update()
    {
        if (stations == null || stations.Length == 0) return;

        if (isOn && !randomStationChange) return;
        if (!isOn && !randomPowerOn) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        if (isOn)
            RandomStation();
        else
            PowerOn();

        ResetTimer();
    }

    // ---------- Hook these up to your buttons ----------

    public void TogglePower()
    {
        if (isOn) PowerOff();
        else PowerOn();
    }

    public void PowerOn()
    {
        if (!HasStations()) return;
        isOn = true;
        PlayStation(currentStation);
        ResetTimer();
        Debug.Log($"[{name}] Radio ON", this);
    }

    public void PowerOff()
    {
        isOn = false;
        source.Stop();
        ResetTimer();
        Debug.Log($"[{name}] Radio OFF", this);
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

    // ---------- Internals ----------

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

        // Start part way through so it feels like the station was already playing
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
}