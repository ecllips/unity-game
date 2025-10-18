using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;  // Персонаж, за которым следует камера
    public Vector3 offset = new Vector3(0, 15, -10); // Поднять выше и отодвинуть

    void LateUpdate()
    {
        if (target != null)
        {
            transform.position = target.position + offset; // Камера следует за персонажем
        }
    }
}
