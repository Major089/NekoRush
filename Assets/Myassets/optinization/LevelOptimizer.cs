using UnityEngine;

public class LevelOptimizer : MonoBehaviour
{
    [Tooltip("Перетащите сюда персонажа")]
    public Transform player;

    [Tooltip("На каком расстоянии позади игрока здание выключится (в метрах)")]
    public float disableDistance = 35f;

    private bool isDisabled = false;

    void Update()
    {
        if (player == null || isDisabled) return;

        // Если игрок убежал вперед дальше, чем на disableDistance
        // (Мы проверяем ось Z, так как уровень линейный)
        if (player.position.z > transform.position.z + disableDistance)
        {
            // Отключаем здание, чтобы освободить ресурсы телефона
            gameObject.SetActive(false);
            isDisabled = true;
        }
    }
}