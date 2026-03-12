using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;           
    public float mouseSensitivity = 4f;
    public float distance = 5f;         
    public float height = 2f;           

    private float currentRotationX = 0f;
    private float currentRotationY = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        if (player == null) return;

        // Получение движения мыши через старую систему
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        currentRotationX += mouseX;
        currentRotationY -= mouseY; // для привычного управления
        currentRotationY = Mathf.Clamp(currentRotationY, -30f, 60f); // ограничение угла подъёма

        // Позиция камеры вокруг игрока
        Quaternion rotation = Quaternion.Euler(currentRotationY, currentRotationX, 0f);
        Vector3 offset = new Vector3(0f, height, -distance);
        Vector3 targetPosition = player.position + rotation * offset;

        transform.position = targetPosition;

        // Смотрим на игрока
        transform.LookAt(player.position + Vector3.up * height * 0.5f);
    }
}