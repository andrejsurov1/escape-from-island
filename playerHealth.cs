using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 10;
    private int currentHealth;

    public HeartSystem heartSystem; // сюда перетащить объект со скриптом HeartSystem

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damage;
        // Оповещаем сердечки: каждое целое сердечко = 1 урон
        for (int i = 0; i < damage; i++)
        {
            heartSystem.TakeDamage();
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // Твоя логика смерти (чёрный экран, отключение игры и т.д.)
        Debug.Log("Игрок умер");
        // Например, вызвать окончание игры (можно использовать существующий gameOverPanel)
    }
}