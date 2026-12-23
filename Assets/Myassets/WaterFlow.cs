using UnityEngine;

public class WaterFlow : MonoBehaviour
{
    [Header("Настройки скорости течения")]
    [Tooltip("Скорость движения воды по горизонтали (X)")]
    public float scrollSpeedX = 0.05f;

    [Tooltip("Скорость движения воды по вертикали (Y)")]
    public float scrollSpeedY = 0.05f;

    private Material waterMaterial;

    void Start()
    {
        // Берем материал с объекта, чтобы менять только его
        waterMaterial = GetComponent<Renderer>().material;
    }

    void Update()
    {
        // Вычисляем смещение текстуры в зависимости от времени
        float offsetX = Time.time * scrollSpeedX;
        float offsetY = Time.time * scrollSpeedY;

        // Двигаем текстуру
        waterMaterial.mainTextureOffset = new Vector2(offsetX, offsetY);
    }
}