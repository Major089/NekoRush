using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FallDetector : MonoBehaviour
{
    [Header("Настройки падения")]
    [Tooltip("Ниже какой высоты Y игрок считается упавшим")]
    public float fallThreshold = -10f;

    [Header("Звук падения в воду")]
    public AudioSource sfxSource;
    public AudioClip fallWaterSound;
    public float fallDelay = 0.9f;

    private bool isDead = false;

    void Awake()
    {
        AudioVolume.Load();
    }

    void Update()
    {
        if (isDead) return;

        if (transform.position.y < fallThreshold)
        {
            isDead = true;
            StartCoroutine(FallAndRestart());
        }
    }

    IEnumerator FallAndRestart()
    {
        Time.timeScale = 1f;

        if (sfxSource != null && fallWaterSound != null)
        {
            sfxSource.volume = AudioVolume.Sfx;
            sfxSource.PlayOneShot(fallWaterSound, AudioVolume.Sfx);
        }

        yield return new WaitForSecondsRealtime(fallDelay);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}