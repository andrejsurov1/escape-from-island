using UnityEngine;
using UnityEngine.SceneManagement; // Обязательно добавь для перезагрузки сцены

public class RestartOnClick : MonoBehaviour
{
    void Update()
    {
        // Если панель активна (видна) и игрок нажал левую кнопку мыши
        if (gameObject.activeInHierarchy && Input.GetMouseButtonDown(0))
        {
            // Перезагружаем текущую активную сцену
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}