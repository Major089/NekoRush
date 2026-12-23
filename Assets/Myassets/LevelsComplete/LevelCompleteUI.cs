using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCompleteUI : MonoBehaviour
{
    // Кнопка "Следующий уровень"
    public void LoadNextLevel()
    {
        Time.timeScale = 1f; // ОБЯЗАТЕЛЬНО: возвращаем время, иначе игра зависнет!

        int nextLevelIndex = SceneManager.GetActiveScene().buildIndex + 1;

        // Проверяем, существует ли следующий уровень
        if (nextLevelIndex < SceneManager.sceneCountInBuildSettings)
        {
            // Сбрасываем сид для нового уровня
            PlayerPrefs.SetInt("CurrentLevelSeed", 0);
            SceneManager.LoadScene(nextLevelIndex);
        }
        else
        {
            Debug.Log("Поздравляем! Это был последний уровень. Возврат в меню.");
            GoToMainMenu(); // Если уровней больше нет, кидаем в меню
        }
    }

    // Кнопка "В меню выбора уровней"
    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // Возвращаем время
        PlayerPrefs.SetInt("CurrentLevelSeed", 0); // Сбрасываем сид
        SceneManager.LoadScene("MainMenu"); // Убедитесь, что ваша сцена меню называется "MainMenu"!
    }
    // Кнопка "Рестарт уровня"
    public void RestartLevel()
    {
        Time.timeScale = 1f; // Обязательно возвращаем время!

        // Перезагружаем текущую сцену. 
        // Сид НЕ сбрасываем, чтобы уровень сгенерировался точно такой же.
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}