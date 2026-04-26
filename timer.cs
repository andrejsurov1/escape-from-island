using UnityEngine;
using TMPro;

public class SimpleTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject gameOverPanel; // 🔥 новая ссылка на чёрную панель
    [SerializeField] private GameObject[] objectsToHide; // массив объектов, которые нужно выключить (например, вся игра)

    private float timeRemaining;
    private bool isTimerRunning = true;
    private bool isGameOver = false;   // флаг, чтобы не активировать панель несколько раз

    void Start()
    {
        if (timerText == null) timerText = GetComponent<TextMeshProUGUI>();
        timerText.color = Color.brown;
        timeRemaining = 600f; // 10 минут
        UpdateDisplay(timeRemaining);

        // Убедимся, что панель GameOver выключена в начале
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (isTimerRunning && timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            if (timeRemaining < 0) timeRemaining = 0;
            UpdateDisplay(timeRemaining);
        }
        else if (!isGameOver && timeRemaining <= 0 && isTimerRunning)
        {
            // Таймер закончился – вызываем окончание игры
            EndGame();
        }
    }

    private void UpdateDisplay(float timeToDisplay)
    {
        int minutes = Mathf.FloorToInt(timeToDisplay / 60);
        int seconds = Mathf.FloorToInt(timeToDisplay % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void EndGame()
    {
        isTimerRunning = false;
        isGameOver = true;

        // Выключаем все объекты из массива (например, игровой уровень, персонажа, врагов)
        foreach (GameObject obj in objectsToHide)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        // Показываем чёрную панель с текстом
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Debug.Log("Игра окончена!");
    }
}