using UnityEngine;
using UnityEngine.AI;

public class CharacterMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    private bool isMoving = false;

    // Параметры движения
    public float moveSpeed = 30f;       // Высокая постоянная скорость
    public float stopThreshold = 0.01f; // Точность остановки

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        
        // Делаем движение максимально послушным
        agent.speed = moveSpeed;         // Постоянная скорость
        agent.acceleration = 9999f;      // Мгновенный разгон
        agent.angularSpeed = 9999f;      // Мгновенный поворот
        agent.stoppingDistance = 0f;     // Остановка ровно в точке
        agent.autoBraking = true;        // Чёткий стоп
    }

    void Update()
    {
        // ЛКМ - ставим точку назначения
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                agent.isStopped = false;
                agent.SetDestination(hit.point);
                isMoving = true;
            }
        }

        if (isMoving)
        {
            // Поворот персонажа по направлению движения (мгновенно)
            if (agent.velocity.sqrMagnitude > 0.1f)
            {
                transform.rotation = Quaternion.LookRotation(agent.velocity.normalized);
            }

            // Проверяем, достиг ли персонаж точки
            if (!agent.pathPending && agent.remainingDistance <= stopThreshold)
            {
                agent.isStopped = true;
                agent.ResetPath();
                isMoving = false;
            }
        }
    }
}
