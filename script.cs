using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public Transform target; // Сюда персонажа
    public Vector3 offset = new Vector3(0, 0, -10); // Z обязательно -10

    private void LateUpdate()
    {
        if (target != null)
        {
            // Камера мгновенно принимает позицию игрока + смещение
            transform.position = target.position + offset;
        }
    }
}