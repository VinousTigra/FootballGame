using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("Настройки удара")]
    public float hitForce = 10f;          
    public float upwardFactor = 0.5f;     

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Позиция игрока в момент удара
            Vector3 playerPos = collision.transform.position;

            // Направление от игрока к мячу
            Vector3 direction = transform.position - playerPos;

            direction.y = upwardFactor;
            direction.Normalize();

            // Прикладываем импульс силы
            rb.AddForce(direction * hitForce, ForceMode.Impulse);
        }
    }
}