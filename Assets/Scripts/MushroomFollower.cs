using UnityEngine;

public class MushroomFollower : MonoBehaviour
{
    private Transform player;   // Главный персонаж, за которым следовать
    private float followSpeed;  // Скорость следования
    private float followDistance; // Расстояние между грибочками
    private int chainIndex;     // Позиция в цепочке (1, 2, 3, ..., maxMushrooms)

    public void Initialize(Transform playerTransform, float speed, float distance, int index)
    {
        player = playerTransform;
        followSpeed = speed;
        followDistance = distance;
        chainIndex = index;
    }

    void Update()
    {
        if (player != null)
        {
            // Вычисляем желаемую позицию:
            // Для первого гриба: player.position - player.forward * followDistance
            // Для второго: player.position - player.forward * (2 * followDistance), и т.д.
            Vector3 desiredPosition = player.position - player.forward * (chainIndex * followDistance);
            // Плавно перемещаем грибочек к желаемой позиции
            transform.position = Vector3.MoveTowards(transform.position, desiredPosition, followSpeed * Time.deltaTime);
        }
    }
}
