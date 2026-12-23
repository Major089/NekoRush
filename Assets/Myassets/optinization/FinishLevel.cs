using UnityEngine;

public class FinishLevel : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("УРОВЕНЬ ПРОЙДЕН!");

            // Ищем скрипт LevelCompleteUI на сцене, даже если объект выключен (true)
            LevelCompleteUI victoryUI = FindObjectOfType<LevelCompleteUI>(true);

            if (victoryUI != null)
            {
                victoryUI.gameObject.SetActive(true); // Включаем панель
            }
            else
            {
                Debug.LogError("ОШИБКА: На сцене нет объекта со скриптом LevelCompleteUI!");
            }

            // Останавливаем игру
            Time.timeScale = 0f;
        }
    }
}