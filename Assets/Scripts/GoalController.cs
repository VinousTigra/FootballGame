using UnityEngine;

public class GoalController : MonoBehaviour
{
    private bool goalScored = false; // флаг: был ли уже гол дл€ текущего м€ча

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball") && !goalScored)
        {
            Debug.Log("”ра!");
            goalScored = true; // запрещаем повторные сообщени€, пока м€ч не выйдет
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            goalScored = false; // сбрасываем флаг, когда м€ч покинул ворота
        }
    }
}