using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    private Rigidbody rb;

    private Vector2 moveInput = Vector2.zero; // хранение ввода между Update и FixedUpdate
    private bool jumpRequested = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void Update()
    {
        // Чтение ввода через старую систему
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(moveX, moveZ).normalized;

        // Прыжок (запоминаем запрос)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
        }
    }

    void FixedUpdate()
    {
        // Физика двжиения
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

        // Физика прыжка
        if (jumpRequested)
        {
            if (IsGrounded())
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }
            jumpRequested = false; 
        }
    }

    private bool IsGrounded()
    {
        float distance = 1.1f;
        return Physics.Raycast(transform.position, Vector3.down, distance);
    }
}