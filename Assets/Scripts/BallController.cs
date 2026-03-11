using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("Настройки удара")]
    public float hitForce = 10f;          // сила толчка
    public float upwardFactor = 0.5f;     // насколько сильно летит вверх

    private Rigidbody rb;

    void Start()
    {
        // Получаем компонент Rigidbody для работы с физикой
        rb = GetComponent<Rigidbody>();
    }

    // Вызывается автоматически при столкновении с другим объектом
    private void OnCollisionEnter(Collision collision)
    {
        // Проверяем, что столкнулись именно с игроком (по тегу)
        if (collision.gameObject.CompareTag("Player"))
        {
            // Позиция игрока в момент удара
            Vector3 playerPos = collision.transform.position;

            // Направление от игрока к мячу (вектор)
            Vector3 direction = transform.position - playerPos;

            // Добавляем вертикальную составляющую, чтобы мяч взлетал
            direction.y = upwardFactor;

            // Нормализуем вектор, чтобы сохранить только направление (длина = 1)
            direction.Normalize();

            // Прикладываем импульс силы в этом направлении
            rb.AddForce(direction * hitForce, ForceMode.Impulse);
        }
    }
}