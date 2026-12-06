using UnityEngine;

public class VoiceLine : MonoBehaviour
{
    [SerializeField] AudioClip main;
    [SerializeField] AudioClip quiet;

    AudioSource source;
    bool started;
    bool waitingForQuiet;
    float elapsed;

    public bool Started => started;
    public float MainLength => main != null ? main.length : 0f;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        if (source == null)
            source = gameObject.AddComponent<AudioSource>();

        source.playOnAwake = false;
    }

    public void Play()
    {
        if (started)
            return;

        started = true;
        if (main == null)
        {
            PlayQuiet();
            return;
        }

        source.clip = main;
        source.Play();
        if (quiet == null)
            return;

        waitingForQuiet = true;
        elapsed = 0f;
    }

    void Update()
    {
        if (!waitingForQuiet)
            return;

        elapsed += Time.deltaTime;
        if (main != null && elapsed < main.length)
            return;

        waitingForQuiet = false;
        PlayQuiet();
    }

    void PlayQuiet()
    {
        if (quiet == null)
            return;

        source.clip = quiet;
        source.Play();
    }
}
