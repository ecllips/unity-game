using UnityEngine;

public class CollectibleMushroom : MonoBehaviour
{
    private bool isCollected = false;
    public float followSpeed = 30f;  // Скорость следования, можно настроить
    public float followDistance = 1.5f; // Расстояние от цели

    void OnTriggerEnter(Collider other)
    {
        // Проверяем, что грибочек коснулся главного персонажа (с тегом "Plazer")
        if (!isCollected && other.CompareTag("Plazer"))
        {
            isCollected = true;
            // Добавляем грибочек в цепочку через менеджера
            MushroomManager.Instance.AddMushroom(transform, followSpeed, followDistance);
            
            // Отключаем Collider и физику, чтобы гриб не мешал
            Collider col = GetComponent<Collider>();
            if (col != null)
                col.enabled = false;
            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
                Destroy(rb);
        }
    }
}
