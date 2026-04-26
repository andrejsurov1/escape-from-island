using UnityEngine;
using UnityEngine.UI;

public class HeartSystem : MonoBehaviour
{
    [Header("Настройки")]
    public GameObject heartPrefab;      // сюда перетащи HeartTemplate
    public Transform heartsParent;      // сюда перетащи HeartsContainer
    public int maxHearts = 10;          // максимальное количество сердец

    [Header("Спрайты")]
    public Sprite fullHeartSprite;      // спрайт полного сердца
    public Sprite emptyHeartSprite;     // спрайт пустого сердца

    private Image[] heartImages;         // массив всех сердец
    private int currentHearts;

    void Start()
    {
        currentHearts = maxHearts;
        CreateHeartsUI();
    }

    // Создаёт все сердечки (копии префаба)
    void CreateHeartsUI()
    {
        heartImages = new Image[maxHearts];
        for (int i = 0; i < maxHearts; i++)
        {
            GameObject heartObj = Instantiate(heartPrefab, heartsParent);
            heartObj.SetActive(true);              // включаем копию
            heartImages[i] = heartObj.GetComponent<Image>();
            heartImages[i].sprite = fullHeartSprite; // сначала все полные
        }
    }

    // Вызывается при потере здоровья (уменьшает одно сердце за раз)
    public void TakeDamage()
    {
        if (currentHearts <= 0) return;

        currentHearts--;
        UpdateHeartsUI();
    }

    // Обновляет отображение: первые currentHearts – полные, остальные – пустые
    void UpdateHeartsUI()
    {
        for (int i = 0; i < maxHearts; i++)
        {
            if (i < currentHearts)
                heartImages[i].sprite = fullHeartSprite;
            else
                heartImages[i].sprite = emptyHeartSprite;
        }
    }

    // Возвращает текущее количество сердец (опционально)
    public int GetCurrentHearts() => currentHearts;
}