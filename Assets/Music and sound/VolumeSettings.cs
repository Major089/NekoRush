using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class AudioVolume
{
    public static float Music = 0.7f;
    public static float Sfx = 1f;

    public static void Load()
    {
        Music = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        Sfx = PlayerPrefs.GetFloat("SfxVolume", 1f);
    }
}

public class VolumeSettings : MonoBehaviour
{
    [Header("Музыка (1-й ползунок)")]
    public Slider musicSlider;
    public TMP_Text musicText;

    [Header("Вода, ветер и эффекты (2-й ползунок)")]
    public Slider sfxSlider;
    public TMP_Text sfxText;

    void Awake()
    {
        AudioListener.volume = 1f; // Общую громкость держим на 1, управляем раздельно
        AudioVolume.Load();
    }

    void Start()
    {
        // Если забыли перетащить в Инспекторе — попробуем найти по имени объекта
        if (musicSlider == null)
        {
            GameObject go = GameObject.Find("MusicSlider");
            if (go != null) musicSlider = go.GetComponent<Slider>();
        }
        if (sfxSlider == null)
        {
            GameObject go = GameObject.Find("SfxSlider");
            if (go != null) sfxSlider = go.GetComponent<Slider>();
        }

        SetupSlider(musicSlider, AudioVolume.Music, OnMusicChanged);
        SetupSlider(sfxSlider, AudioVolume.Sfx, OnSfxChanged);
        UpdateTexts();
    }

    void SetupSlider(Slider slider, float value, UnityEngine.Events.UnityAction<float> callback)
    {
        if (slider == null) return;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.SetValueWithoutNotify(value);
        slider.onValueChanged.RemoveAllListeners();
        slider.onValueChanged.AddListener(callback);
    }

    public void OnMusicChanged(float value)
    {
        AudioVolume.Music = value;
        PlayerPrefs.SetFloat("MusicVolume", value);
        PlayerPrefs.Save();
        UpdateTexts();
    }

    public void OnSfxChanged(float value)
    {
        AudioVolume.Sfx = value;
        PlayerPrefs.SetFloat("SfxVolume", value);
        PlayerPrefs.Save();
        UpdateTexts();
    }

    void UpdateTexts()
    {
        if (musicText != null)
            musicText.text = Mathf.RoundToInt(AudioVolume.Music * 100f) + "%";

        if (sfxText != null)
            sfxText.text = Mathf.RoundToInt(AudioVolume.Sfx * 100f) + "%";
    }
}