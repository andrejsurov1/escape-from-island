using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMove : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    [Header("Movement")]
    public float speed = 25f;

    [Header("Sprites")]
    public Sprite spriteNormal;  // Стоим на месте / idle
    public Sprite spriteUp;      // Движение вверх (W)
    public Sprite spriteRight;   // Движение вправо (D)
    public Sprite spriteLeft;    // Движение влево (A) — НОВОЕ ПОЛЕ

    // Текущее направление движения (обновляется в FixedUpdate)
    private Vector2 moveDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        if (spriteNormal != null)
            sr.sprite = spriteNormal;
    }

    private void FixedUpdate()
    {
        // --- ДВИЖЕНИЕ (как и раньше) ---
        moveDirection = Vector2.zero;

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.wKey.isPressed) moveDirection.y += 5f;
        if (keyboard.sKey.isPressed) moveDirection.y -= 5f;
        if (keyboard.aKey.isPressed) moveDirection.x -= 5f;
        if (keyboard.dKey.isPressed) moveDirection.x += 5f;

        if (moveDirection.magnitude > 1f)
        {
            moveDirection.Normalize();
            moveDirection *= 25;
        }

        rb.MovePosition(rb.position + moveDirection * (speed * Time.fixedDeltaTime));

        // Флип больше не используется, так как у нас отдельные спрайты на все направления
        // sr.flipX / sr.flipY можно оставить пустыми или установить в false
        sr.flipX = false;
        sr.flipY = false;
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // --- СМЕНА СПРАЙТА ПО ПРИОРИТЕТУ ---
        // Приоритет: W (вверх) → A (влево) / D (вправо) → обычный спрайт

        // 1. Если нажата W — показываем спрайт "вверх"
        if (keyboard.wKey.isPressed)
        {
            if (spriteUp != null)
                sr.sprite = spriteUp;
        }
        // 2. Если движемся вправо (D)
        else if (moveDirection.x > 0.1f)
        {
            if (spriteRight != null)
                sr.sprite = spriteRight;
        }
        // 3. Если движемся влево (A)
        else if (moveDirection.x < -0.1f)
        {
            if (spriteLeft != null)
                sr.sprite = spriteLeft;
        }
        // 4. Во всех остальных случаях (стоим, идём вниз, по диагонали без W)
        else
        {
            if (spriteNormal != null)
                sr.sprite = spriteNormal;
        }
    }
}