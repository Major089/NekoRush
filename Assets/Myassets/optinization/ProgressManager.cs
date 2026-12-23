using UnityEngine;
using UnityEngine.UI;
using TMPro; // Обязательно для TextMeshPro

public class ProgressManager : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform player;
    public LevelGenerator levelGenerator;

    [Header("UI Элементы")]
    public Slider progressSlider;          // Полоска прогресса
    public TextMeshProUGUI progressText;   // Текст с процентами

    void Update()
    {
        if (player == null || levelGenerator == null) return;

        // Если финиш еще не появился, шкала будет считать прогресс до конца заспавненных зданий.
        // Как только финиш появится, шкала пересчитается до него.
        float endZ = levelGenerator.FinishZ != 0 ? levelGenerator.FinishZ : levelGenerator.CurrentEndZ;

        float totalDistance = endZ - levelGenerator.StartZ;

        // Защита от деления на ноль
        if (totalDistance <= 0f) return;

        float currentDistance = player.position.z - levelGenerator.StartZ;

        // Прогресс от 0 до 1
        float progress = Mathf.Clamp01(currentDistance / totalDistance);

        // Обновляем UI
        if (progressSlider != null)
            progressSlider.value = progress;

        if (progressText != null)
            progressText.text = Mathf.RoundToInt(progress * 100f) + "%";
    }
}