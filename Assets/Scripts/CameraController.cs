using UnityEngine;
using UnityEngine.InputSystem; // обязательно для новой системы

public class CameraController : MonoBehaviour
{
    public Transform player;           // объект игрока
    public float mouseSensitivity = 4f; // чувствительность мыши
    public float distance = 5f;         // расстояние до игрока
    public float height = 2f;           // высота над игроком

    private float currentRotationX = 0f;
    private float currentRotationY = 0f;

    void Start()
    {
        // Блокируем курсор в центре экрана
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        if (player == null) return;

        // Получаем текущее состояние мыши
        var mouse = Mouse.current;
        if (mouse == null) return;

        // Читаем дельту мыши (смещение за кадр) и применяем чувствительность
        Vector2 delta = mouse.delta.ReadValue() * mouseSensitivity * 0.01f;

        // Накопляем повороты
        currentRotationX += delta.x;
        currentRotationY -= delta.y; // инвертируем по Y для привычного управления
        currentRotationY = Mathf.Clamp(currentRotationY, -30f, 60f); // ограничиваем угол подъёма

        // Вычисляем позицию камеры вокруг игрока
        Quaternion rotation = Quaternion.Euler(currentRotationY, currentRotationX, 0f);
        Vector3 offset = new Vector3(0f, height, -distance);
        Vector3 targetPosition = player.position + rotation * offset;

        transform.position = targetPosition;

        // Смотрим на игрока (чуть выше центра, чтобы был в кадре)
        transform.LookAt(player.position + Vector3.up * height * 0.5f);
    }
}