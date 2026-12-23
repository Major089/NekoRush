using UnityEngine;

public class FixedFollowCamera : MonoBehaviour
{
    public Transform target;

    [Header("Настройки смещения")]
    public Vector3 offset = new Vector3(0f, 3f, -7f);
    public float followSpeed = 10f;

    [Header("Настройки поворота")]
    public Vector3 fixedRotation = new Vector3(10f, 0f, 0f);

    void LateUpdate()
    {
        if (target == null) return;

        // 1. Вычисляем идеальную позицию
        Vector3 desiredPos = target.position + offset;

        // 2. Плавно двигаем камеру
        transform.position = Vector3.Lerp(transform.position, desiredPos, followSpeed * Time.deltaTime);

        // 3. Фиксируем поворот
        transform.rotation = Quaternion.Euler(fixedRotation);
    }
}