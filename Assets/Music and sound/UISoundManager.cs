using UnityEngine;
using UnityEngine.UI;

public class UISoundManager : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clickSound;

    void Awake()
    {
        AudioVolume.Load();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Button btn in buttons)
        {
            btn.onClick.AddListener(PlayClick);
        }
    }

    void PlayClick()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.volume = AudioVolume.Sfx;
            audioSource.PlayOneShot(clickSound, AudioVolume.Sfx);
        }
    }
}