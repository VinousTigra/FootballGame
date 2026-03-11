using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    private Rigidbody rb;

    private Vector2 moveInput = Vector2.zero; // для хранения ввода между Update и FixedUpdate
    private bool jumpRequested = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Включаем интерполяцию для плавного движения
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void Update()
    {
        // Чтение ввода (происходит каждый кадр)
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // Движение
        float moveX = 0f;
        float moveZ = 0f;
        if (keyboard.aKey.isPressed) moveX = -1f;
        if (keyboard.dKey.isPressed) moveX = 1f;
        if (keyboard.wKey.isPressed) moveZ = 1f;
        if (keyboard.sKey.isPressed) moveZ = -1f;
        moveInput = new Vector2(moveX, moveZ).normalized; // нормализуем, чтобы диагональ не была быстрее

        // Прыжок (запоминаем запрос)
        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            jumpRequested = true;
        }
    }

    void FixedUpdate()
    {
        // --- Движение (физика) ---
        if (moveInput != Vector2.zero)
        {
            Transform cameraTransform = Camera.main.transform;
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;
            forward.y = 0f; right.y = 0f;
            forward.Normalize(); right.Normalize();

            Vector3 moveDirection = (forward * moveInput.y) + (right * moveInput.x);
            moveDirection.Normalize();

            // Поворот в сторону движения
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, Time.fixedDeltaTime * 10f));

            // Перемещение
            Vector3 move = moveDirection * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + move);
        }

        // --- Прыжок (физика) ---
        if (jumpRequested)
        {
            if (IsGrounded())
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }
            jumpRequested = false; // сбрасываем запрос в любом случае
        }
    }

    private bool IsGrounded()
    {
        float distance = 1.1f; // чуть больше половины высоты капсулы
        return Physics.Raycast(transform.position, Vector3.down, distance);
    }
}