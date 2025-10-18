using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public class CharacterJumpingNavMesh : MonoBehaviour
{
    private bool isJumping = false;
    public float jumpHeight = 2f;
    public float jumpSpeed = 0.3f;

    private NavMeshAgent agent; // Используем NavMeshAgent для проверки движения

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        // Если у тебя есть Rigidbody — можно удалить или поставить IsKinematic = true
        // Потому что движение идёт через NavMeshAgent, а не физикой
    }

    void Update()
    {
        // Если персонаж двигается (через NavMeshAgent) и не прыгает, запускаем корутину
        if (!isJumping && agent != null && agent.velocity.magnitude > 0.1f)
        {
            StartCoroutine(Jump());
        }
    }

    IEnumerator Jump()
    {
        isJumping = true;

        float startY = transform.position.y;
        float targetY = startY + jumpHeight;
        float elapsedTime = 0;

        // Поднимаемся плавно (фаза подъёма)
        while (elapsedTime < jumpSpeed)
        {
            float newY = Mathf.Lerp(startY, targetY, elapsedTime / jumpSpeed);
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Опускаемся плавно (фаза спуска)
        elapsedTime = 0;
        while (elapsedTime < jumpSpeed)
        {
            float newY = Mathf.Lerp(targetY, startY, elapsedTime / jumpSpeed);
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        isJumping = false;
    }
}
