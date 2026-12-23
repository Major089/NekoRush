using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject mainMenuGroup;
    public GameObject settingsPanel;
    public GameObject levelSelectPanel;
    public Slider volumeSlider;

    void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat("Volume", 1f);
        volumeSlider.value = savedVolume;
        AudioListener.volume = savedVolume;
        volumeSlider.onValueChanged.AddListener(SetVolume);

        settingsPanel.SetActive(false);
        levelSelectPanel.SetActive(false);
        mainMenuGroup.SetActive(true);
    }

    // --- ГЛАВНОЕ МЕНЮ ---
    public void OpenLevelSelect()
    {
        mainMenuGroup.SetActive(false);
        levelSelectPanel.SetActive(true);
    }

    public void OpenSettings()
    {
        mainMenuGroup.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void ClosePanels()
    {
        settingsPanel.SetActive(false);
        levelSelectPanel.SetActive(false);
        mainMenuGroup.SetActive(true);
    }

    // --- ЗАГРУЗКА УРОВНЕЙ ---

    // Этот метод мы привяжем к кнопке "УРОВЕНЬ 1"
    public void StartLevel1()
    {
        LoadLevel("game"); // Название сцены с первым уровнем
    }

    // Заготовки для будущих уровней (когда создадите новые сцены)
    public void LoadGame2()
    {
        Time.timeScale = 1f;
        PlayerPrefs.SetInt("CurrentLevelSeed", 0);
        SceneManager.LoadScene("game2");
    }

    public void StartLevel3()
    {
        LoadLevel("game_level3"); // Замените на название сцены 3 уровня
    }

    // Общая функция для запуска любого уровня
    private void LoadLevel(string sceneName)
    {
        // Сбрасываем сид, чтобы при запуске из меню генерировалась НОВАЯ карта
        PlayerPrefs.SetInt("CurrentLevelSeed", 0);
        PlayerPrefs.Save();

        SceneManager.LoadScene(sceneName);
    }

    // --- ЛОГИКА ГРОМКОСТИ ---
    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("Volume", volume);
    }
}