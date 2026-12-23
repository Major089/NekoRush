using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    [Header("Трек для этой сцены")]
    public AudioClip musicClip;

    [Header("Группа громкости")]
    [Tooltip("✅ — музыка (1-й ползунок). ❌ — вода/ветер (2-й ползунок)")]
    public bool isMusic = true;

    [Tooltip("Базовая громкость этого звука")]
    [Range(0f, 1f)]
    public float baseVolume = 0.25f;

    private AudioSource audioSource;

    void Awake()
    {
        AudioListener.volume = 1f;
        AudioVolume.Load();
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.spatialBlend = 0f;

        if (musicClip != null)
        {
            audioSource.clip = musicClip;
            audioSource.Play();
        }
    }

    void Update()
    {
        if (audioSource == null) return;

        float groupVol = isMusic ? AudioVolume.Music : AudioVolume.Sfx;
        audioSource.volume = baseVolume * groupVol;
    }
}