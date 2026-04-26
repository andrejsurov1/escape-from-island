using UnityEngine;

public class FullscreenToggle : MonoBehaviour
{
    void Update()
    {
        // Нажмите F11, чтобы переключить полноэкранный режим
        if (Input.GetKeyDown(KeyCode.F11))
        {
            // Меняем текущий статус на противоположный
            Screen.fullScreen = !Screen.fullScreen;
        }
    }
}